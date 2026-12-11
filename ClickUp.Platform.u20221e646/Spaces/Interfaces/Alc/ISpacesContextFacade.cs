namespace ClickUp.Platform.u20221e646.Spaces.Interfaces.Alc;

public interface ISpacesContextFacade
{
    Task<bool> ExistsSpaceByIdAsync(int spaceId, CancellationToken cancellationToken);

}