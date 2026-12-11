using System.Globalization;
using ClickUp.Platform.u20221e646.Folders.Domain.Model.Commands;
using ClickUp.Platform.u20221e646.Folders.Domain.Model.ValueObjects;
using ClickUp.Platform.u20221e646.Folders.Interfaces.Rest.Resources;

namespace ClickUp.Platform.u20221e646.Folders.Interfaces.Rest.Transform;

public static class CreateFolderCommandFromResourceAssembler
{
    public const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>
    ///     Builds the command, converting the text values of the request.
    /// </summary>
    /// <exception cref="ArgumentException">When visibilityType or generatedAt are not valid.</exception>
    public static CreateFolderCommand ToCommandFromResource(CreateFolderResource resource)
    {
        if (!Enum.TryParse<EVisibilityType>(resource.VisibilityType, true, out var visibilityType)
            || !Enum.IsDefined(visibilityType)
            || int.TryParse(resource.VisibilityType, out _))
            throw new ArgumentException("VisibilityType must be PUBLIC, INTERNAL or PRIVATE.");

        if (!DateTime.TryParseExact(resource.GeneratedAt, DateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var generatedAt))
            throw new ArgumentException($"GeneratedAt must have the format {DateFormat}.");

        return new CreateFolderCommand(resource.SpaceId, resource.Name, resource.Description,
            visibilityType, resource.CreatedBy, generatedAt);
    }
}