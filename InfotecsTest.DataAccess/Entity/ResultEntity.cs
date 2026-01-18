namespace InfotecsTest.DataAccess.Entity;

public class ResultEntity
{
    public int Id { get; init; }
    
    public string Filename { get; init; } = string.Empty;
    
    public double DeltaTimeSeconds { get; init; }

    public DateTime StartDate { get; init; }

    public double AverageExecutionTime { get; init; }
    
    public double AverageValue { get; init; }
    
    public double MedianValue { get; init; }
    
    public double MaxValue { get; init; }
    
    public double MinValue { get; init; }
}