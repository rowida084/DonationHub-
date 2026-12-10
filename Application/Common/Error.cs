using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public record Error(
       string Code,
       string Message,
       ErrorType Type,
         Dictionary<string, string[]>? Errors = null
   );
}
