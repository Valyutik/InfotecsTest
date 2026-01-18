namespace InfotecsTest.Core.Model;

public class Result
{
    private Result(string filename, double deltaTimeSeconds, DateTime startDate, double averageExecutionTime, double averageValue, double medianValue, double maxValue, double minValue)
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
    
    public static Result Create(string id, double deltaTimeSeconds, DateTime startDate, double averageExecutionTime, double averageValue, double medianValue, double maxValue, double minValue)
    {
        return new Result(id, deltaTimeSeconds, startDate, averageExecutionTime, averageValue, medianValue, maxValue, minValue);
    }
}