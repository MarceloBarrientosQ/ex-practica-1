using ClickUp.Platform.u20221e646.Shared.Domain.Model.ValueObjects;

namespace ClickUp.Platform.u20221e646.Spaces.Domain.Model.ValueObjects;

/// <summary>
///     Strongly typed identifier of a space.
/// </summary>
public readonly record struct SpaceId(int Value) : IEntityId<int>
{
    public static implicit operator int(SpaceId id) => id.Value;
    public static implicit operator SpaceId(int value) => new(value);
    public override string ToString() => Value.ToString();
}