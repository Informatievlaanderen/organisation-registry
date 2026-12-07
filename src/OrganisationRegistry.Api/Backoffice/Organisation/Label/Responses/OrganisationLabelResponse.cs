namespace OrganisationRegistry.Api.Backoffice.Organisation.Label.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationLabelResponse(Guid OrganisationLabelId, Guid OrganisationId, Guid LabelTypeId, string LabelTypeName, string LabelValue, DateTime? ValidFrom, DateTime? ValidTo, string? Source, bool IsEditable)
{
    public OrganisationLabelResponse(OrganisationLabelListItem projectionItem)
        : this(projectionItem.OrganisationLabelId, projectionItem.OrganisationId, projectionItem.LabelTypeId, projectionItem.LabelTypeName, projectionItem.LabelValue, projectionItem.ValidFrom, projectionItem.ValidTo, projectionItem.Source, projectionItem.IsEditable)
    {
    }
}
