using ClickUp.Platform.u20221e646.Shared.Domain.Model.ValueObjects;

namespace ClickUp.Platform.u20221e646.Folders.Domain.Model.ValueObjects;

public readonly record struct FolderId(int Value) : IEntityId<int>
{
    public static implicit operator int(FolderId id) => id.Value;
    public static implicit operator FolderId(int value) => new(value);
    public override string ToString() => Value.ToString();
}