using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth
{
    public class AuthResultOfT<T>
    {
        public  bool Success { get;private set; }
        public string? ErrorCode { get;private set; }
        public T? Data { get; private set; }
        private AuthResultOfT(bool success,string? errorCode, T? data) //private to make the result from the methods only
        {
            this.Success = success;
            this.ErrorCode = errorCode;
            this.Data = data;
        }
        public static AuthResultOfT<T> Succeeded(T data)
        {
        return new AuthResultOfT<T>(true,null,data);
        }
        public static AuthResultOfT<T> Failed(string errorCode)
        {
            return new AuthResultOfT<T>(false,errorCode,default(T));
        }
    }
}
