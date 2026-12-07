namespace OrganisationRegistry.Api.Backoffice.Parameters.Purpose;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Infrastructure;
using Infrastructure.Security;
using OrganisationRegistry.Infrastructure.Authorization;
using Infrastructure.Search.Filtering;
using Infrastructure.Search.Pagination;
using Infrastructure.Search.Sorting;
using Infrastructure.Swagger.Examples;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Queries;
using SqlServer.Infrastructure;
using SqlServer.Purpose;
using Swashbuckle.AspNetCore.Filters;
using OrganisationRegistry.Api.Backoffice.Parameters.Purpose.Responses;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("purposes")]
[OrganisationRegistryAuthorize]
[AllowAnonymous]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Parameters")]
public class PurposeController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van beleidsvelden op.</summary>
    /// <response code="200">Een lijst van beleidsvelden.</response>
    [HttpGet]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(PurposeListExamples))]
    [ProducesResponseType(typeof(List<PurposeResponse>), StatusCodes.Status200OK)]
    [ActionName("List")]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context)
    {
        var filtering = Request.ExtractFilteringRequest<PurposeListItem>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var pagedPurposes = new PurposeListQuery(context).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedPurposes.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok((await pagedPurposes.Items.ToListAsync()).ConvertAll(item => new PurposeResponse(item)));
    }

    /// <summary>Vraag een beleidsveld op.</summary>
    /// <response code="200">Als het beleidsveld gevonden is.</response>
    /// <response code="404">Als het beleidsveld niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PurposeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid id)
    {
        var key = await context.PurposeList.FirstOrDefaultAsync(x => x.Id == id);

        if (key == null)
            return NotFound();

        return Ok(new PurposeResponse(key));
    }
}
