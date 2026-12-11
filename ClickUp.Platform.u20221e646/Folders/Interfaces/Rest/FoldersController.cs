using System.Net.Mime;
using ClickUp.Platform.u20221e646.Folders.Application.CommandServices;
using ClickUp.Platform.u20221e646.Folders.Interfaces.Rest.Resources;
using ClickUp.Platform.u20221e646.Folders.Interfaces.Rest.Transform;
using ClickUp.Platform.u20221e646.Shared.Domain.Model.Errors;
using ClickUp.Platform.u20221e646.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace ClickUp.Platform.u20221e646.Folders.Interfaces.Rest;

/// <summary>
///     REST endpoints of the Folders bounded context.
/// </summary>
/// <remarks>Marcelo Barrientos Quispe</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Folders")]
public class FoldersController(
    IFolderCommandService folderCommandService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>
    ///     Registers a new folder in an existing space.
    /// </summary>
    /// <param name="resource">The folder data.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The created folder, with its generated id.</returns>
    [HttpPost]
    [EndpointSummary("Register a folder")]
    [EndpointDescription("Registers a folder. The space must exist and generatedAt cannot be in the future.")]
    [ProducesResponseType(typeof(FolderResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateFolder([FromBody] CreateFolderResource resource,
        CancellationToken cancellationToken)
    {
        Domain.Model.Commands.CreateFolderCommand command;
        try
        {
            command = CreateFolderCommandFromResourceAssembler.ToCommandFromResource(resource);
        }
        catch (ArgumentException exception)
        {
            return problemDetailsFactory.CreateProblemDetails(this, StatusCodes.Status400BadRequest, (Enum?)null, exception.Message);
        }

        var result = await folderCommandService.Handle(command, cancellationToken);
        if (result.IsFailure)
        {
            var statusCode = result.DomainError.Type == EErrorType.NotFound
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status400BadRequest;
            return problemDetailsFactory.CreateProblemDetails(this, statusCode, (Enum?)null, result.Message);
        }

        return StatusCode(StatusCodes.Status201Created,
            FolderResourceFromEntityAssembler.ToResourceFromEntity(result.Value!));
    }
}