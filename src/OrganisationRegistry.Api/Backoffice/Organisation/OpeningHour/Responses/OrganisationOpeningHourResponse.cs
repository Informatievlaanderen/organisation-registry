namespace OrganisationRegistry.Api.Backoffice.Organisation.OpeningHour.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationOpeningHourResponse(Guid OrganisationOpeningHourId, Guid OrganisationId, TimeSpan Opens, TimeSpan Closes, DayOfWeek? DayOfWeek, DateTime? ValidFrom, DateTime? ValidTo)
{
    public OrganisationOpeningHourResponse(OrganisationOpeningHourListItem projectionItem)
        : this(projectionItem.OrganisationOpeningHourId, projectionItem.OrganisationId, projectionItem.Opens, projectionItem.Closes, projectionItem.DayOfWeek, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
