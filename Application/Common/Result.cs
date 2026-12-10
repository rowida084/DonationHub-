namespace Application.Common
{
    public class Result
    {
        public bool Success { get; private set; }
        public Error? Error { get; private set; }

        private Result(bool success, Error error)
        {
            Success = success;
            Error = error;
        }

        public static Result Succeeded()
        {
            return new Result(true, null);
        }

        public static Result Failed(Error error)
        {
            return new Result(false, error);
        }
    }
}
