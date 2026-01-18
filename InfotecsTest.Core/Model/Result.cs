namespace InfotecsTest.Core.Model;

public class Result
{
    private Result(string filename, double deltaTimeSeconds, DateTime startDate, double averageExecutionTime,
        double averageValue, double medianValue, double maxValue, double minValue)
    {
        Filename = filename;
        DeltaTimeSeconds = deltaTimeSeconds;
        StartDate = startDate;
        AverageExecutionTime = averageExecutionTime;
        AverageValue = averageValue;
        MedianValue = medianValue;
        MaxValue = maxValue;
        MinValue = minValue;
    }

    public string Filename { get; }

    public double DeltaTimeSeconds { get; }

    public DateTime StartDate { get; }

    public double AverageExecutionTime { get; }

    public double AverageValue { get; }

    public double MedianValue { get; }

    public double MaxValue { get; }

    public double MinValue { get; }

    public static (Result, string) Create(string filename, double deltaTimeSeconds, DateTime startDate,
        double averageExecutionTime, double averageValue, double medianValue, double maxValue, double minValue)
    {
        var error = string.Empty;

        if (string.IsNullOrWhiteSpace(filename))
            error = "Filename cannot be null or empty";

        if (deltaTimeSeconds <= 0)
            error = "DeltaTimeSeconds must be greater than 0";

        if (averageExecutionTime < 0)
            error = "AverageExecutionTime cannot be negative";

        if (maxValue < minValue)
            error = "MaxValue cannot be less than MinValue";

        return (new Result(filename, deltaTimeSeconds, startDate, averageExecutionTime, averageValue, medianValue, maxValue, minValue),
            error);
    }
}