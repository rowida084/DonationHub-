using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.DTOs
{
    public class LoginResult
    {
        public bool Success { get;private set; }
        public string ErrorCode { get;private set; } = string.Empty;
        public LoginResponse? Data { get; private set; }

    }
}
