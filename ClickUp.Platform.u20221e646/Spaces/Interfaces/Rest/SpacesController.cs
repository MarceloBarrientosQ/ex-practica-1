using System.Net.Mime;
using ClickUp.Platform.u20221e646.Spaces.Application.QueryServices;
using ClickUp.Platform.u20221e646.Spaces.Domain.Model.Queries;
using ClickUp.Platform.u20221e646.Spaces.Interfaces.Rest.Resources;
using ClickUp.Platform.u20221e646.Spaces.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace ClickUp.Platform.u20221e646.Spaces.Interfaces.Rest;

/// <summary>
///     REST endpoints of the Spaces bounded context.
/// </summary>
/// <remarks>Marcelo Barrientos Quispe</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Spaces")]
public class SpacesController(ISpaceQueryService spaceQueryService) : ControllerBase
{
    /// <summary>
    ///     Gets all the stored spaces.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The list of spaces.</returns>
    [HttpGet]
    [EndpointSummary("Get all spaces")]
    [EndpointDescription("Returns a list of all spaces stored in the system.")]
    [ProducesResponseType(typeof(IEnumerable<SpaceResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllSpaces(CancellationToken cancellationToken)
    {
        var spaces = await spaceQueryService.Handle(new GetAllSpacesQuery(), cancellationToken);
        return Ok(spaces.Select(SpaceResourceFromEntityAssembler.ToResourceFromEntity));
    }
}