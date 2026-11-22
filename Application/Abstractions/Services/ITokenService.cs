using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Services
{
    public interface ITokenService
    {
        public  string GenerateAccessToken(Guid userId,string email,
            IEnumerable<string> role);
    }
}
