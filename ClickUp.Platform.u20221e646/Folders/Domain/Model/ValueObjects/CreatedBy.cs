namespace ClickUp.Platform.u20221e646.Folders.Domain.Model.ValueObjects;

public record CreatedBy
{
    public string Value { get; init; }

    public CreatedBy() => Value = string.Empty;

    public CreatedBy(string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(value);
        Value = value.Trim();
    }
}