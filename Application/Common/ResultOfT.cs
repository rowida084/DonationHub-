using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public class ResultOfT<T>
    {
        public  bool Success { get;private set; }
        public string? ErrorCode { get;private set; }
        public T? Data { get; private set; }
        private ResultOfT(bool success,string? errorCode, T? data) //private to make the result from the methods only
        {
            this.Success = success;
            this.ErrorCode = errorCode;
            this.Data = data;
        }
        public static ResultOfT<T> Succeeded(T data)
        {
        return new ResultOfT<T>(true,null,data);
        }
        public static ResultOfT<T> Failed(string errorCode)
        {
            return new ResultOfT<T>(false,errorCode,default(T));
        }
    }
}
