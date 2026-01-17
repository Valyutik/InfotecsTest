namespace InfotecsTest.Core.Model;

public class DataRecord
{
    private DataRecord(DateTime date, int executionTime, double value)
    {
        Date = date;
        ExecutionTime = executionTime;
        Value = value;
    }

    public DateTime Date { get; }

    public int ExecutionTime { get; }

    public double Value { get; }

    public static (DataRecord, string) Create(DateTime date, int executionTime, double value)
    {
        var error = string.Empty;

        var minDate = new DateTime(2000, 1, 1);
        var maxDate = DateTime.UtcNow;

        if (date < minDate)
        {
            error = $"The date cannot be earlier than {minDate:dd.MM.yyyy}";
        }

        if (date > maxDate)
        {
            error = "The date cannot be later than the current date.";
        }

        if (executionTime < 0)
        {
            error = "The execution time cannot be less than 0.";
        }

        if (value < 0)
        {
            error = "The value of the indicator cannot be less than 0.";
        }

        var entity = new DataRecord(date, executionTime, value);
        return (entity, error);
    }
}