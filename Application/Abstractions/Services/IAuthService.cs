using Application.Features.Auth;
using Application.Features.Auth.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Services
{
    public interface IAuthService
    {
         Task<AuthResult> RegisterAsync(RegisterRequest request);
         Task<AuthResultOfT<LoginResponse>> LoginAsync(LoginRequest request);
        Task<AuthResultOfT<LoginResponse>> RefreshAsync(RefreshRequest request);
        Task<AuthResult> LogoutAsync(RefreshRequest request,Guid userId);
        Task<AuthResultOfT<CurrentUserResponse>> GetCurrentUserAsync(Guid userId);
    }
}
