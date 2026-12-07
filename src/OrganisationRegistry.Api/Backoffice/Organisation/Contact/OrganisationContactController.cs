namespace OrganisationRegistry.Api.Backoffice.Organisation.Contact;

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
using OrganisationRegistry.Api.Backoffice.Organisation.Contact.Responses;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("organisations/{organisationId}/contacts")]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Organisaties")]
public class OrganisationContactController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van contacten voor een organisatie op.</summary>
    /// <response code="200">Een lijst van contacten voor een organisatie.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<OrganisationContactListQueryResult>), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(OrganisationContactListExamples))]
    [ActionName("List")]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromServices] ISecurityService securityService, [FromServices] IMemoryCaches memoryCaches, [FromRoute] Guid organisationId)
    {
        var filtering = Request.ExtractFilteringRequest<OrganisationContactListItemFilter>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var pagedOrganisations = new OrganisationContactListQuery(context, memoryCaches, organisationId, await securityService.GetUser(User)).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedOrganisations.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok(await pagedOrganisations.Items.ToListAsync());
    }

    /// <summary>Vraag een contact voor een organisatie op.</summary>
    /// <response code="200">Als het contact gevonden is.</response>
    /// <response code="404">Als het contact niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OrganisationContactResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid organisationId, [FromRoute] Guid id)
    {
        var organisation = await context.OrganisationContactList.FirstOrDefaultAsync(x => x.OrganisationContactId == id);

        if (organisation == null)
            return NotFound();

        return Ok(new OrganisationContactResponse(organisation));
    }
}
