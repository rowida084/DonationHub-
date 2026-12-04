using Application.Features.Auth.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Services
{
    public interface IAdminService
    {
        Task<AuthResult> CreateStaffAsync(CreateStaffRequest request);
    }
}
