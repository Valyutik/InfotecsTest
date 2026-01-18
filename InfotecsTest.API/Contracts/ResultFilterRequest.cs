namespace InfotecsTest.API.Contracts;

public record ResultFilterRequest(
    string? Filename,
    DateTime? StartDateFrom,
    DateTime? StartDateTo,
    double? AverageValueFrom,
    double? AverageValueTo,
    double? AverageExecutionTimeFrom,
    double? AverageExecutionTimeTo
);