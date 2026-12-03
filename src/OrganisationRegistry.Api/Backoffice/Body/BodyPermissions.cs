namespace OrganisationRegistry.Api.Backoffice.Body;

using System;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Authorization.Restrictions;

/// <summary>
/// Per-body (orgaan) capability summary for the current caller, returned in the <c>permissions</c> property of the body
/// detail response so the UI can gate tabs and actions without re-deriving
/// authorization.
///
/// Each feature flag answers "may this user manage this feature on this body?".
/// A holder of an unrestricted grant (AlgemeenBeheerder, OrgaanBeheerder, ...)
/// passes for every body; a DecentraalBeheerder only passes for a body that
/// belongs to their own organisation or a child organisation (i.e. present in
/// <see cref="IUser.Bodies"/>).
/// </summary>
public class BodyPermissions
{
    /// <summary>Whether the caller may edit this body. Requires <see cref="Permission.CanManageBodies"/> for this body.</summary>
    public bool CanEdit { get; }

    /// <summary>Whether the caller may delete this body. Evaluated with the same permission as <see cref="CanEdit"/>.</summary>
    public bool CanDelete { get; }
    /// <summary>Whether the caller may manage the contacts of this body. Requires <see cref="Permission.BodiesCanManageContacts"/> for this body.</summary>
    public bool CanManageContacts { get; }
    /// <summary>Whether the caller may manage the seats of this body. Requires <see cref="Permission.BodiesCanManageSeats"/> for this body.</summary>
    public bool CanManageSeats { get; }
    /// <summary>Whether the caller may manage the mandates of this body. Requires <see cref="Permission.BodiesCanManageMandates"/> for this body.</summary>
    public bool CanManageMandates { get; }
    /// <summary>Whether the caller may manage the lifecycle phases of this body. Requires <see cref="Permission.BodiesCanManageLifecycles"/> for this body.</summary>
    public bool CanManageLifecycle { get; }
    /// <summary>Whether the caller may manage the linked organisations of this body. Requires <see cref="Permission.BodiesCanManageOrganisations"/> for this body.</summary>
    public bool CanManageOrganisations { get; }
    /// <summary>Whether the caller may manage the formal frameworks (toepassingsgebieden) of this body. Requires <see cref="Permission.BodiesCanManageFormalFrameworks"/> for this body.</summary>
    public bool CanManageFormalFrameworks { get; }
    /// <summary>Whether the caller may manage the MEP data of this body. Requires <see cref="Permission.BodiesCanManageMep"/> for this body.</summary>
    public bool CanManageMep { get; }
    /// <summary>Whether the caller may manage the classifications of this body. Requires <see cref="Permission.BodiesCanManageClassifications"/> for this body.</summary>
    public bool CanManageClassifications { get; }

    private BodyPermissions(
        bool canEdit,
        bool canDelete,
        bool canManageContacts,
        bool canManageSeats,
        bool canManageMandates,
        bool canManageLifecycle,
        bool canManageOrganisations,
        bool canManageFormalFrameworks,
        bool canManageMep,
        bool canManageClassifications)
    {
        CanEdit = canEdit;
        CanDelete = canDelete;
        CanManageContacts = canManageContacts;
        CanManageSeats = canManageSeats;
        CanManageMandates = canManageMandates;
        CanManageLifecycle = canManageLifecycle;
        CanManageOrganisations = canManageOrganisations;
        CanManageFormalFrameworks = canManageFormalFrameworks;
        CanManageMep = canManageMep;
        CanManageClassifications = canManageClassifications;
    }

    public static BodyPermissions For(IUser user, Guid bodyId, Guid? organisationId = null)
    {
        var userContext = new UserContext(user);
        var bodyContext = new BodyContext(bodyId, organisationId);

        bool Satisfies(Permission permission)
            => user.IsSatisfiedFor(permission, userContext, bodyContext);

        return new BodyPermissions(
            canEdit: Satisfies(Permission.CanManageBodies),
            canDelete: Satisfies(Permission.CanManageBodies),
            canManageContacts: Satisfies(Permission.BodiesCanManageContacts),
            canManageSeats: Satisfies(Permission.BodiesCanManageSeats),
            canManageMandates: Satisfies(Permission.BodiesCanManageMandates),
            canManageLifecycle: Satisfies(Permission.BodiesCanManageLifecycles),
            canManageOrganisations: Satisfies(Permission.BodiesCanManageOrganisations),
            canManageFormalFrameworks: Satisfies(Permission.BodiesCanManageFormalFrameworks),
            canManageMep: Satisfies(Permission.BodiesCanManageMep),
            canManageClassifications: Satisfies(Permission.BodiesCanManageClassifications));
    }
}
