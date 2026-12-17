# 4. Clean up organisation locations without id through the existing DELETE

Date: 2026-12-17

## Status

Accepted

## Context

From v1.331.1 (the .NET 10 upgrade, released 2026-08-12) until the fix in OR-3905, the API did not run its
FluentValidation request validators. `Be.Vlaanderen.Basisregisters.Api` 27 no longer registers FluentValidation in
MVC, so `TryValidateModel` only checked data annotations.

A client could therefore add an organisation location without `organisationLocationId`. The domain did not refuse
it, so `OrganisationLocationAdded` was stored with an empty id (`""` in the event store, `Guid.Empty` in code).
The result:

- The SQL and Elasticsearch projections skip location events with an empty id (OR-3861), so the location is
  **invisible**: it is not in `GET /v1/organisations/{id}/locations`, the UI or the search index.
- The location **is** part of the aggregate. It still blocks coupling the same location in that period
  (`LocationAlreadyCoupledToInThisPeriod`) and, when it is a main location, adding another main location
  (`OrganisationAlreadyHasAMainLocationInThisPeriod`). This is what support and FA reported.
- `DELETE /v1/organisations/{id}/locations/00000000-0000-0000-0000-000000000000` removes one such location.
  When an organisation has **two or more**, it fails: `Apply(OrganisationLocationRemoved)` looks the location up
  with `Single(id)`, which throws when several share the empty id.

On staging, the impact query found 8 such locations on 5 organisations, two of which have more than one
(3 and 2). Empty location ids also exist from before 2026-08-12 (6 on staging).

OR-3905 restores request validation and makes `Organisation.AddLocation` refuse an empty id, so no new ones can be
created. This ADR covers removing the existing ones.

## Decision

We remove the invisible locations through the **existing API**, `DELETE …/locations/00000000-…`, once per location,
as Algemeen beheerder.

To make that work for organisations with several of them, `Apply(OrganisationLocationRemoved)` removes the
**first** matching location instead of requiring exactly one. Normal ids are unique, so nothing changes for them;
for the empty id, each removal event removes one, also when the events are replayed.

We do not:

- edit or delete events: the event store stays append-only;
- change read models with SQL: Elasticsearch would be left out, and there is nothing to remove there anyway,
  because the projections never wrote these locations;
- add a dedicated cleanup endpoint or runner: the existing endpoint is enough once the lookup is fixed.

## Consequences

- Each cleanup is a normal `OrganisationLocationRemoved` event with the user who made the call, so it shows up
  in the history like any other change.
- The SQL and Elasticsearch projections already skip removals with an empty id, so no projection changes and no
  rebuild are needed.
- The cleanup is per organisation and per location: someone has to call the `DELETE` as many times as the impact
  query reports for that organisation.
- An organisation with several invisible locations can now be cleaned up instead of staying blocked.

## Next steps

1. Deploy this change, together with OR-3905, so no new locations without id can be created.
2. On staging, call the `DELETE` once per invisible location and check with the impact query that none are left.
3. Run the impact query on production, with the start date set to the production deploy of v1.331.1, and clean up
   the organisations it finds the same way. Include the ones from before that date.
4. Still open, not covered by this decision:
   - **Organisation contacts, body contacts and buildings** were also added without id (staging: 17, 5 and 1).
     Their projections do not skip an empty id, and there is no removal event or endpoint for them. Deciding how to
     remove them needs a check of what the SQL and Elasticsearch read models contain, and FA's answer on whether
     "D" in the rechtenmatrix means really deleting.
   - **Keys with an empty value** (staging: 3) and a **contact type with an empty example** (1) can be fixed with the
     existing `PUT` endpoints once the correct values are known.
   - **KBO formal names ended before their start date** (`KboFormalNameLabelRemoved`, staging: 359, written by the
     KBO sync, not through the API) are a separate issue for a separate ticket.
