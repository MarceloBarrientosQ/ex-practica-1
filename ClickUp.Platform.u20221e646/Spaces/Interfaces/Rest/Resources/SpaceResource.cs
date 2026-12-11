namespace ClickUp.Platform.u20221e646.Spaces.Interfaces.Rest.Resources;

/// <summary>
///     Space returned by the API.
/// </summary>
public record SpaceResource(int Id, int WorkSpaceId, string Name, string State, string ColorTag);