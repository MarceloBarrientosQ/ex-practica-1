using ClickUp.Platform.u20221e646.Shared.Domain.Model.Errors;

namespace ClickUp.Platform.u20221e646.Folders.Domain.Model.Errors;

public static class FoldersErrors
{
    public static readonly Error SpaceNotFound =
        Error.NotFound("Folders.SpaceNotFound", "The specified space does not exist.");

    public static readonly Error InvalidFolder =
        Error.Validation("Folders.InvalidFolder", "The folder data is not valid.");
}