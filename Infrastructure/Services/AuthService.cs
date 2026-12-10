using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.Common;
using Application.Features.Auth.DTOs;
using Application.Options;
using Domain.Constatnts;
using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
namespace Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<RefreshToken> _refreshTokenRepository;
        private readonly IGenericRepository<ApplicationUser> _applicationUserRepository;

        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtOptions _jwtOptions;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<AuthService> _logger;
        private readonly ITokenService _tokenService;
        public AuthService(UserManager<ApplicationUser> userManager, TimeProvider timeProvider
            , ILogger<AuthService> logger, IOptions<JwtOptions> jwtOptions
            , ITokenService tokenService, IGenericRepository<RefreshToken> refreshTokenRepository
            , IUnitOfWork unitOfWork,
            IGenericRepository<ApplicationUser> applicationUserRepository)
        {
            _userManager = userManager;
            _timeProvider = timeProvider;
            _logger = logger;
            _jwtOptions = jwtOptions.Value;
            _tokenService = tokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
            _applicationUserRepository = applicationUserRepository;
        }

        public async Task<ResultOfT<LoginResponse>> LoginAsync(LoginRequest request,CancellationToken ct)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed: user not found. Email: {Email}", request.Email);
                return ResultOfT<LoginResponse>.Failed(new Error("Auth.InvalidCredentials","The email or password is incorrect.",
                    ErrorType.Unauthorized));
            }
            else
            {
                bool checkPassword = await _userManager.CheckPasswordAsync(user, request.Password);
                if (checkPassword)
                {
                    if (user.IsActive)
                    {
                        IList<string> roles = await _userManager.GetRolesAsync(user);
                        string accessToken = _tokenService.GenerateAccessToken(user.Id,
                            user.Email, roles);
                        string refreshToken = _tokenService.GenerateRefreshToken();

                        string refreshTokenHash = _tokenService.HashRefreshToken(refreshToken);

                        DateTime now = _timeProvider.GetUtcNow().UtcDateTime;

                        DateTime expiresAt = now.AddDays(_jwtOptions.RefreshTokenExpiryDays);

                        RefreshToken refreshTokenEntity = RefreshToken.Create(
                            user.Id,
                            refreshTokenHash,
                            now,
                            expiresAt
                        );

                        LoginResponse response = new LoginResponse
                        {
                            AccessToken = accessToken,
                            RefreshToken = refreshToken,
                            ExpiresIn = _jwtOptions.ExpiryMinutes * 60
                        };
                        await _refreshTokenRepository.AddAsync(refreshTokenEntity,ct);
                        await _unitOfWork.CompleteAsync(ct);
                        return ResultOfT<LoginResponse>.Succeeded(response);
                    }
                    else
                    {
                        _logger.LogWarning("Login failed: account deactivated. UserId: {UserId}", user.Id);
                        return ResultOfT<LoginResponse>.Failed(new Error("Auth.AccountDeactivated","Your account has been deactivated.",
                         ErrorType.Forbidden));
                    }
                }
                else
                {
                    _logger.LogWarning("Login failed: invalid password. UserId: {UserId}", user.Id);
                    return ResultOfT<LoginResponse>.Failed(new Error("Auth.InvalidCredentials", "The email or password is incorrect.",
                    ErrorType.Unauthorized));
                }
            }
        }


        public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken ct)
        {
            ApplicationUser newUser = ApplicationUser.Create(request.Email, request.Email, request.FullName,
                 _timeProvider.GetUtcNow().UtcDateTime, request.PreferredLanguage);

            IdentityResult result = await _userManager.CreateAsync(newUser, request.Password);

            if (result.Succeeded)
            {
                IdentityResult addRoleResult = await _userManager.AddToRoleAsync(newUser, ApplicationRoles.Donor);
                if (addRoleResult.Succeeded)
                {
                    return Result.Succeeded();
                }
                else
                {
                    _logger.LogError(
                    "Failed to add Donor role to user {UserId}. Errors: {Errors}",
                    newUser.Id,
                    string.Join(", ", addRoleResult.Errors.Select(e => e.Code)));


                    IdentityResult deleteResult = await _userManager.DeleteAsync(newUser);
                    if (!deleteResult.Succeeded)
                    {
                        _logger.LogError("Failed to delete user {UserId}. Errors: {Errors}",
                            newUser.Id, string.Join(", ", deleteResult.Errors.Select(e => e.Code)));
                    }
                    return Result.Failed(new Error("Auth.RegistrationFailed","An unexpected error occurred while registering the account.",
                     ErrorType.Failure));
                }
            }
            else
            {
                if (result.Errors.Any(e => e.Code == "DuplicateEmail" || e.Code == "DuplicateUserName"))
                {
                    return Result.Failed(new Error("Auth.EmailAlreadyExists", "An account with this email already exists.",
                       ErrorType.Conflict));
                }
                _logger.LogError("Failed to create user. Errors: {Errors}",
                  string.Join(", ", result.Errors.Select(e => e.Code)));

                return Result.Failed(new Error("Auth.RegistrationFailed", "An unexpected error occurred while registering the account.",
                     ErrorType.Failure));
            }
        }
       public async Task<ResultOfT<LoginResponse>> RefreshAsync(RefreshRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                _logger.LogWarning("Refresh request received without a refresh token.");
                return ResultOfT<LoginResponse>.Failed(new Error("Auth.RefreshTokenInvalid", "The refresh token is invalid, expired, or revoked.",
                ErrorType.Unauthorized));
            }
            string hashedToken = _tokenService.HashRefreshToken(request.RefreshToken);
            RefreshToken? token = await _refreshTokenRepository.GetFirstOrDefaultAsync(x => x.TokenHash == hashedToken,ct);

            if ((token == null) || (token.ExpiresAt <= _timeProvider.GetUtcNow().UtcDateTime) || (token.RevokedAt != null) || (token.ReplacedByTokenId != null))
            { 
                _logger.LogWarning("Refresh token validation failed. Token was not found, expired, revoked, or replaced.");
                return ResultOfT<LoginResponse>.Failed(new Error("Auth.RefreshTokenInvalid", "The refresh token is invalid, expired, or revoked.",
                     ErrorType.Unauthorized));
            }
            ApplicationUser? user = await _userManager.FindByIdAsync(token.UserId.ToString());
            if (user == null)
            {
                _logger.LogWarning("Refresh token belongs to a non-existing user. UserId: {UserId}", token.UserId);
                return ResultOfT<LoginResponse>.Failed(new Error("Auth.RefreshTokenInvalid", "The refresh token is invalid, expired, or revoked.",
                      ErrorType.Unauthorized));
            }
            if (!user.IsActive)
            {
                _logger.LogWarning("Refresh token rejected because user account is deactivated. UserId: {UserId}", user.Id);
                return ResultOfT<LoginResponse>.Failed(new Error("Auth.AccountDeactivated", "Your account has been deactivated.",
                         ErrorType.Forbidden));
            }

            IList<string> roles = await _userManager.GetRolesAsync(user);
            string AccessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, roles);
            string refreshToken = _tokenService.GenerateRefreshToken();
            string refreshTokenHashed = _tokenService.HashRefreshToken(refreshToken);
            LoginResponse response = new LoginResponse();
            response.AccessToken = AccessToken;
            response.RefreshToken = refreshToken;
            response.ExpiresIn = _jwtOptions.ExpiryMinutes * 60;
            DateTime now = _timeProvider.GetUtcNow().UtcDateTime;
            DateTime expiresAt = now.AddDays(_jwtOptions.RefreshTokenExpiryDays);

            RefreshToken newRefreshToken = RefreshToken.Create(
                user.Id,
                refreshTokenHashed,
                now,
                expiresAt
            );
            token.Revoke(now);
            token.MarkAsReplaced(newRefreshToken.Id);
            try
            {
                _refreshTokenRepository.Update(token);
                await _refreshTokenRepository.AddAsync(newRefreshToken, ct);
                await _unitOfWork.CompleteAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to rotate refresh token for user {UserId}", user.Id);
                return ResultOfT<LoginResponse>.Failed(new Error("Auth.RefreshFailed","An unexpected error occurred while refreshing the authentication token.",
                 ErrorType.Failure));
            }
            _logger.LogInformation("Refresh token successfully rotated for user {UserId}", user.Id);
            return ResultOfT<LoginResponse>.Succeeded(response);
        }

        public async Task<Result> LogoutAsync(RefreshRequest request, Guid userId,CancellationToken ct)
        {
            if (request == null)
            {
                _logger.LogWarning("Refresh request received without a refresh token.");
                return Result.Failed(new Error("Auth.RefreshTokenInvalid","The refresh token is invalid, expired, or revoked.",
                ErrorType.Unauthorized));
            }
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                _logger.LogWarning("Refresh request received without a refresh token.");
                return Result.Failed(new Error("Auth.RefreshTokenInvalid", "The refresh token is invalid, expired, or revoked.",
                    ErrorType.Unauthorized));
            }
            string hashToken = _tokenService.HashRefreshToken(request.RefreshToken);
            RefreshToken? token = await _refreshTokenRepository.GetFirstOrDefaultAsync(x => x.TokenHash == hashToken, ct);
            if (token == null)
            {
                _logger.LogWarning("Logout failed because refresh token was not found.");
                return Result.Failed(new Error("Auth.RefreshTokenInvalid", "The refresh token is invalid, expired, or revoked.",
                      ErrorType.Unauthorized));
            }

            if (token.UserId != userId)
            {
                _logger.LogWarning
                    ("Logout failed because refresh token does not belong to the authenticated user. UserId: {UserId}", userId);
                return Result.Failed(new Error("Auth.RefreshTokenInvalid", "The refresh token is invalid, expired, or revoked.",
                  ErrorType.Unauthorized));
            }

            if (token.RevokedAt != null)
            {
                _logger.LogWarning("Logout failed because refresh token was already revoked.");
                return Result.Failed(new Error("Auth.RefreshTokenInvalid", "The refresh token is invalid, expired, or revoked.",
                 ErrorType.Unauthorized));
            }
            token.Revoke(_timeProvider.GetUtcNow().UtcDateTime);
            try
            {
                await _unitOfWork.CompleteAsync(ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to logout and revoke refresh token.");
                return Result.Failed(new Error("Auth.LogoutFailed",
               "An unexpected error occurred while logging out.",
                  ErrorType.Failure));
            }
            return Result.Succeeded();
        }

        public async Task<ResultOfT<CurrentUserResponse>> GetCurrentUserAsync(Guid userId,CancellationToken ct)
        {
            if (userId == Guid.Empty)
            {
                _logger.LogWarning("Get current user failed because the provided user ID is empty.");
                return ResultOfT<CurrentUserResponse>.Failed(new Error("Auth.InvalidUserId","The requested user does not exist.",
                 ErrorType.NotFound));
            }

            ApplicationUser? currentUser = await _applicationUserRepository.GetByIdAsync(userId,ct);

            if (currentUser == null)
            {
                _logger.LogWarning(
                    "Get current user failed because the user was not found. UserId: {UserId}",
                    userId);

                return ResultOfT<CurrentUserResponse>.Failed(new Error(
                    "Auth.UserNotFound",
                    "The requested user was not found.",
                    ErrorType.NotFound));
            }

            CurrentUserResponse response = new CurrentUserResponse();
            response.UserId = currentUser.Id;
            response.FullName = currentUser.FullName;
            response.Email = currentUser.Email ?? string.Empty;
            response.PreferredLanguage = currentUser.PreferredLanguage;
            response.Roles = await _userManager.GetRolesAsync(currentUser);

            return ResultOfT<CurrentUserResponse>.Succeeded(response);
        }

        public async Task<Result> CreateStaffAsync(CreateStaffRequest request, CancellationToken ct)
        {
            if (request is null)
            {
                _logger.LogWarning("Staff creation failed because the request is null.");
                return Result.Failed(new Error(
                  "Auth.InvalidRequest",
                  "The request is invalid.",
                  ErrorType.Validation));
            }

            if (request.Role != ApplicationRoles.Admin && request.Role != ApplicationRoles.CampaignManager)
            {
                _logger.LogWarning("Staff creation rejected because the requested role is not allowed. Role: {Role}", request.Role);
                return Result.Failed(new Error("Auth.InvalidStaffRole", "The requested staff role is not allowed.",
                  ErrorType.Validation));
            }

            if ((string.IsNullOrWhiteSpace(request.FullName)) || (string.IsNullOrWhiteSpace(request.Email)) || (string.IsNullOrWhiteSpace(request.Password)))
            {
                _logger.LogWarning("Staff creation failed because required fields are missing.");
                return Result.Failed(new Error(
                        "Auth.InvalidRequest",
                        "The request is invalid.",
                        ErrorType.Validation));
            }
            request.PreferredLanguage ??= "en";
            request.PreferredLanguage = request.PreferredLanguage.ToLowerInvariant();
            if (request.PreferredLanguage != "en" && request.PreferredLanguage != "ar")
            {
                _logger.LogWarning("Staff creation rejected because the preferred language is invalid. Language: {Language}", request.PreferredLanguage);
                return Result.Failed(new Error("Auth.InvalidPreferredLanguage","The preferred language must be either English or Arabic.",
                   ErrorType.Validation));
            }
            ApplicationUser? userIsExist = await _userManager.FindByEmailAsync(request.Email);
            if (userIsExist != null)
            {
                _logger.LogWarning("Staff creation failed because the email already exists. Email: {Email}", request.Email);
                return Result.Failed(new Error("Auth.EmailAlreadyExists", "An account with this email already exists.", ErrorType.Conflict));
            }

            ApplicationUser newStaffUser = ApplicationUser.Create(request.Email, request.Email
                , request.FullName, _timeProvider.GetUtcNow().UtcDateTime, request.PreferredLanguage);

            IdentityResult result = await _userManager.CreateAsync(newStaffUser, request.Password);
            if (!result.Succeeded)
            {
                _logger.LogWarning("Staff creation failed for email {Email}. Errors: {Errors}", request.Email,
                   string.Join(", ", result.Errors.Select(e => e.Code)));
                return Result.Failed(new Error("Auth.StaffCreationFailed","An unexpected error occurred while creating the staff account.",
                ErrorType.Failure));
            }

            IdentityResult addingResult = await _userManager.AddToRoleAsync(newStaffUser, request.Role);
            if (!addingResult.Succeeded)
            {
                _logger.LogError("Failed to assign role {Role} to staff user {UserId}. Errors: {Errors}", request.Role, newStaffUser.Id,
                 string.Join(", ", addingResult.Errors.Select(e => e.Code)));

                IdentityResult deleteResult = await _userManager.DeleteAsync(newStaffUser);

                if (!deleteResult.Succeeded)
                {
                    _logger.LogError("Failed to rollback staff creation. UserId: {UserId}. Errors: {Errors}", newStaffUser.Id,
                    string.Join(", ", deleteResult.Errors.Select(e => e.Code)));
                }
                return Result.Failed(new Error("Auth.RoleAssignmentFailed","The staff account was created, but assigning the requested role failed.",
                  ErrorType.Failure));
            }

            return Result.Succeeded();
        }
    }
}
