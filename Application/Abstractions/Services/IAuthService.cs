using Application.Common;
using Application.Features.Auth.DTOs;

namespace Application.Abstractions.Services
{
    public interface IAuthService
    {
        Task<Result> RegisterAsync(RegisterRequest request, CancellationToken ct);
        Task<ResultOfT<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct);
        Task<ResultOfT<LoginResponse>> RefreshAsync(RefreshRequest request, CancellationToken ct);
        Task<Result> LogoutAsync(RefreshRequest request, Guid userId,CancellationToken ct);
        Task<ResultOfT<CurrentUserResponse>> GetCurrentUserAsync(Guid userId, CancellationToken ct);
    }
}
