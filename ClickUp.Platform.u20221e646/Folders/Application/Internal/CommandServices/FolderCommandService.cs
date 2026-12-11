using ClickUp.Platform.u20221e646.Folders.Application.CommandServices;
using ClickUp.Platform.u20221e646.Folders.Domain.Model.Aggregates;
using ClickUp.Platform.u20221e646.Folders.Domain.Model.Commands;
using ClickUp.Platform.u20221e646.Folders.Domain.Model.Errors;
using ClickUp.Platform.u20221e646.Folders.Domain.Repositories;
using ClickUp.Platform.u20221e646.Shared.Application.Model;
using ClickUp.Platform.u20221e646.Shared.Domain.Model.Errors;
using ClickUp.Platform.u20221e646.Shared.Domain.Repositories;
using ClickUp.Platform.u20221e646.Spaces.Interfaces.Alc;

namespace ClickUp.Platform.u20221e646.Folders.Application.Internal.CommandServices;

public class FolderCommandService(IFolderRepository folderRepository,
    ISpacesContextFacade spacesContextFacade,
    IUnitOfWork unitOfWork) : IFolderCommandService
{
    public async Task<Result<Folder>> Handle(CreateFolderCommand command, CancellationToken cancellationToken)
    {
        // 1. The space must exist: asked through the ACL, never through the Spaces repository.
        if (!await spacesContextFacade.ExistsSpaceByIdAsync(command.SpaceId, cancellationToken))
            return Result<Folder>.Failure(FoldersErrors.SpaceNotFound);

        // 2. The aggregate checks its own rules.
        Folder folder;
        try
        {
            folder = new Folder(command);
        }
        catch (ArgumentException exception)
        {
            return Result<Folder>.Failure(Error.Validation(FoldersErrors.InvalidFolder.Code, exception.Message));
        }

        // 3. Save. The FolderRegisteredEvent is published after this, by the interceptor.
        await folderRepository.AddAsync(folder, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<Folder>.Success(folder);
    }
}