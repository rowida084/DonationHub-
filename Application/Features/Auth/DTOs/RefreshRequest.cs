using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.DTOs
{
    public  class RefreshRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}
