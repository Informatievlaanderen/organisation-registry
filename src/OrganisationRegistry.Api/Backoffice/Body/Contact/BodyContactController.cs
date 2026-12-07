namespace OrganisationRegistry.Api.Backoffice.Body.Contact;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Infrastructure;
using OrganisationRegistry.Api.Infrastructure.Search.Filtering;
using OrganisationRegistry.Api.Infrastructure.Search.Pagination;
using OrganisationRegistry.Api.Infrastructure.Search.Sorting;
using OrganisationRegistry.Api.Infrastructure.Swagger.Examples;
using OrganisationRegistry.SqlServer.Body;
using OrganisationRegistry.SqlServer.Infrastructure;
using Swashbuckle.AspNetCore.Filters;
using OrganisationRegistry.Api.Backoffice.Body.Contact.Responses;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("bodies/{bodyId}/contacts")]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Organen")]
public class BodyContactController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van contacten voor een orgaan op.</summary>
    /// <response code="200">Een lijst van contacten voor een orgaan.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<BodyContactListQueryResult>), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(BodyContactListExamples))]
    [ActionName("List")]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid bodyId)
    {
        var filtering = Request.ExtractFilteringRequest<BodyContactListItemFilter>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var pagedBodies = new BodyContactListQuery(context, bodyId).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedBodies.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok(await pagedBodies.Items.ToListAsync());
    }

    /// <summary>Vraag een contact voor een orgaan op.</summary>
    /// <response code="200">Als het contact gevonden is.</response>
    /// <response code="404">Als het contact niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BodyContactResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid bodyId, [FromRoute] Guid id)
    {
        var organisation = await context.BodyContactList.FirstOrDefaultAsync(x => x.BodyId == bodyId && x.BodyContactId == id);

        if (organisation == null)
            return NotFound();

        return Ok(new BodyContactResponse(organisation));
    }
}
