namespace OrganisationRegistry.Api.Backoffice.Organisation.FormalFramework;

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
using OrganisationRegistry.Infrastructure.AppSpecific;
using OrganisationRegistry.Infrastructure.Authorization;
using SqlServer.Infrastructure;
using SqlServer.Organisation;
using Swashbuckle.AspNetCore.Filters;
using OrganisationRegistry.Api.Backoffice.Organisation.FormalFramework.Responses;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("organisations/{organisationId}/formalframeworks")]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Organisaties")]
public class OrganisationFormalFrameworkController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van toepassingsgebieden voor een organisatie op.</summary>
    /// <response code="200">Een lijst van toepassingsgebieden voor een organisatie.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<OrganisationFormalFrameworkListQueryResult>), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(OrganisationFormalFrameworkListExamples))]
    [ActionName("List")]
    public async Task<IActionResult> Get(
        [FromServices] OrganisationRegistryContext context,
        [FromServices] IMemoryCaches memoryCaches,
        [FromServices] ISecurityService securityService,
        [FromRoute] Guid organisationId)
    {
        var filtering = Request.ExtractFilteringRequest<OrganisationFormalFrameworkListItemFilter>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var pagedOrganisations = new OrganisationFormalFrameworkListQuery(
                context,
                memoryCaches,
                await securityService.GetUser(User),
                organisationId
            )
            .Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedOrganisations.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok(await pagedOrganisations.Items.ToListAsync());
    }

    /// <summary>Vraag een toepassingsgebied voor een organisatie op.</summary>
    /// <response code="200">Als het toepassingsgebied gevonden is.</response>
    /// <response code="404">Als het toepassingsgebied niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OrganisationFormalFrameworkResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid organisationId, [FromRoute] Guid id)
    {
        var organisation = await context.OrganisationFormalFrameworkList.FirstOrDefaultAsync(x => x.OrganisationId == organisationId && x.OrganisationFormalFrameworkId == id);

        if (organisation == null)
            return NotFound();

        return Ok(new OrganisationFormalFrameworkResponse(organisation));
    }
}
