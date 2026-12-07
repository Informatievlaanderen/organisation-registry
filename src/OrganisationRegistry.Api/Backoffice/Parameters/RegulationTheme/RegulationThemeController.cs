namespace OrganisationRegistry.Api.Backoffice.Parameters.RegulationTheme;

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
using SqlServer.RegulationTheme;
using Swashbuckle.AspNetCore.Filters;
using OrganisationRegistry.Api.Backoffice.Parameters.RegulationTheme.Responses;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("regulationthemes")]
[OrganisationRegistryAuthorize]
[AllowAnonymous]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Parameters")]
public class RegulationThemeController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van regelgevingthema's op.</summary>
    /// <response code="200">Een lijst van regelgevingthema's.</response>
    [HttpGet]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(RegulationThemeListExamples))]
    [ProducesResponseType(typeof(List<RegulationThemeResponse>), StatusCodes.Status200OK)]
    [ActionName("List")]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context)
    {
        var filtering = Request.ExtractFilteringRequest<RegulationThemeListItem>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var pagedRegulationThemes = new RegulationThemeListQuery(context).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedRegulationThemes.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok((await pagedRegulationThemes.Items.ToListAsync()).ConvertAll(item => new RegulationThemeResponse(item)));
    }

    /// <summary>Vraag een regelgevingthema op.</summary>
    /// <response code="200">Als het regelgevingsthema gevonden is.</response>
    /// <response code="404">Als het regelgevingsthema niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RegulationThemeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid id)
    {
        var key = await context.RegulationThemeList.FirstOrDefaultAsync(x => x.Id == id);

        if (key == null)
            return NotFound();

        return Ok(new RegulationThemeResponse(key));
    }
}
