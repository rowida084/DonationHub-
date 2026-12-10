using Application.Abstractions.Interfaces;

namespace Application.Common
{
    public class ResultOfT<T> : IResult<ResultOfT<T>>
    {
        public bool Success { get; private set; }
        public Error? Error { get; private set; }
        public T? Data { get; private set; }
        private ResultOfT(bool success, Error? error, T? data) //private to make the result from the methods only
        {
            this.Success = success;
            this.Error = error;
            this.Data = data;
        }
        public static ResultOfT<T> Succeeded(T data)
        {
            return new ResultOfT<T>(true, null, data);
        }
        public static ResultOfT<T> Failed(Error error)
        {
            return new ResultOfT<T>(false, error, default(T));
        }
        public static ResultOfT<T> ValidationFailure(Dictionary<string, string[]> errors)
        {
            return Failed(new Error(
                "Validation.Failed",
                "One or more validation errors occurred.",
                ErrorType.Validation,
                errors
            ));
        }
    }
}
