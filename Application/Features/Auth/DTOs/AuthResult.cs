using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.DTOs
{
    public class AuthResult
    {
        public bool Success { get; private set; }
        public string? ErrorCode { get; private set; }

        private AuthResult(bool success, string? errorCode)
        {
            Success = success;
            ErrorCode = errorCode;
        }

        public static AuthResult Succeeded()
        {
            return new AuthResult(true, null);
        }

        public static AuthResult Failed(string errorCode)
        {
            return new AuthResult(false, errorCode);
        }
    }
}
