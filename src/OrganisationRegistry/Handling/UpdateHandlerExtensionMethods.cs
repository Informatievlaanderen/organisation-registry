namespace OrganisationRegistry.Handling;

using System.Linq;
using Authorization;
using Body;
using Infrastructure.Authorization;
using Infrastructure.Configuration;
using Infrastructure.Domain;
using Organisation;
using Organisation.Commands;

public static class UpdateHandlerExtensionMethods
{
    public static UpdateHandler<Organisation> WithChildPolicy(this UpdateHandler<Organisation> source)
        => source.WithPolicy(
            organisation => new ChildPolicy(
                organisation.State.OvoNumber,
                organisation.State.UnderVlimpersManagement));

    /// <summary>
    /// Authorization for managing an already-existing organisation's parent
    /// coupling (<see cref="Permission.CanManageParent"/>), evaluated against
    /// the organisation being reparented (the aggregate loaded by
    /// <see cref="UpdateHandler{TAggregate}.For"/>, i.e. the command's own
    /// <c>Id</c>) — not the target parent organisation.
    /// </summary>
    public static UpdateHandler<Organisation> WithParentPolicy(this UpdateHandler<Organisation> source)
        => source.WithPolicy(
            organisation => new OrganisationPolicy(
                Permission.CanManageParent,
                organisation.State.OvoNumber,
                organisation.State.UnderVlimpersManagement));

    public static UpdateHandler<Organisation> WithContactPolicy(this UpdateHandler<Organisation> source)
        => source.WithPolicy(organisation => new ContactPolicy(organisation.State.OvoNumber));

    public static UpdateHandler<Organisation> WithKboPolicy(this UpdateHandler<Organisation> source)
        => source.WithPolicy(_ => new KboPolicy());

    public static UpdateHandler<Organisation> WithVlimpersManagementPolicy(this UpdateHandler<Organisation> source)
        => source.WithPolicy(_ => new VlimpersManagementPolicy());

    public static UpdateHandler<Organisation> WithFunctionPolicy(this UpdateHandler<Organisation> source)
        => source.WithPolicy(organisation => new FunctionPolicy(organisation.State.OvoNumber));

    public static UpdateHandler<Organisation> WithBuildingPolicy(this UpdateHandler<Organisation> source)
        => source.WithPolicy(organisation => new BuildingPolicy(organisation.State.OvoNumber));

    public static UpdateHandler<Organisation> WithRelationPolicy(this UpdateHandler<Organisation> source)
        => source.WithPolicy(organisation => new RelationPolicy(organisation.State.OvoNumber));

    public static UpdateHandler<Organisation> WithLocationPolicy(this UpdateHandler<Organisation> source)
        => source.WithPolicy(organisation => new LocationPolicy(organisation.State.OvoNumber));

    public static UpdateHandler<Organisation> WithLabelPolicy(
        this UpdateHandler<Organisation> source,
        AddOrganisationLabel message)
        => source.WithPolicy(
            organisation => LabelPolicy.ForCreate(
                organisation.State.OvoNumber,
                organisation.State.UnderVlimpersManagement,
                message.LabelTypeId));

    public static UpdateHandler<Organisation> WithLabelPolicy(
        this UpdateHandler<Organisation> source,
        UpdateOrganisationLabel message)
        => source.WithPolicy(
            organisation => LabelPolicy.ForUpdate(
                organisation.State.OvoNumber,
                organisation.State.UnderVlimpersManagement,
                organisation.State.OrganisationLabels
                    .Single(x => x.OrganisationLabelId == message.OrganisationLabelId).LabelTypeId,
                message.LabelTypeId));

    public static UpdateHandler<Organisation> WithKeyPolicy(
        this UpdateHandler<Organisation> source,
        AddOrganisationKey message)
        => source.WithPolicy(
            organisation => new KeyPolicy(
                organisation.State.UnderVlimpersManagement,
                message.KeyTypeId));

    public static UpdateHandler<Organisation> WithKeyPolicy(
        this UpdateHandler<Organisation> source,
        UpdateOrganisationKey message)
        => source.WithPolicy(
            organisation => new KeyPolicy(
                organisation.State.UnderVlimpersManagement,
                message.KeyTypeId));

    /// <summary>
    /// Removing a key carries no KeyTypeId of its own (see
    /// <see cref="RemoveOrganisationKey"/>), so the
    /// keytype being touched is looked up from the key being removed, same
    /// as <see cref="WithLabelPolicy(UpdateHandler{Organisation}, UpdateOrganisationLabel)"/>
    /// does for labels. This mirrors Add/Update so a VlimpersBeheerder may
    /// only remove a Vlimpers-managed key on a Vlimpers-managed organisation,
    /// instead of any key via the previous unrestricted
    /// <see cref="Permission.CanManageKeys"/> presence check.
    /// </summary>
    public static UpdateHandler<Organisation> WithKeyPolicy(
        this UpdateHandler<Organisation> source,
        RemoveOrganisationKey message)
        => source.WithPolicy(
            organisation => new KeyPolicy(
                organisation.State.UnderVlimpersManagement,
                organisation.State.OrganisationKeys
                    .Single(key => key.OrganisationKeyId == message.OrganisationKeyId)
                    .KeyTypeId));

    public static UpdateHandler<Organisation> WithOrganisationClassificationTypePolicy(
        this UpdateHandler<Organisation> source,
        AddOrganisationOrganisationClassification message)
        => source.WithPolicy(
            organisation =>
                new OrganisationClassificationTypePolicy(
                    organisation.State.OvoNumber,
                    message.OrganisationClassificationTypeId));

    public static UpdateHandler<Organisation> WithOrganisationClassificationTypePolicy(
        this UpdateHandler<Organisation> source,
        UpdateOrganisationOrganisationClassification message)
        => source.WithPolicy(
            organisation =>
                new OrganisationClassificationTypePolicy(
                    organisation.State.OvoNumber,
                    message.OrganisationClassificationTypeId));

    public static UpdateHandler<Organisation> WithCapacityPolicy(
        this UpdateHandler<Organisation> source,
        AddOrganisationCapacity message)
        => source.WithPolicy(
            organisation =>
                new CapacityPolicy(
                    organisation.State.OvoNumber,
                    organisation.State.UnderVlimpersManagement,
                    message.CapacityId));

    public static UpdateHandler<Organisation> WithCapacityPolicy(
        this UpdateHandler<Organisation> source,
        UpdateOrganisationCapacity message)
        => source.WithPolicy(
            organisation =>
                new CapacityPolicy(
                    organisation.State.OvoNumber,
                    organisation.State.UnderVlimpersManagement,
                    message.CapacityId));

    public static UpdateHandler<Organisation> WithCapacityPolicy(
        this UpdateHandler<Organisation> source,
        RemoveOrganisationCapacity message)
        => source.WithPolicy(
            organisation =>
                new CapacityPolicy(
                    organisation.State.OvoNumber,
                    organisation.State.UnderVlimpersManagement,
                    organisation.State.OrganisationCapacities
                        .Where(capacity => capacity.OrganisationCapacityId == message.OrganisationCapacityId)
                        .Select(capacity => capacity.CapacityId)
                        .FirstOrDefault()));

    /// <summary>
    /// Authorization on <see cref="Permission.CanManageOrganisation"/>: AlgemeenBeheerder/Developer only.
    /// </summary>
    public static UpdateHandler<Organisation> RequiresBeheerderForOrganisationButNotUnderVlimpersManagement(
        this UpdateHandler<Organisation> source)
        => source.WithPolicy(
            organisation => new OrganisationPolicy(
                Permission.CanManageOrganisation,
                organisation.State.OvoNumber,
                organisation.State.UnderVlimpersManagement));

    /// <summary>
    /// Authorization for <c>UpdateOrganisationInfo</c>: the user may edit at least one group of
    /// organisation-info fields, see <see cref="OrganisationInfoPolicy"/>.
    /// </summary>
    public static UpdateHandler<Organisation> RequiresBeheerderForOrganisationInfo(
        this UpdateHandler<Organisation> source)
        => source.WithPolicy(
            organisation => new OrganisationInfoPolicy(
                organisation.State.OvoNumber,
                organisation.State.UnderVlimpersManagement));

    /// <summary>
    /// Authorization for the four fields whose management is reserved to
    /// Vlimpers (<see cref="Permission.CanManageOrganisationInfoLimitedToVlimpers"/>):
    /// AlgemeenBeheerder/Developer unrestricted, VlimpersBeheerder only for
    /// organisations currently under Vlimpers management. DecentraalBeheerder never
    /// passes this check; on their own organisation that is not under Vlimpers
    /// management they change these fields via <see cref="RequiresBeheerderForOrganisationInfo"/>.
    /// </summary>
    public static UpdateHandler<Organisation> RequiresBeheerderForOrganisationLimitedToVlimpers(
        this UpdateHandler<Organisation> source)
        => source.WithPolicy(
            organisation => new OrganisationPolicy(
                Permission.CanManageOrganisationInfoLimitedToVlimpers,
                organisation.State.OvoNumber,
                organisation.State.UnderVlimpersManagement));

    /// <summary>
    /// Authorization for the organisation fields <em>not</em> reserved to
    /// Vlimpers (<see cref="Permission.CanManageOrganisationInfoNotLimitedToVlimpers"/>):
    /// AlgemeenBeheerder/Developer unrestricted, DecentraalBeheerder for their
    /// own organisation regardless of Vlimpers-management status.
    /// VlimpersBeheerder never passes this check.
    /// </summary>
    public static UpdateHandler<Organisation> RequiresBeheerderForOrganisationNotLimitedToVlimpers(
        this UpdateHandler<Organisation> source)
        => source.WithPolicy(
            organisation => new OrganisationPolicy(
                Permission.CanManageOrganisationInfoNotLimitedToVlimpers,
                organisation.State.OvoNumber,
                organisation.State.UnderVlimpersManagement));

    /// <summary>
    /// Authorization for terminating an organisation
    /// (<see cref="Permission.CanTerminateOrganisation"/>): AlgemeenBeheerder/
    /// Developer unrestricted, VlimpersBeheerder only for organisations
    /// currently under Vlimpers management. DecentraalBeheerder never passes.
    /// </summary>
    public static UpdateHandler<Organisation> RequiresBeheerderForTerminatingOrganisation(
        this UpdateHandler<Organisation> source)
        => source.WithPolicy(
            organisation => new OrganisationPolicy(
                Permission.CanTerminateOrganisation,
                organisation.State.OvoNumber,
                organisation.State.UnderVlimpersManagement));

    public static UpdateHandler<TAggregate> RequiresPermission<TAggregate>(
        this UpdateHandler<TAggregate> source,
        Permission permission)
        where TAggregate : AggregateRoot
        => source.WithPolicy(_ => new RequiresPermissionPolicy(permission));

    public static UpdateHandler<Body> WithBodyPolicy(this UpdateHandler<Body> source, Permission permission)
        => source.WithPolicy(body => new BodyPolicy(permission, body.Id, body.CurrentOrganisationId));

    public static UpdateHandler<TAggregate> WithPeoplePolicy<TAggregate>(this UpdateHandler<TAggregate> source)
        where TAggregate : AggregateRoot
        => source.WithPolicy(_ => new PeoplePolicy());
}
