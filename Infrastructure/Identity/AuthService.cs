using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.Features.Auth;
using Application.Features.Auth.DTOs;
using Application.Options;
using Domain.Constatnts;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
namespace Infrastructure.Identity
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
            ,ILogger<AuthService> logger, IOptions<JwtOptions> jwtOptions
            ,ITokenService tokenService,IGenericRepository<RefreshToken> refreshTokenRepository 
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

        public async Task<AuthResultOfT<LoginResponse>> LoginAsync(LoginRequest request)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed: user not found. Email: {Email}", request.Email);
                return AuthResultOfT<LoginResponse>.Failed("Auth.InvalidCredentials");
            }
            else
            {
                bool checkPassword =await _userManager.CheckPasswordAsync(user,request.Password);
                if (checkPassword)
                {               
                    if(user.IsActive)
                    {
                        IList<string> roles = await _userManager.GetRolesAsync(user);
                        string accessToken = _tokenService.GenerateAccessToken(user.Id,
                            user.Email,roles);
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
                        await _refreshTokenRepository.AddAsync(refreshTokenEntity);
                        await _unitOfWork.CompleteAsync();
                        return AuthResultOfT<LoginResponse>.Succeeded(response);
                    }
                    else
                    {
                        _logger.LogWarning("Login failed: account deactivated. UserId: {UserId}", user.Id);
                        return AuthResultOfT<LoginResponse>.Failed("Auth.AccountDeactivated");
                    }
                }
                else
                {
                    _logger.LogWarning("Login failed: invalid password. UserId: {UserId}", user.Id);
                    return AuthResultOfT<LoginResponse>.Failed("Auth.InvalidCredentials");
                }
            }
        }

        
        public async Task<AuthResult> RegisterAsync(RegisterRequest request)
        {
            ApplicationUser newUser = ApplicationUser.Create(request.Email, request.Email, request.FullName,
                 _timeProvider.GetUtcNow().UtcDateTime, request.PreferredLanguage);

            IdentityResult result = await _userManager.CreateAsync(newUser,request.Password);

            if (result.Succeeded)
            {
             IdentityResult addRoleResult = await  _userManager.AddToRoleAsync(newUser,ApplicationRoles.Donor);
                if (addRoleResult.Succeeded)
                {
                    return AuthResult.Succeeded();
                }
                else
                {
                _logger.LogError(
                "Failed to add Donor role to user {UserId}. Errors: {Errors}",
                newUser.Id,
                string.Join(", ", addRoleResult.Errors.Select(e => e.Code)));


                    IdentityResult deleteResult= await _userManager.DeleteAsync(newUser);
                    if(!deleteResult.Succeeded)
                    {
                        _logger.LogError("Failed to delete user {UserId}. Errors: {Errors}",
                            newUser.Id, string.Join(", ", deleteResult.Errors.Select(e => e.Code)));
                    }
                return AuthResult.Failed("Auth.RegistrationFailed");
                }
            }
            else
            {
                if (result.Errors.Any(e => e.Code == "DuplicateEmail" || e.Code == "DuplicateUserName"))
                {
                    return AuthResult.Failed("Auth.EmailAlreadyExists");
                }
                _logger.LogError("Failed to create user. Errors: {Errors}",
                  string.Join(", ", result.Errors.Select(e => e.Code)));

                return AuthResult.Failed("Auth.RegistrationFailed");
            }
        }
        public async Task<AuthResultOfT<LoginResponse>> RefreshAsync(RefreshRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                _logger.LogWarning("Refresh request received without a refresh token.");
                return AuthResultOfT<LoginResponse>.Failed("Auth.RefreshTokenInvalid");
            }
            string hashedToken = _tokenService.HashRefreshToken(request.RefreshToken);
            RefreshToken? token =await  _refreshTokenRepository.GetFirstOrDefaultAsync(x => x.TokenHash == hashedToken);

            if ((token == null)||(token.ExpiresAt <= _timeProvider.GetUtcNow().UtcDateTime) || (token.RevokedAt != null)||(token.ReplacedByTokenId != null))
            {
                _logger.LogWarning("Refresh token validation failed. Token was not found, expired, revoked, or replaced.");
                return AuthResultOfT<LoginResponse>.Failed("Auth.RefreshTokenInvalid");
            }
            ApplicationUser? user = await _userManager.FindByIdAsync(token.UserId.ToString());
            if (user == null)
            {
                _logger.LogWarning("Refresh token belongs to a non-existing user. UserId: {UserId}",token.UserId);
                return AuthResultOfT<LoginResponse>.Failed("Auth.RefreshTokenInvalid");
            }
            if(!user.IsActive)
            {
                _logger.LogWarning("Refresh token rejected because user account is deactivated. UserId: {UserId}",user.Id);
                return  AuthResultOfT<LoginResponse>.Failed("Auth.AccountDeactivated");
            }

            IList<string>roles= await _userManager.GetRolesAsync(user);
            string AccessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, roles);
            string refreshToken = _tokenService.GenerateRefreshToken();
            string refreshTokenHashed = _tokenService.HashRefreshToken(refreshToken);
            LoginResponse response=new LoginResponse();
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
                await _refreshTokenRepository.AddAsync(newRefreshToken);
                await _unitOfWork.CompleteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError( ex, "Failed to rotate refresh token for user {UserId}",user.Id);

                return AuthResultOfT<LoginResponse>.Failed("Auth.RefreshFailed");
            }
            _logger.LogInformation("Refresh token successfully rotated for user {UserId}",user.Id);
            return AuthResultOfT<LoginResponse>.Succeeded(response);
        }

        public async Task<AuthResult> LogoutAsync(RefreshRequest request,Guid userId)
        {
            if(request==null)
            {
                _logger.LogWarning("Refresh request received without a refresh token.");
                return AuthResult.Failed("Auth.RefreshTokenInvalid");
            }
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                _logger.LogWarning("Refresh request received without a refresh token.");
                return   AuthResult.Failed("Auth.RefreshTokenInvalid");
            }
            string hashToken = _tokenService.HashRefreshToken(request.RefreshToken);
            RefreshToken? token = await _refreshTokenRepository.GetFirstOrDefaultAsync(x => x.TokenHash == hashToken);
            if (token == null)
            {
                _logger.LogWarning("Logout failed because refresh token was not found.");
                return AuthResult.Failed("Auth.RefreshTokenInvalid");
            }

            if (token.UserId != userId)
            {
                _logger.LogWarning
                    ("Logout failed because refresh token does not belong to the authenticated user. UserId: {UserId}",userId);
                return AuthResult.Failed("Auth.RefreshTokenInvalid");
            }

            if (token.RevokedAt != null)
            {
                _logger.LogWarning("Logout failed because refresh token was already revoked.");
                return AuthResult.Failed("Auth.RefreshTokenInvalid");
            }
            token.Revoke(_timeProvider.GetUtcNow().UtcDateTime);
            try
            {
                await _unitOfWork.CompleteAsync();
            }
            catch(Exception e)
            {
                _logger.LogError(e,"Failed to logout and revoke refresh token.");
                return AuthResult.Failed("Auth.LogoutFailed");
            }
            return AuthResult.Succeeded();
        }

        public async Task<AuthResultOfT<CurrentUserResponse>> GetCurrentUserAsync(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                _logger.LogWarning("Get current user failed because the provided user ID is empty.");
                return AuthResultOfT<CurrentUserResponse>.Failed("Auth.InvalidUserId");
            }

            ApplicationUser? currentUser = await _applicationUserRepository.GetByIdAsync(userId);

            if (currentUser == null)
            {
                _logger.LogWarning(
                    "Get current user failed because the user was not found. UserId: {UserId}",
                    userId);

                return AuthResultOfT<CurrentUserResponse>.Failed("Auth.UserNotFound");
            }

            CurrentUserResponse response = new CurrentUserResponse();
            response.UserId = currentUser.Id;
            response.FullName = currentUser.FullName;
            response.Email = currentUser.Email ?? string.Empty;
            response.PreferredLanguage = currentUser.PreferredLanguage;
            response.Roles = await _userManager.GetRolesAsync(currentUser);

            return AuthResultOfT<CurrentUserResponse>.Succeeded(response);
        }

        public async Task<AuthResult> CreateStaffAsync(CreateStaffRequest request)
        {
            if (request is null)
            {
                _logger.LogWarning("Staff creation failed because the request is null.");
                return AuthResult.Failed("Auth.InvalidRequest");
            }

            if (request.Role!=ApplicationRoles.Admin && request.Role!=ApplicationRoles.CampaignManager)
            {
                _logger.LogWarning("Staff creation rejected because the requested role is not allowed. Role: {Role}", request.Role);
                return AuthResult.Failed("Auth.InvalidStaffRole");
            }

            if((string.IsNullOrWhiteSpace(request.FullName)) ||(string.IsNullOrWhiteSpace(request.Email)) ||(string.IsNullOrWhiteSpace(request.Password)))
            {
                _logger.LogWarning("Staff creation failed because required fields are missing.");
                return AuthResult.Failed("Auth.InvalidRequest");
            }
            request.PreferredLanguage ??= "en";
            request.PreferredLanguage=request.PreferredLanguage.ToLowerInvariant();
            if (request.PreferredLanguage!= "en" && request.PreferredLanguage!= "ar")
            {
                _logger.LogWarning("Staff creation rejected because the preferred language is invalid. Language: {Language}", request.PreferredLanguage);
                return AuthResult.Failed("Auth.InvalidPreferredLanguage");
            }
            ApplicationUser? userIsExist = await _userManager.FindByEmailAsync(request.Email);
            if (userIsExist != null)
            {
                _logger.LogWarning("Staff creation failed because the email already exists. Email: {Email}", request.Email);
                return AuthResult.Failed("Auth.EmailAlreadyExists");
            }

            ApplicationUser newStaffUser =ApplicationUser.Create(request.Email, request.Email
                ,request.FullName,_timeProvider.GetUtcNow().UtcDateTime,request.PreferredLanguage);

           IdentityResult result= await _userManager.CreateAsync(newStaffUser,request.Password);
            if(!result.Succeeded)
            {
                _logger.LogWarning("Staff creation failed for email {Email}. Errors: {Errors}",request.Email,
                   string.Join(", ", result.Errors.Select(e => e.Code)));

                return AuthResult.Failed("Auth.StaffCreationFailed");
            }

           IdentityResult addingResult = await _userManager.AddToRoleAsync(newStaffUser,request.Role);
            if (!addingResult.Succeeded)
            {
                _logger.LogError("Failed to assign role {Role} to staff user {UserId}. Errors: {Errors}", request.Role,newStaffUser.Id,
                 string.Join(", ", addingResult.Errors.Select(e => e.Code)));

              IdentityResult deleteResult =  await _userManager.DeleteAsync(newStaffUser);

                if(!deleteResult.Succeeded)
                {
                    _logger.LogError("Failed to rollback staff creation. UserId: {UserId}. Errors: {Errors}", newStaffUser.Id,
                    string.Join(", ", deleteResult.Errors.Select(e => e.Code)));
                }
                return AuthResult.Failed("Auth.RoleAssignmentFailed");
            }
          
            return AuthResult.Succeeded();
        }
    }
}
