using Application.Abstractions.Interfaces;
using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.Features.Auth.DTOs;
using Application.Options;
using Domain.Constatnts;
using Domain.Entities;
using FluentAssertions;
using Infrastructure.Identity;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Linq.Expressions;

namespace DonationHub.UnitTests.Infrastructure
{
    public class AuthServiceTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _userManager;
        private readonly Mock<ITokenService> _tokenService;
        private readonly Mock<IGenericRepository<RefreshToken>> _refreshTokenRepository;
        private readonly Mock<IGenericRepository<ApplicationUser>> _applicationUserRepository;
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly Mock<ILogger<AuthService>> _logger;
        private readonly Mock<TimeProvider> _timeProvider;

        private readonly AuthService _authService;
        public AuthServiceTests()
        {
            var userStore = new Mock<IUserStore<ApplicationUser>>();

            _userManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object,
                null, null, null, null, null, null, null, null
            );

            _tokenService = new Mock<ITokenService>();
            _refreshTokenRepository = new Mock<IGenericRepository<RefreshToken>>();
            _applicationUserRepository = new Mock<IGenericRepository<ApplicationUser>>();
            _unitOfWork = new Mock<IUnitOfWork>();
            _logger = new Mock<ILogger<AuthService>>();
            _timeProvider = new Mock<TimeProvider>();

            var jwtOptions = Options.Create(new JwtOptions
            {
                SecretKey = "ThisIsASecretKeyWithMoreThan32Characters!",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpiryMinutes = 30,
                RefreshTokenExpiryDays = 7
            });

            _authService = new AuthService(
                _userManager.Object,
                _timeProvider.Object,
                _logger.Object,
                jwtOptions,
                _tokenService.Object,
                _refreshTokenRepository.Object,
                _unitOfWork.Object,
                _applicationUserRepository.Object
            );
        }

        [Fact]
        public async Task LoginAsync_WhenUserDoesNotExist_ShouldReturnInvalidCredentials()
        {
            // Arrange
            _userManager
                .Setup(x => x.FindByEmailAsync("test@example.com"))
                .ReturnsAsync((ApplicationUser?)null);

            var request = new LoginRequest
            {
                Email = "test@example.com",
                Password = "Password123"
            };

            // Act
            var result = await _authService.LoginAsync(
                request,
                CancellationToken.None
            );

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.InvalidCredentials");

            _userManager.Verify(
                x => x.CheckPasswordAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()
                ),
                Times.Never
            );

            _refreshTokenRepository.Verify(
    x => x.AddAsync(
        It.IsAny<RefreshToken>(),
        It.IsAny<CancellationToken>()
    ),
    Times.Never
);
        }

        [Fact]
        public async Task LoginAsync_WhenPasswordIsIncorrect_ShouldReturnInvalidCredentials()
        {
            // Arrange
            var user = ApplicationUser.Create(
                "test@example.com",
                "test@example.com",
                "Test User",
                DateTime.UtcNow
            );

            _userManager
                .Setup(x => x.FindByEmailAsync("test@example.com"))
                .ReturnsAsync(user);

            _userManager
                .Setup(x => x.CheckPasswordAsync(user, "WrongPassword"))
                .ReturnsAsync(false);

            var request = new LoginRequest
            {
                Email = "test@example.com",
                Password = "WrongPassword"
            };

            // Act
            var result = await _authService.LoginAsync(
                request,
                CancellationToken.None
            );

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.InvalidCredentials");

            _userManager.Verify(
                x => x.CheckPasswordAsync(user, "WrongPassword"),
                Times.Once
            );

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never
            );
        }

        [Fact]
        public async Task LoginAsync_WhenCredentialsAreValid_ShouldReturnSuccessAndSaveRefreshToken()
        {
            // Arrange
            var user = ApplicationUser.Create(
                "test@example.com",
                "test@example.com",
                "Test User",
                DateTime.UtcNow
            );

            _userManager
                .Setup(x => x.FindByEmailAsync(user.Email!))
                .ReturnsAsync(user);

            _userManager
                .Setup(x => x.CheckPasswordAsync(user, "Password123"))
                .ReturnsAsync(true);

            _userManager
                .Setup(x => x.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Donor" });

            _tokenService
                .Setup(x => x.GenerateAccessToken(
                    user.Id,
                    user.Email,
                    It.IsAny<IEnumerable<string>>()))
                .Returns("access-token");

            _tokenService
                .Setup(x => x.GenerateRefreshToken())
                .Returns("refresh-token");

            _tokenService
                .Setup(x => x.HashRefreshToken("refresh-token"))
                .Returns("hashed-refresh-token");

            var now = DateTimeOffset.UtcNow;

            _timeProvider
                .Setup(x => x.GetUtcNow())
                .Returns(now);

            _refreshTokenRepository
                .Setup(x => x.AddAsync(
                    It.IsAny<RefreshToken>(),
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _unitOfWork
                .Setup(x => x.CompleteAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var request = new LoginRequest
            {
                Email = user.Email!,
                Password = "Password123"
            };

            // Act
            var result = await _authService.LoginAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.AccessToken.Should().Be("access-token");
            result.Data.RefreshToken.Should().Be("refresh-token");

            _refreshTokenRepository.Verify(
                x => x.AddAsync(
                    It.IsAny<RefreshToken>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task RefreshAsync_WhenRefreshTokenIsEmpty_ShouldReturnInvalidToken(string refreshToken)
        {
            // Arrange
            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            // Act
            var result = await _authService.RefreshAsync(request, CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            _refreshTokenRepository.Verify(
                x => x.GetFirstOrDefaultAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()
                ),
                Times.Never
            );
        }

        [Fact]
        public async Task RefreshAsync_WhenTokenDoesNotExist_ShouldReturnInvalidToken()
        {
            // Arrange
            var request = new RefreshRequest
            {
                RefreshToken = "invalid-refresh-token"
            };

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((RefreshToken?)null);

            // Act
            var result = await _authService.RefreshAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task RefreshAsync_WhenTokenIsExpired_ShouldReturnInvalidToken()
        {
            // Arrange
            var refreshToken = "expired-refresh-token";
            var hashedToken = "hashed-expired-token";

            var now = new DateTimeOffset(2026, 12, 16, 8, 0, 0, TimeSpan.Zero);

            _tokenService
                .Setup(x => x.HashRefreshToken(refreshToken))
                .Returns(hashedToken);

            _timeProvider
                .Setup(x => x.GetUtcNow())
                .Returns(now);

            var token = RefreshToken.Create(
                Guid.NewGuid(),
                hashedToken,
                now.UtcDateTime.AddDays(-10),
                now.UtcDateTime.AddDays(-1)
            );

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            // Act
            var result = await _authService.RefreshAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            _userManager.Verify(
                x => x.FindByIdAsync(It.IsAny<string>()),
                Times.Never);

            _refreshTokenRepository.Verify(
                x => x.Update(It.IsAny<RefreshToken>()),
                Times.Never);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task RefreshAsync_WhenTokenIsRevoked_ShouldReturnInvalidToken()
        {
            // Arrange
            var refreshToken = "revoked-refresh-token";
            var hashedToken = "hashed-revoked-token";
            var now = new DateTime(2026, 12, 16, 8, 0, 0, DateTimeKind.Utc);

            _tokenService
                .Setup(x => x.HashRefreshToken(refreshToken))
                .Returns(hashedToken);

            var token = RefreshToken.Create(
                Guid.NewGuid(),
                hashedToken,
                now.AddDays(-2),
                now.AddDays(7));

            token.Revoke(now.AddDays(-1));

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            // Act
            var result = await _authService.RefreshAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            _userManager.Verify(
                x => x.FindByIdAsync(It.IsAny<string>()),
                Times.Never);

            _refreshTokenRepository.Verify(
                x => x.Update(It.IsAny<RefreshToken>()),
                Times.Never);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task RefreshAsync_WhenTokenIsAlreadyReplaced_ShouldReturnInvalidToken()
        {
            // Arrange
            var refreshToken = "replaced-refresh-token";
            var hashedToken = "hashed-replaced-token";
            var now = new DateTime(2026, 12, 16, 8, 0, 0, DateTimeKind.Utc);

            _tokenService
                .Setup(x => x.HashRefreshToken(refreshToken))
                .Returns(hashedToken);

            var token = RefreshToken.Create(
                Guid.NewGuid(),
                hashedToken,
                now.AddDays(-2),
                now.AddDays(7));

            token.MarkAsReplaced(Guid.NewGuid());

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            // Act
            var result = await _authService.RefreshAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            _userManager.Verify(
                x => x.FindByIdAsync(It.IsAny<string>()),
                Times.Never);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task RefreshAsync_WhenUserDoesNotExist_ShouldReturnInvalidToken()
        {
            // Arrange
            var refreshToken = "valid-refresh-token";
            var hashedToken = "hashed-refresh-token";
            var now = new DateTime(2026, 12, 16, 8, 0, 0, DateTimeKind.Utc);

            _tokenService
                .Setup(x => x.HashRefreshToken(refreshToken))
                .Returns(hashedToken);

            _timeProvider
                .Setup(x => x.GetUtcNow())
                .Returns(new DateTimeOffset(now));

            var token = RefreshToken.Create(
                Guid.NewGuid(),
                hashedToken,
                now.AddDays(-2),
                now.AddDays(7));

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            _userManager
                .Setup(x => x.FindByIdAsync(token.UserId.ToString()))
                .ReturnsAsync((ApplicationUser?)null);

            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            // Act
            var result = await _authService.RefreshAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            _userManager.Verify(
                x => x.FindByIdAsync(token.UserId.ToString()),
                Times.Once);

            _refreshTokenRepository.Verify(
                x => x.Update(It.IsAny<RefreshToken>()),
                Times.Never);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task RefreshAsync_WhenTokenAndUserAreValid_ShouldRotateTokenAndReturnSuccess()
        {
            // Arrange
            var refreshToken = "valid-refresh-token";
            var hashedToken = "hashed-refresh-token";
            var newRefreshToken = "new-refresh-token";
            var newHashedToken = "hashed-new-refresh-token";

            var now = new DateTime(2026, 12, 16, 8, 0, 0, DateTimeKind.Utc);

            var user = ApplicationUser.Create(
                "test@example.com",
                "test@example.com",
                "Test User",
                now);

            var token = RefreshToken.Create(
                user.Id,
                hashedToken,
                now.AddDays(-2),
                now.AddDays(7));

            _tokenService
                .Setup(x => x.HashRefreshToken(refreshToken))
                .Returns(hashedToken);

            _tokenService
                .Setup(x => x.GenerateAccessToken(
                    user.Id,
                    user.Email,
                    It.IsAny<IEnumerable<string>>()))
                .Returns("new-access-token");

            _tokenService
                .Setup(x => x.GenerateRefreshToken())
                .Returns(newRefreshToken);

            _tokenService
                .Setup(x => x.HashRefreshToken(newRefreshToken))
                .Returns(newHashedToken);

            _timeProvider
                .Setup(x => x.GetUtcNow())
                .Returns(new DateTimeOffset(now));

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            _userManager
                .Setup(x => x.FindByIdAsync(user.Id.ToString()))
                .ReturnsAsync(user);

            _userManager
                .Setup(x => x.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Donor" });

            _refreshTokenRepository
                .Setup(x => x.AddAsync(
                    It.IsAny<RefreshToken>(),
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _unitOfWork
                .Setup(x => x.CompleteAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            // Act
            var result = await _authService.RefreshAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data!.AccessToken.Should().Be("new-access-token");
            result.Data.RefreshToken.Should().Be(newRefreshToken);

            token.RevokedAt.Should().Be(now);
            token.ReplacedByTokenId.Should().NotBeNull();

            _refreshTokenRepository.Verify(
                x => x.Update(token),
                Times.Once);

            _refreshTokenRepository.Verify(
                x => x.AddAsync(
                    It.IsAny<RefreshToken>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task LogoutAsync_WhenRequestIsNull_ShouldReturnInvalidToken()
        {
            // Arrange
            RefreshRequest? request = null;

            // Act
            var result = await _authService.LogoutAsync(
                request!,
                Guid.NewGuid(),
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            _tokenService.Verify(
                x => x.HashRefreshToken(It.IsAny<string>()),
                Times.Never);

            _refreshTokenRepository.Verify(
                x => x.GetFirstOrDefaultAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task LogoutAsync_WhenRefreshTokenIsEmpty_ShouldReturnInvalidToken(string refreshToken)
        {
            // Arrange
            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            // Act
            var result = await _authService.LogoutAsync(
                request,
                Guid.NewGuid(),
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            _tokenService.Verify(
                x => x.HashRefreshToken(It.IsAny<string>()),
                Times.Never);

            _refreshTokenRepository.Verify(
                x => x.GetFirstOrDefaultAsync(
                    It.IsAny<System.Linq.Expressions.Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task LogoutAsync_WhenTokenBelongsToAnotherUser_ShouldReturnInvalidToken()
        {
            // Arrange
            var currentTime = new DateTime(2026, 12, 16, 8, 0, 0, DateTimeKind.Utc);
            var tokenOwnerId = Guid.NewGuid();
            var currentUserId = Guid.NewGuid();

            var refreshToken = "valid-refresh-token";
            var hashedToken = "hashed-refresh-token";

            var token = RefreshToken.Create(
                tokenOwnerId,
                hashedToken,
                currentTime.AddDays(-1),
                currentTime.AddDays(7));

            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            _tokenService
                .Setup(x => x.HashRefreshToken(refreshToken))
                .Returns(hashedToken);

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            // Act
            var result = await _authService.LogoutAsync(
                request,
                currentUserId,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            token.RevokedAt.Should().BeNull();

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task LogoutAsync_WhenTokenIsAlreadyRevoked_ShouldReturnInvalidToken()
        {
            // Arrange
            var currentTime = new DateTime(2026, 12, 16, 8, 0, 0, DateTimeKind.Utc);
            var userId = Guid.NewGuid();

            var refreshToken = "revoked-refresh-token";
            var hashedToken = "hashed-refresh-token";

            var token = RefreshToken.Create(
                userId,
                hashedToken,
                currentTime.AddDays(-2),
                currentTime.AddDays(7));

            token.Revoke(currentTime.AddDays(-1));

            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            _tokenService
                .Setup(x => x.HashRefreshToken(refreshToken))
                .Returns(hashedToken);

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            // Act
            var result = await _authService.LogoutAsync(
                request,
                userId,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RefreshTokenInvalid");

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task LogoutAsync_WhenSavingFails_ShouldReturnLogoutFailed()
        {
            // Arrange
            var currentTime = new DateTime(2026, 12, 16, 8, 0, 0, DateTimeKind.Utc);
            var userId = Guid.NewGuid();

            var refreshToken = "valid-refresh-token";
            var hashedToken = "hashed-refresh-token";

            var token = RefreshToken.Create(
                userId,
                hashedToken,
                currentTime.AddDays(-1),
                currentTime.AddDays(7));

            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            _tokenService
                .Setup(x => x.HashRefreshToken(refreshToken))
                .Returns(hashedToken);

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            _timeProvider
                .Setup(x => x.GetUtcNow())
                .Returns(new DateTimeOffset(currentTime));

            _unitOfWork
                .Setup(x => x.CompleteAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _authService.LogoutAsync(
                request,
                userId,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.LogoutFailed");

            token.RevokedAt.Should().Be(currentTime);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task LogoutAsync_WhenTokenIsValid_ShouldRevokeTokenAndReturnSuccess()
        {
            // Arrange
            var currentTime = new DateTime(2026, 12, 16, 8, 0, 0, DateTimeKind.Utc);
            var userId = Guid.NewGuid();

            var refreshToken = "valid-refresh-token";
            var hashedToken = "hashed-refresh-token";

            var token = RefreshToken.Create(
                userId,
                hashedToken,
                currentTime.AddDays(-1),
                currentTime.AddDays(7));

            var request = new RefreshRequest
            {
                RefreshToken = refreshToken
            };

            _tokenService
                .Setup(x => x.HashRefreshToken(refreshToken))
                .Returns(hashedToken);

            _refreshTokenRepository
                .Setup(x => x.GetFirstOrDefaultAsync(
                    It.IsAny<Expression<Func<RefreshToken, bool>>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(token);

            _timeProvider
                .Setup(x => x.GetUtcNow())
                .Returns(new DateTimeOffset(currentTime));

            _unitOfWork
                .Setup(x => x.CompleteAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _authService.LogoutAsync(
                request,
                userId,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            token.RevokedAt.Should().Be(currentTime);

            _unitOfWork.Verify(
                x => x.CompleteAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task GetCurrentUserAsync_WhenUserIdIsEmpty_ShouldReturnInvalidUserId()
        {
            // Arrange
            var userId = Guid.Empty;

            // Act
            var result = await _authService.GetCurrentUserAsync(
                userId,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.InvalidUserId");

            _applicationUserRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);

            _userManager.Verify(
                x => x.GetRolesAsync(It.IsAny<ApplicationUser>()),
                Times.Never);
        }

        [Fact]
        public async Task GetCurrentUserAsync_WhenUserDoesNotExist_ShouldReturnUserNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();

            _applicationUserRepository
                .Setup(x => x.GetByIdAsync(
                    userId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _authService.GetCurrentUserAsync(
                userId,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.UserNotFound");

            _applicationUserRepository.Verify(
                x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()),
                Times.Once);

            _userManager.Verify(
                x => x.GetRolesAsync(It.IsAny<ApplicationUser>()),
                Times.Never);
        }

        [Fact]
        public async Task GetCurrentUserAsync_WhenUserExists_ShouldReturnUserDataAndRoles()
        {
            // Arrange
            var user = ApplicationUser.Create(
                "test@example.com",
                "test@example.com",
                "Test User",
                new DateTime(2026, 12, 16),
                "ar");

            var roles = new List<string> { "Donor" };

            _applicationUserRepository
                .Setup(x => x.GetByIdAsync(
                    user.Id,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            _userManager
                .Setup(x => x.GetRolesAsync(user))
                .ReturnsAsync(roles);

            // Act
            var result = await _authService.GetCurrentUserAsync(
                user.Id,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();

            result.Data!.UserId.Should().Be(user.Id);
            result.Data.FullName.Should().Be("Test User");
            result.Data.Email.Should().Be("test@example.com");
            result.Data.PreferredLanguage.Should().Be("ar");
            result.Data.Roles.Should().BeEquivalentTo(roles);

            _applicationUserRepository.Verify(
                x => x.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()),
                Times.Once);

            _userManager.Verify(
                x => x.GetRolesAsync(user),
                Times.Once);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenRequestIsNull_ShouldReturnInvalidRequest()
        {
            // Arrange
            CreateStaffRequest? request = null;

            // Act
            var result = await _authService.CreateStaffAsync(
                request!,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.InvalidRequest");

            _userManager.Verify(
                x => x.FindByEmailAsync(It.IsAny<string>()),
                Times.Never);

            _userManager.Verify(
                x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenRoleIsNotAllowed_ShouldReturnInvalidStaffRole()
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Donor
            };

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.InvalidStaffRole");

            _userManager.Verify(
                x => x.FindByEmailAsync(It.IsAny<string>()),
                Times.Never);

            _userManager.Verify(
                x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Theory]
        [InlineData("", "test@example.com", "Password123")]
        [InlineData("Test User", "", "Password123")]
        [InlineData("Test User", "test@example.com", "")]
        public async Task CreateStaffAsync_WhenRequiredFieldIsMissing_ShouldReturnInvalidRequest(string fullName,
    string email,string password)
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = fullName,
                Email = email,
                Password = password,
                Role = ApplicationRoles.Admin
            };

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.InvalidRequest");

            _userManager.Verify(
                x => x.FindByEmailAsync(It.IsAny<string>()),
                Times.Never);

            _userManager.Verify(
                x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenPreferredLanguageIsInvalid_ShouldReturnInvalidPreferredLanguage()
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Admin,
                PreferredLanguage = "fr"
            };

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.InvalidPreferredLanguage");

            _userManager.Verify(
                x => x.FindByEmailAsync(It.IsAny<string>()),
                Times.Never);

            _userManager.Verify(
                x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenEmailAlreadyExists_ShouldReturnEmailAlreadyExists()
        {
            // Arrange
            var existingUser = ApplicationUser.Create(
                "test@example.com",
                "test@example.com",
                "Existing User",
                new DateTime(2026, 12, 16));

            var request = new CreateStaffRequest
            {
                FullName = "New User",
                Email = "test@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Admin,
                PreferredLanguage = "en"
            };

            _userManager
                .Setup(x => x.FindByEmailAsync(request.Email))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.EmailAlreadyExists");

            _userManager.Verify(
                x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()),
                Times.Never);

            _userManager.Verify(
                x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenUserCreationFails_ShouldReturnStaffCreationFailed()
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Admin,
                PreferredLanguage = "en"
            };

            _userManager
                .Setup(x => x.FindByEmailAsync(request.Email))
                .ReturnsAsync((ApplicationUser?)null);

            _userManager
                .Setup(x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Password))
                .ReturnsAsync(IdentityResult.Failed(
                    new IdentityError { Code = "PasswordTooShort" }));

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.StaffCreationFailed");

            _userManager.Verify(
                x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    It.IsAny<string>()),
                Times.Never);

            _userManager.Verify(
                x => x.DeleteAsync(It.IsAny<ApplicationUser>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenRoleAssignmentFails_ShouldDeleteCreatedUserAndReturnFailure()
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Admin,
                PreferredLanguage = "en"
            };

            _userManager
                .Setup(x => x.FindByEmailAsync(request.Email))
                .ReturnsAsync((ApplicationUser?)null);

            _userManager
                .Setup(x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Password))
                .ReturnsAsync(IdentityResult.Success);

            _userManager
                .Setup(x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Role))
                .ReturnsAsync(IdentityResult.Failed(
                    new IdentityError { Code = "RoleAssignmentFailed" }));

            _userManager
                .Setup(x => x.DeleteAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RoleAssignmentFailed");

            _userManager.Verify(
                x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Password),
                Times.Once);

            _userManager.Verify(
                x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Role),
                Times.Once);

            _userManager.Verify(
                x => x.DeleteAsync(It.IsAny<ApplicationUser>()),
                Times.Once);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenDataIsValid_ShouldCreateStaffAndAssignRole()
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = "Test Admin",
                Email = "admin@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Admin,
                PreferredLanguage = "ar"
            };

            _userManager
                .Setup(x => x.FindByEmailAsync(request.Email))
                .ReturnsAsync((ApplicationUser?)null);

            _userManager
                .Setup(x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Password))
                .ReturnsAsync(IdentityResult.Success);

            _userManager
                .Setup(x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Role))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();

            _userManager.Verify(
                x => x.CreateAsync(
                    It.Is<ApplicationUser>(user =>
                        user.Email == request.Email &&
                        user.FullName == request.FullName &&
                        user.PreferredLanguage == "ar"),
                    request.Password),
                Times.Once);

            _userManager.Verify(
                x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Role),
                Times.Once);

            _userManager.Verify(
                x => x.DeleteAsync(It.IsAny<ApplicationUser>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenRoleAssignmentAndRollbackFail_ShouldReturnRoleAssignmentFailed()
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Admin,
                PreferredLanguage = "en"
            };

            _userManager
                .Setup(x => x.FindByEmailAsync(request.Email))
                .ReturnsAsync((ApplicationUser?)null);

            _userManager
                .Setup(x => x.CreateAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Password))
                .ReturnsAsync(IdentityResult.Success);

            _userManager
                .Setup(x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Role))
                .ReturnsAsync(IdentityResult.Failed(
                    new IdentityError { Code = "RoleAssignmentFailed" }));

            _userManager
                .Setup(x => x.DeleteAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync(IdentityResult.Failed(
                    new IdentityError { Code = "DeleteFailed" }));

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.RoleAssignmentFailed");

            _userManager.Verify(
                x => x.DeleteAsync(It.IsAny<ApplicationUser>()),
                Times.Once);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenPreferredLanguageIsNull_ShouldDefaultToEnglish()
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Admin,
                PreferredLanguage = null
            };

            _userManager
                .Setup(x => x.FindByEmailAsync(request.Email))
                .ReturnsAsync((ApplicationUser?)null);

            _userManager
                .Setup(x => x.CreateAsync(
                    It.Is<ApplicationUser>(user =>
                        user.PreferredLanguage == "en"),
                    request.Password))
                .ReturnsAsync(IdentityResult.Success);

            _userManager
                .Setup(x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Role))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();

            _userManager.Verify(
                x => x.CreateAsync(
                    It.Is<ApplicationUser>(user =>
                        user.PreferredLanguage == "en"),
                    request.Password),
                Times.Once);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenPreferredLanguageIsUppercase_ShouldNormalizeLanguage()
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Admin,
                PreferredLanguage = "AR"
            };

            _userManager
                .Setup(x => x.FindByEmailAsync(request.Email))
                .ReturnsAsync((ApplicationUser?)null);

            _userManager
                .Setup(x => x.CreateAsync(
                    It.Is<ApplicationUser>(user =>
                        user.PreferredLanguage == "ar"),
                    request.Password))
                .ReturnsAsync(IdentityResult.Success);

            _userManager
                .Setup(x => x.AddToRoleAsync(
                    It.IsAny<ApplicationUser>(),
                    request.Role))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeTrue();
            request.PreferredLanguage.Should().Be("ar");

            _userManager.Verify(
                x => x.CreateAsync(
                    It.Is<ApplicationUser>(user =>
                        user.PreferredLanguage == "ar"),
                    request.Password),
                Times.Once);
        }

        [Fact]
        public async Task CreateStaffAsync_WhenPreferredLanguageIsWhitespace_ShouldReturnInvalidPreferredLanguage()
        {
            // Arrange
            var request = new CreateStaffRequest
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123",
                Role = ApplicationRoles.Admin,
                PreferredLanguage = "   "
            };

            // Act
            var result = await _authService.CreateStaffAsync(
                request,
                CancellationToken.None);

            // Assert
            result.Success.Should().BeFalse();
            result.Error!.Code.Should().Be("Auth.InvalidPreferredLanguage");

            _userManager.Verify(
                x => x.FindByEmailAsync(It.IsAny<string>()),
                Times.Never);
        }


    }
}
