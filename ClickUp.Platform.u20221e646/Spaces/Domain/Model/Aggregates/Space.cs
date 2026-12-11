using System.Text.RegularExpressions;
using ClickUp.Platform.u20221e646.Shared.Domain.Model.Aggregates.Internal;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.ValueObjects;

namespace ClickUp.Platform.u20221e646.Spaces.Domain.Model.Aggregates;

/// <summary>
///     Space aggregate root.
/// </summary>
public partial class Space : AggregateRoot
{
    private static readonly Regex HexColor = new("^#?[0-9A-Fa-f]{6}$");
    
    public SpaceId Id { get; private set; }
    public int WorkSpaceId { get; private set; }
    public string Name { get; private set; }
    public EState State { get; private set; }
    public string ColorTag { get; private set; }
    
    /// <summary>
    ///   Constructor para EF Core.
    /// </summary>
    protected Space()
    {
        Name = string.Empty;
        ColorTag = string.Empty;
    }
    
    
    /// <summary>
    ///   Constructor para crear un nuevo espacio.
    /// </summary>
    /// <param name="workSpaceId"></param>
    /// <param name="name"></param>
    /// <param name="state"></param>
    /// <param name="colorTag"></param>
    /// <exception cref="ArgumentException"></exception>
    public Space(int workSpaceId, string name, EState state, string colorTag)
    {
        if (workSpaceId <= 0) throw new ArgumentException("WorkSpaceId must be positive.");
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!Enum.IsDefined(state)) throw new ArgumentException("State must be ACTIVE or INACTIVE.");
        if (!HexColor.IsMatch(colorTag)) throw new ArgumentException("ColorTag must be hexadecimal.");

        WorkSpaceId = workSpaceId;
        Name = name;
        State = state;
        ColorTag = colorTag;
    }
    
    /// <summary>
    ///    Renombra el espacio con el nombre proporcionado.
    /// </summary>
    public void UpdateName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }
}