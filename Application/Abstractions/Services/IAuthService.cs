using Application.Common;
using Application.Features.Auth.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Services
{
    public interface IAuthService
    {
         Task<Result> RegisterAsync(RegisterRequest request);
         Task<ResultOfT<LoginResponse>> LoginAsync(LoginRequest request);
        Task<ResultOfT<LoginResponse>> RefreshAsync(RefreshRequest request);
        Task<Result> LogoutAsync(RefreshRequest request,Guid userId);
        Task<ResultOfT<CurrentUserResponse>> GetCurrentUserAsync(Guid userId);
        Task<Result> LogoutAsync(string refreshToken, Guid userId);
    }
}
