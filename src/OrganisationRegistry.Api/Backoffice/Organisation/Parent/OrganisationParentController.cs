namespace OrganisationRegistry.Api.Backoffice.Organisation.Parent;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Infrastructure;
using Infrastructure.Search.Filtering;
using Infrastructure.Search.Pagination;
using Infrastructure.Search.Sorting;
using Infrastructure.Swagger.Examples;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SqlServer.Infrastructure;
using SqlServer.Organisation;
using Swashbuckle.AspNetCore.Filters;
using OrganisationRegistry.Api.Backoffice.Organisation.Parent.Responses;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("organisations/{organisationId}/parents")]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Organisaties")]
public class OrganisationParentController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van bovenliggende organisaties op.</summary>
    /// <response code="200">Een lijst van bovenliggende organisaties.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<OrganisationParentListQueryResult>), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(OrganisationParentListExamples))]
    [ActionName("List")]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid organisationId)
    {
        var filtering = Request.ExtractFilteringRequest<OrganisationParentListItem>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var pagedOrganisations = new OrganisationParentListQuery(context, organisationId).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedOrganisations.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok(await pagedOrganisations.Items.ToListAsync());
    }

    /// <summary>Vraag de bovenliggende organisatie op.</summary>
    /// <response code="200">Als de bovenliggende organisatie gevonden is.</response>
    /// <response code="404">Als de bovenliggende organisatie niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OrganisationParentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid organisationId, [FromRoute] Guid id)
    {
        var organisation = await context.OrganisationParentList.FirstOrDefaultAsync(x => x.OrganisationId == organisationId && x.OrganisationOrganisationParentId == id);

        if (organisation == null)
            return NotFound();

        return Ok(new OrganisationParentResponse(organisation));
    }
}
