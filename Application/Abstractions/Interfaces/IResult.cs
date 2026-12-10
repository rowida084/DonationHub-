namespace Application.Abstractions.Interfaces
{
    public interface IResult<TSelf>
        where TSelf : IResult<TSelf>
    {
        static abstract TSelf ValidationFailure(
            Dictionary<string, string[]> errors
        );
    }
}