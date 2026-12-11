using ClickUp.Platform.u20221e646.Folders.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Folders.Domain.Model.Commands;
using ClickUp.Platform.u20221e646.Shared.Application.Model;

namespace ClickUp.Platform.u20221e646.Folders.Application.CommandServices;

/// <summary>
///     Write operations of the Folders bounded context.
/// </summary>
public interface IFolderCommandService
{
    Task<Result<Folder>> Handle(CreateFolderCommand command, CancellationToken cancellationToken);
}