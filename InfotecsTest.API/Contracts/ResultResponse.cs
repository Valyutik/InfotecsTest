namespace InfotecsTest.API.Contracts;

public record ResultResponse(
    string Filename,
    double DeltaTimeSeconds,
    DateTime StartDate,
    double AverageExecutionTime,
    double AverageValue,
    double MedianValue,
    double MaxValue,
    double MinValue);