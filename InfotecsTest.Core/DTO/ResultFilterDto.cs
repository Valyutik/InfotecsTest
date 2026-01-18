namespace InfotecsTest.Core.DTO;

public record ResultFilterDto(
    string? Filename,
    DateTime? StartDateFrom,
    DateTime? StartDateTo,
    double? AverageValueFrom,
    double? AverageValueTo,
    double? AverageExecutionTimeFrom,
    double? AverageExecutionTimeTo
);