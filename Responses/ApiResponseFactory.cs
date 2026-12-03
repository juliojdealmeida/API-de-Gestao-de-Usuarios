namespace API_de_Gestão_de_Usuários.Responses;

public static class ApiResponseFactory
{
    public const string StopwatchItemKey = "ResponseStopwatch";

    public static ApiResponse<T> Create<T>(HttpContext context, T data)
    {
        var stopwatch = context.Items[StopwatchItemKey] as System.Diagnostics.Stopwatch;
        var elapsedMilliseconds = stopwatch?.ElapsedMilliseconds ?? 0;

        return new ApiResponse<T>(data, DateTime.UtcNow, elapsedMilliseconds);
    }
}
