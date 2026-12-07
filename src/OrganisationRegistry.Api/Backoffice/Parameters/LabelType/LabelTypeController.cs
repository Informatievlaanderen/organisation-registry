namespace OrganisationRegistry.Api.Backoffice.Parameters.LabelType;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Handling.Authorization;
using Infrastructure;
using Infrastructure.Search.Filtering;
using Infrastructure.Search.Pagination;
using Infrastructure.Search.Sorting;
using Infrastructure.Security;
using Infrastructure.Swagger.Examples;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganisationRegistry.Infrastructure.AppSpecific;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Configuration;
using Queries;
using SqlServer.Infrastructure;
using SqlServer.LabelType;
using Swashbuckle.AspNetCore.Filters;
using OrganisationRegistry.Api.Backoffice.Parameters.LabelType.Responses;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("labeltypes")]
[OrganisationRegistryAuthorize]
[AllowAnonymous]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Parameters")]
public class LabelTypeController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van labeltypes op.</summary>
    /// <response code="200">Een lijst van benamingstypes.</response>
    [HttpGet]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(LabelTypeListExamples))]
    [ProducesResponseType(typeof(List<LabelTypeListItemResult>), StatusCodes.Status200OK)]
    [ActionName("List")]
    public async Task<IActionResult> Get(
        [FromServices] OrganisationRegistryContext context,
        [FromServices] IMemoryCaches memoryCaches,
        [FromServices] ISecurityService securityService,
        [FromServices] IOrganisationRegistryConfiguration configuration,
        [FromQuery] Guid? forOrganisationId)
    {
        var filtering = Request.ExtractFilteringRequest<LabelTypeListItem>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var user = await securityService.GetUser(User);
        Func<Guid, bool> isAuthorizedForLabelType = labelTypeId =>
            !forOrganisationId.HasValue ||
            LabelPolicy.ForCreate(
                    memoryCaches.OvoNumbers[forOrganisationId.Value],
                    memoryCaches.UnderVlimpersManagement.Contains(forOrganisationId.Value),
                    labelTypeId)
                .Check(user)
                .IsSuccessful;

        var pagedLabelTypes = new LabelTypeListQuery(context, configuration, isAuthorizedForLabelType).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedLabelTypes.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok(await pagedLabelTypes.Items.ToListAsync());
    }

    /// <summary>Vraag een labeltype op.</summary>
    /// <response code="200">Als het benamingstype gevonden is.</response>
    /// <response code="404">Als het benamingstype niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(LabelTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context,
        [FromRoute] Guid id)
    {
        var key = await context.LabelTypeList.FirstOrDefaultAsync(x => x.Id == id);

        if (key == null)
            return NotFound();

        return Ok(new LabelTypeResponse(key));
    }
}
