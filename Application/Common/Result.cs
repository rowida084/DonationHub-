using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public class Result
    {
        public bool Success { get; private set; }
        public string? ErrorCode { get; private set; }

        private Result(bool success, string? errorCode)
        {
            Success = success;
            ErrorCode = errorCode;
        }

        public static Result Succeeded()
        {
            return new Result(true, null);
        }

        public static Result Failed(string errorCode)
        {
            return new Result(false, errorCode);
        }
    }
}
