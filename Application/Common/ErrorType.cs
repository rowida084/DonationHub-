using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public enum ErrorType
    {
        Validation,
        Unauthorized,
        Forbidden,
        NotFound,
        Conflict,
        PayloadTooLarge,
        UnprocessableEntity,
        TooManyRequests,
        Failure
    }
}
