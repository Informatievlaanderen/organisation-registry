## [1.348.7](https://github.com/informatievlaanderen/organisation-registry/compare/v1.348.6...v1.348.7) (2026-12-23)


### Bug Fixes

* **or-3910:** never limit an algemeen beheerder to an OVO scope in organisation lists ([f01f8cd](https://github.com/informatievlaanderen/organisation-registry/commit/f01f8cdd63afdae1f3d6a4c259e7f776fc466627))
* **or-3910:** recompute the cached OVO scope when the login's organisation claims change ([5c9b37c](https://github.com/informatievlaanderen/organisation-registry/commit/5c9b37ceb8d5eea7feb1e49f0af769ed162b2a2c))

## [1.348.6](https://github.com/informatievlaanderen/organisation-registry/compare/v1.348.5...v1.348.6) (2026-12-17)


### Bug Fixes

* **or-3906:** restore pre role-based rights for daughters and parents ([b7fdcd1](https://github.com/informatievlaanderen/organisation-registry/commit/b7fdcd191d149750f4a7bcac64ba74b459bf5216))

## [1.348.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.348.4...v1.348.5) (2026-12-17)


### Bug Fixes

* allow removing several organisation locations without id ([863f74a](https://github.com/informatievlaanderen/organisation-registry/commit/863f74ab6fac476346361c7fd5229fcdded0dbf9))
* **or-3905:** allow registering a body without organisation again ([2ec0dfe](https://github.com/informatievlaanderen/organisation-registry/commit/2ec0dfe166a465e95a3a4e4b4f65a35cc7af5a0c))
* **or-3905:** run FluentValidation request validators again ([d52b1c5](https://github.com/informatievlaanderen/organisation-registry/commit/d52b1c5ca5c5481d29c49bc64cd54d7d3396cbe6))

## [1.348.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.348.3...v1.348.4) (2026-12-17)


### Bug Fixes

* **or-3881:** decide editable organisation info fields per role in UpdateOrganisationInfo ([5b2bd66](https://github.com/informatievlaanderen/organisation-registry/commit/5b2bd669c8373b5a12b02ca8486844d7ec71b64a))
* **or-3881:** legacy UI sends organisation info updates to PUT /organisations/{id} ([53b217e](https://github.com/informatievlaanderen/organisation-registry/commit/53b217e1e0cf581c5066be0ba6bfdbaed0d09255))
* **or-3881:** merge organisation info PUT endpoints into PUT /organisations/{id} ([5c5122a](https://github.com/informatievlaanderen/organisation-registry/commit/5c5122addc9917fe37f6c4498b46c3bfb7077f24))

## [1.348.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.348.2...v1.348.3) (2026-12-15)


### Bug Fixes

* **or-3895:** role vo medewerker should also be able to read reports ([53abe8f](https://github.com/informatievlaanderen/organisation-registry/commit/53abe8f5cbb31dca0b58b5b1aed0a7b0a7c41c85))

## [1.348.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.348.1...v1.348.2) (2026-12-07)


### Bug Fixes

* **3880:** cleanup docs page ([0644136](https://github.com/informatievlaanderen/organisation-registry/commit/0644136098d381a35341d28d0c4bb20e22bf0be4))

## [1.348.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.348.0...v1.348.1) (2026-12-03)


### Bug Fixes

* **3880:** cleanup docs page ([3864243](https://github.com/informatievlaanderen/organisation-registry/commit/38642436ebc8b88154ed5957cd38d8c9676cb1c7))
* **OR-3880:** swagger docs + openapi json ([43025b5](https://github.com/informatievlaanderen/organisation-registry/commit/43025b5289748ecc95da534a66b03c7dea03d317))

# [1.348.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.347.2...v1.348.0) (2026-12-02)


### Bug Fixes

* **OR-3876:** fix tests ([0dbeea8](https://github.com/informatievlaanderen/organisation-registry/commit/0dbeea8440568a618573b28e4074353bcfb3f0c5))


### Features

* **OR-3876:** add parameters:read permission for role AlgemeenBeheerder ([4fb8e21](https://github.com/informatievlaanderen/organisation-registry/commit/4fb8e21e6c5c6f8aa701724eb0078a15394eea39))

## [1.347.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.347.1...v1.347.2) (2026-12-01)


### Bug Fixes

* or-3861 require organisationLocationId when adding an organisation location ([4ac8eac](https://github.com/informatievlaanderen/organisation-registry/commit/4ac8eacb1b93a016e4dedac4f9d99cdcb3f9a83b))

## [1.347.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.347.0...v1.347.1) (2026-11-27)


### Bug Fixes

* or-3785 speed up code search for exact OVO/KBO/Orafin codes ([94c1bf1](https://github.com/informatievlaanderen/organisation-registry/commit/94c1bf1ca16ed3a0c711c4321059e1e649bd88ba))

# [1.347.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.346.4...v1.347.0) (2026-11-26)


### Bug Fixes

* **search:** partial code now matches in overview API test ([b0e7250](https://github.com/informatievlaanderen/organisation-registry/commit/b0e7250e5a3d6ef90212bd2f69e89084583ad44c))


### Features

* **OR-3785:** partial match on code search + covering index ([ac105d2](https://github.com/informatievlaanderen/organisation-registry/commit/ac105d273794c13a1b456e9d5ef01ce88827da40))


### Performance Improvements

* **search:** parameterize code search term to avoid per-term EF query cache entries ([0fd64a8](https://github.com/informatievlaanderen/organisation-registry/commit/0fd64a88d8fc4816bfe1c87492cc7b30256e8719))

## [1.346.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.346.3...v1.346.4) (2026-11-25)


### Bug Fixes

* rename acm VoMedewerker role ([13b65fd](https://github.com/informatievlaanderen/organisation-registry/commit/13b65fddd8d9bc1852c255f3286c08b186794d20))

## [1.346.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.346.2...v1.346.3) (2026-11-24)


### Bug Fixes

* or-3834 allow vlimpersbeheerder to terminate organisations under vlimpers management ([7a60197](https://github.com/informatievlaanderen/organisation-registry/commit/7a601971feee017970fb4f099b7396a5b46bbb89))
* or-3836 legay UI support multi organisation ([4898bb7](https://github.com/informatievlaanderen/organisation-registry/commit/4898bb73572fc469b62224064ff8d7b24c90f389))
* or-3836 legay UI support multi organisation ([e06d54b](https://github.com/informatievlaanderen/organisation-registry/commit/e06d54bf8c1785706058655df26fe7983d9e0e12))

## [1.346.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.346.1...v1.346.2) (2026-11-23)


### Bug Fixes

*  or-3836 new rol "medewerker" ([9ef9793](https://github.com/informatievlaanderen/organisation-registry/commit/9ef9793d3b81b615ac66738df720d1bbbbbb0c6b))

## [1.346.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.346.0...v1.346.1) (2026-11-20)


### Bug Fixes

* or-3785 rebuild empty projections in a hosted service instead of during startup ([6c9eb76](https://github.com/informatievlaanderen/organisation-registry/commit/6c9eb7622d10646fa69a85905f405c2e7e30838a))

# [1.346.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.345.1...v1.346.0) (2026-11-20)


### Features

* or-3785 add code field to organisation overview filter ([81ac435](https://github.com/informatievlaanderen/organisation-registry/commit/81ac43575acead2185772a17dadd55cb08094fd7))
* or-3785 add code normalizer for overview search ([c7caaba](https://github.com/informatievlaanderen/organisation-registry/commit/c7caabaad86ba2d56f0a7bc835a08cf696fc6dba))
* or-3785 add dedicated read model for the organisation overview ([eec34f7](https://github.com/informatievlaanderen/organisation-registry/commit/eec34f7edf5ef3dc5664ba47bd190c663418f3b8))
* or-3785 add overview endpoint with code filter ([25fc0fe](https://github.com/informatievlaanderen/organisation-registry/commit/25fc0fed3ede1b00a7839af377e795c528de72c6))
* or-3785 project ovo, kbo and key codes into overview read model ([3444129](https://github.com/informatievlaanderen/organisation-registry/commit/3444129b2e8cd7825c1fe2eed3915c70f9edd4d0))
* or-3785 rebuild whitelisted empty projections on api startup ([e2af5be](https://github.com/informatievlaanderen/organisation-registry/commit/e2af5bee46f4d5ff203ffa6f767356c39d4d301d))
* or-3785 set orafin key type from key type list when not configured ([62a4bf6](https://github.com/informatievlaanderen/organisation-registry/commit/62a4bf6d94bb9991e897852132181b69d877d692))

## [1.345.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.345.0...v1.345.1) (2026-11-20)


### Bug Fixes

* or-3780 canManageContacts false for vo decentraal beheerder ([36d64d7](https://github.com/informatievlaanderen/organisation-registry/commit/36d64d78a1d61a73be2ae142c66202c9bb6f9295))
* support single organisation multi-roles ([f02f1f8](https://github.com/informatievlaanderen/organisation-registry/commit/f02f1f8f770c164339a4b77541fe6f6cdd05a5c7))

# [1.345.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.344.2...v1.345.0) (2026-11-19)


### Features

* show wegwijs renewal disclaimer on the home page ([0ed0893](https://github.com/informatievlaanderen/organisation-registry/commit/0ed089315524256471025ce81638e2ad566e91c3))

## [1.344.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.344.1...v1.344.2) (2026-11-18)


### Bug Fixes

* show login hint instead of 'no data' on capacities and functions ([cbb09aa](https://github.com/informatievlaanderen/organisation-registry/commit/cbb09aabee9c82c1cefd75330d9804afb09220da))

## [1.344.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.344.0...v1.344.1) (2026-11-13)


### Bug Fixes

* add distributed cache for tokenexchange acm ([0e13035](https://github.com/informatievlaanderen/organisation-registry/commit/0e1303582b28737347d54a02994bfb1ed7561218))
* add logging ([9b1e959](https://github.com/informatievlaanderen/organisation-registry/commit/9b1e95956cb4ff3e33663e878126230179f83aea))
* enable cache ([5cadfaf](https://github.com/informatievlaanderen/organisation-registry/commit/5cadfafe2d487476882bfa4a8758f71700ec3260))
* integration tests ([0c74afe](https://github.com/informatievlaanderen/organisation-registry/commit/0c74afece57d9b6aee889de35ab6aeca15822aed))
* keycloack exception ([4bc6006](https://github.com/informatievlaanderen/organisation-registry/commit/4bc60060a9a078c1fb9fde0fea4681f797c5bf98))
* restore orafin permissions to before rework. prevent dubble introspection for m2m ([9a504b2](https://github.com/informatievlaanderen/organisation-registry/commit/9a504b2ae9905e9f9757e3bf57f25b670d4c5587))
* set logger to debug ([4a71f8d](https://github.com/informatievlaanderen/organisation-registry/commit/4a71f8decb89dd9c9d9d3aaf7555808b99dc897d))
* units tests ([b098a69](https://github.com/informatievlaanderen/organisation-registry/commit/b098a69c35a58ecda6c21b0f347ec9477dff117d))
* units tests ([7e1b0f3](https://github.com/informatievlaanderen/organisation-registry/commit/7e1b0f3e8fb342c8362dc8671a68a45718d63d10))

# [1.344.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.343.0...v1.344.0) (2026-11-09)


### Features

* log authentication failure/success for edit api ([92c264d](https://github.com/informatievlaanderen/organisation-registry/commit/92c264da45316c9ffa3214a66164f099e2b6a5a6))

# [1.343.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.342.3...v1.343.0) (2026-10-29)


### Bug Fixes

* or-3412 fix failing api integration tests in ci ([5ed00c8](https://github.com/informatievlaanderen/organisation-registry/commit/5ed00c89452dc0365dfc1b4e096c6afad205a77c))
* or-3412 make function type integration tests projection-aware ([cafd795](https://github.com/informatievlaanderen/organisation-registry/commit/cafd7950156b9acb87ce98b0e34e76a95aeb6dfe))
* or-3412 prevent sync service from dying on single item failure ([3bf1547](https://github.com/informatievlaanderen/organisation-registry/commit/3bf1547048503e64586fdbd6ede0dc55ee41b541))
* or-3412 recompute capacity removal flag and add tests ([a6e8fbf](https://github.com/informatievlaanderen/organisation-registry/commit/a6e8fbf1d6881f5d9337060dca2b6e645eef857d))
* or-3412 recompute removal flag when a link is repointed to another function type ([42a3dd2](https://github.com/informatievlaanderen/organisation-registry/commit/42a3dd2b8d8e3239151551b225a16c8a535dbe20))
* or-3412 revert capacity flagging on add/update ([e3fa7fc](https://github.com/informatievlaanderen/organisation-registry/commit/e3fa7fc8e231f5fea224cf378a28a6bd4b7e8f2e))


### Features

* or-3412 add body mandate removal to the body aggregate ([c3f9d0b](https://github.com/informatievlaanderen/organisation-registry/commit/c3f9d0b5fc1c26df1d619e71af6c1dc31e3a69f3))
* or-3412 add delete action to the function type overview ([f5293f7](https://github.com/informatievlaanderen/organisation-registry/commit/f5293f79d4b5f5c0ed0690b4d25ce1c5c6907c49))
* or-3412 add delete endpoint for function types ([f30dc17](https://github.com/informatievlaanderen/organisation-registry/commit/f30dc1775d49a3626d81e0968bea90c98809d69c))
* or-3412 add remaining projections tests and ui fixes for function type removal ([c3c70d9](https://github.com/informatievlaanderen/organisation-registry/commit/c3c70d945d627131e2e74a751e66f91f6588e1b9))
* or-3412 hide deleted function types from function type lists ([3ba69c7](https://github.com/informatievlaanderen/organisation-registry/commit/3ba69c74d1e76ef0c30f535347298f9028534a5d))
* or-3412 schedule cleanup of links to removed function types ([79c6f4f](https://github.com/informatievlaanderen/organisation-registry/commit/79c6f4f093e04b47495edb9ce6687e3ae7b456b4))

## [1.342.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.342.2...v1.342.3) (2026-10-28)


### Bug Fixes

* patch ([6cf4085](https://github.com/informatievlaanderen/organisation-registry/commit/6cf4085a29f28caa5078ae657e394e8e598b0775))

## [1.342.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.342.1...v1.342.2) (2026-10-27)


### Bug Fixes

* or-3114 add idempotency-key support & handle duplicate identifier collisions ([a14ee03](https://github.com/informatievlaanderen/organisation-registry/commit/a14ee039a7595ab27c8549e81fd0a013257a66e5))
* or-3114 add organisationId in ui to get classifications for org ([6d72c15](https://github.com/informatievlaanderen/organisation-registry/commit/6d72c1579713f3378547aa16a43cf41a0c7cd44c))
* or-3114 allow decentraal beheerder to edit own org even under vlimpers management ([a0a8a5a](https://github.com/informatievlaanderen/organisation-registry/commit/a0a8a5a51643840dff705874a062d7f826fa2357))
* or-3114 allow reading keytypes for anonymous callers ([6b387d3](https://github.com/informatievlaanderen/organisation-registry/commit/6b387d3ae4419215e3d30cbd9fd4282b78c51ef6))

## [1.342.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.342.0...v1.342.1) (2026-10-20)


### Bug Fixes

* or-3114 allow anonymous access on public parameter lists ([6fb44c4](https://github.com/informatievlaanderen/organisation-registry/commit/6fb44c4b3fba6434b29424460f7e284f8d8a77eb))
* or-3114 remove canManageNames from OrganisationPermissions ([db6f16c](https://github.com/informatievlaanderen/organisation-registry/commit/db6f16c6b4d462953eb987601b02257978c54204))

# [1.342.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.341.0...v1.342.0) (2026-10-20)


### Bug Fixes

* or-3114 authorize VlimpersBeheerder with Vlimpers-allowed capacities ([02143e3](https://github.com/informatievlaanderen/organisation-registry/commit/02143e315025adfcf2c3c0744cfbfeaa81faade6))
* or-3114 update nav-bar roles ([fb7d629](https://github.com/informatievlaanderen/organisation-registry/commit/fb7d6297d00b98ffddd7862ab79c9eac672ee00a))


### Features

* or-3114 remove cjm role ([12f8f2b](https://github.com/informatievlaanderen/organisation-registry/commit/12f8f2b5ff49f9fd8175b34cba7ebd7cbe3c7ba9))

# [1.341.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.340.8...v1.341.0) (2026-10-19)


### Bug Fixes

* or-3732 extract OVO claims for VoDecentraalBeheerder in TokenExchange ([810f762](https://github.com/informatievlaanderen/organisation-registry/commit/810f76238a2fc4ff7c34e27890f1211ebad62fb1))


### Features

* or-3732 add VoDecentraalBeheerder role with permission mapping ([c54ce16](https://github.com/informatievlaanderen/organisation-registry/commit/c54ce160f83e9cdadd10324301466743e0cb0ae6))
* or-3732 add VoDecentraalBeheerder to OrganisationRegistryTokenBuilder ([504c641](https://github.com/informatievlaanderen/organisation-registry/commit/504c64144273f9e32a333ffc1ce141d0d73c3146))
* or-3732 voDecentraalBeheerder equals DecentraalBeheerder, never CanManageContacts ([ed26915](https://github.com/informatievlaanderen/organisation-registry/commit/ed26915f8e01a0bde47af8c0affc4c33a9a440c7))
* or-3732 wire VoDecentraalBeheerder into auth pipeline ([9bef69f](https://github.com/informatievlaanderen/organisation-registry/commit/9bef69f5f4aaf99b9a7e05ef4012bc8ebffba2dd))

## [1.340.8](https://github.com/informatievlaanderen/organisation-registry/compare/v1.340.7...v1.340.8) (2026-10-16)


### Bug Fixes

* or-3114 set FormalFrameworkPolicy to include isUnderVlimpersManagement ([75e5ea5](https://github.com/informatievlaanderen/organisation-registry/commit/75e5ea5a5cf2345d03a6a3cd68f8f10f290c0b1c))

## [1.340.7](https://github.com/informatievlaanderen/organisation-registry/compare/v1.340.6...v1.340.7) (2026-10-15)


### Bug Fixes

* use label type list to validate label type name uniqueness ([5a4970b](https://github.com/informatievlaanderen/organisation-registry/commit/5a4970b4326cfc47af3030bc3efd98f0c874e62f))

## [1.340.6](https://github.com/informatievlaanderen/organisation-registry/compare/v1.340.5...v1.340.6) (2026-10-14)


### Bug Fixes

* or-3114 add CanManageBodies to org ([e71830b](https://github.com/informatievlaanderen/organisation-registry/commit/e71830be8b0fbfa7e769d3ea605edeb04149f840))
* or-3114 use restriction-aware KeyPolicy for RemoveOrganisationKey ([35b2c66](https://github.com/informatievlaanderen/organisation-registry/commit/35b2c66ac0b9bd9fad17645851aad7427e09d362))

## [1.340.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.340.4...v1.340.5) (2026-10-13)


### Bug Fixes

* ci pipeline testresults ([#1380](https://github.com/informatievlaanderen/organisation-registry/issues/1380)) ([4b8f7fc](https://github.com/informatievlaanderen/organisation-registry/commit/4b8f7fcf4b0aa68d66e81fa11fb7396346c5cf1e))

## [1.340.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.340.3...v1.340.4) (2026-10-09)


### Bug Fixes

* disable hrm for API ([806ec83](https://github.com/informatievlaanderen/organisation-registry/commit/806ec83e53316714d289c00ba04661dac793c9e2))
* or-3613 refactor and speedup integrationTests + properly dipose objects ([4007600](https://github.com/informatievlaanderen/organisation-registry/commit/400760098de120bb62b43e4c573fde254fb823e4))
* reduce local logging ([e9016a0](https://github.com/informatievlaanderen/organisation-registry/commit/e9016a0ef95c12be1780820ed82374239c8f6e76))

## [1.340.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.340.2...v1.340.3) (2026-10-07)


### Bug Fixes

* add debugger support to K3D cluster ([c32b316](https://github.com/informatievlaanderen/organisation-registry/commit/c32b316d832f4590cade3aa39e07cd8870623aab))
* add missing telepresence cmd ([3f76ab4](https://github.com/informatievlaanderen/organisation-registry/commit/3f76ab434916a5399b0166b6506351a4727fedd9))

## [1.340.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.340.1...v1.340.2) (2026-10-06)


### Bug Fixes

* feedback code review ([f4cd446](https://github.com/informatievlaanderen/organisation-registry/commit/f4cd4464079c233a84c2e08e60b15bf4e27b0154))
* or-3583 restrict anonymous access to organisation capacity & function endpoints ([7fd19d0](https://github.com/informatievlaanderen/organisation-registry/commit/7fd19d0483bc7c752a448abc368a4de3ae544061))

## [1.340.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.340.0...v1.340.1) (2026-10-06)


### Bug Fixes

* add RoleDisplayNames ([d487d89](https://github.com/informatievlaanderen/organisation-registry/commit/d487d897a669b49e6868bf4f4cfbf95af195e397))
* ci speedup test ([d74ff40](https://github.com/informatievlaanderen/organisation-registry/commit/d74ff40c444d4f65149b2bc1f898d0c473063de9))
* or-3597 add missing CanDelete on bodies ([610b399](https://github.com/informatievlaanderen/organisation-registry/commit/610b3994541f1bf63ddceb6df2eb94cab569920a))
* seperate units tests ([ccc4aed](https://github.com/informatievlaanderen/organisation-registry/commit/ccc4aeda6f62b2956f9838da41623fe09207f7fa))
* tilt ci ([641a627](https://github.com/informatievlaanderen/organisation-registry/commit/641a627fedc146ceaf86679f328567988cf8a19b))
* traffic routing ([8a3799d](https://github.com/informatievlaanderen/organisation-registry/commit/8a3799df0f46dc8ecb6b8e2085c23e113171baf4))

# [1.340.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.339.4...v1.340.0) (2026-10-01)


### Bug Fixes

* change the policy for bodies ([ceb4e8b](https://github.com/informatievlaanderen/organisation-registry/commit/ceb4e8b1bc103feeeb02caa5fac08d348033cd24))
* discover parent/child dynamically in ApiFixture ([b8789db](https://github.com/informatievlaanderen/organisation-registry/commit/b8789db6ca9e6496d0630138dc3e3d0415ef50fb))
* discover parent/child dynamically in wait-for-tilt script ([7211d06](https://github.com/informatievlaanderen/organisation-registry/commit/7211d0651f980d2b3651847e590c770e53c0e11c))
* global permissions on me endpoint + fix CanManageOrganisationInfo ([05996af](https://github.com/informatievlaanderen/organisation-registry/commit/05996af82ee92a9b41a35fb78c53563bbad72370))
* let ingress-routes wait on namespace ([a460335](https://github.com/informatievlaanderen/organisation-registry/commit/a460335ec3224698e949d43b51bd6115f2c992e8))
* make piavo import idempotent and allow retries ([ba6a287](https://github.com/informatievlaanderen/organisation-registry/commit/ba6a28722bee44e3d62c98629dfc044138a6f64a))
* or-3114 derive editApi client permissions from ScopePermissionMap ([589dff7](https://github.com/informatievlaanderen/organisation-registry/commit/589dff72572d574a55a32cd8a2fd52f48474c255))
* or-3114 remove CanEdit from other list queries and add ResourceEditAndDeletePermissions ([d55204e](https://github.com/informatievlaanderen/organisation-registry/commit/d55204ef6a5a84d5bca288e9c073e35430a3782d))
* or-3114 remove permissions from body list ([312866a](https://github.com/informatievlaanderen/organisation-registry/commit/312866a2df3236a0e78f4b75522f55595c9daf1a))
* or-3114 restore anonymous access with permission check on public search ([b6fbf65](https://github.com/informatievlaanderen/organisation-registry/commit/b6fbf65fadf6790bb7bbb34c3cbbe6f9855528e5))
* or-3114 use policy-based handler for KBO organisation creation ([74a99bf](https://github.com/informatievlaanderen/organisation-registry/commit/74a99bfde4691aa01121e0aafe068c05bfc8b75f))
* select PIAVO pair by deterministic id and discover decentraalbeheerder child in ApiFixture ([9002098](https://github.com/informatievlaanderen/organisation-registry/commit/900209871ff743c4eb17cf7aea67120601602058))
* select PIAVO pair by deterministic id in wait-for-tilt script ([96e9cf5](https://github.com/informatievlaanderen/organisation-registry/commit/96e9cf5e6b9c968a3a4616620585fb1cd57e8ab2))
* set right global permissions ([216724b](https://github.com/informatievlaanderen/organisation-registry/commit/216724b29d8b53d8b60e0a9f56340d14a1e38361))
* use GetUser instead of GetRequiredUser in PersonDetailController ([a6c1d64](https://github.com/informatievlaanderen/organisation-registry/commit/a6c1d648585b6787532e6a6d77d78e2ca80bc1bf))
* use PIAVO-specific OVO for import idempotency check ([285235b](https://github.com/informatievlaanderen/organisation-registry/commit/285235beaf287eac284095ac3598fdab803f19b3))
* wait for Configuration table before seeding api configuration ([dbd7f56](https://github.com/informatievlaanderen/organisation-registry/commit/dbd7f569f01142a1cd4b3eafc0719ed0fd3b1545))


### Features

* add CanSelect to organisation list items and filter by OrganisationIds ([dddb339](https://github.com/informatievlaanderen/organisation-registry/commit/dddb339706c8d5d5e7f8dd15c114d1fd579fb469))
* add permission check to terminate organisation ([33d12f5](https://github.com/informatievlaanderen/organisation-registry/commit/33d12f5666c3c218903566d84330a9d697b6d568))
* align role/scope permissions with rollenmatrix ([3b10b1b](https://github.com/informatievlaanderen/organisation-registry/commit/3b10b1b728b9f9cea1643be9afc48f9c8f2bb010))
* or-3114 add action-level permission checks to OrganisationDetailCommandController ([7b2709c](https://github.com/informatievlaanderen/organisation-registry/commit/7b2709c6426a18291a4673eff64921adfbf03e09))
* or-3114 add CanAssignManualIdentifiers permission ([2f16032](https://github.com/informatievlaanderen/organisation-registry/commit/2f16032ee0afa4ae1819ca557f1641d1d48ead04))
* or-3114 add CanManageBankAccounts and CanManageOpeningHours permissions ([637ec4b](https://github.com/informatievlaanderen/organisation-registry/commit/637ec4b6ccaddc011fb2951296a5713194880261))
* or-3114 add vo medewerker rol ([d9bab59](https://github.com/informatievlaanderen/organisation-registry/commit/d9bab59bc0b49728e3de4ed6380bbfb9da627ba2))
* or-3114 drop role-based body-organisation validator rule ([343cbd9](https://github.com/informatievlaanderen/organisation-registry/commit/343cbd9df17f3ebdd28ab5635c79f73ae908693b))
* or-3114 make user model permission-first ([85ba8cf](https://github.com/informatievlaanderen/organisation-registry/commit/85ba8cf2a85ab7a046b20a620ab209aaaf8fa994))
* or-3114 migrate last role-based controller checks to permissions ([109d844](https://github.com/informatievlaanderen/organisation-registry/commit/109d8446a8df0c46f9c8d96978d65b904ff4f28a))
* or-3114 migrate remaining command handlers to permissions ([402e63a](https://github.com/informatievlaanderen/organisation-registry/commit/402e63a6ac60fe8c3caabc6eb9844e90596ac0b9))
* or-3114 remove role checks from Organisation aggregate and SecurityService.CanUseLabelType ([1765dbb](https://github.com/informatievlaanderen/organisation-registry/commit/1765dbba956427513244a6a582c9c5d53851130f))
* or-3114 remove Role enum usage from hosted services and Magda logging ([143e5e0](https://github.com/informatievlaanderen/organisation-registry/commit/143e5e0952a119119fe06d3d137b571a0b920ae3))
* or-3114 remove role-based handler policy helpers ([b0caa5a](https://github.com/informatievlaanderen/organisation-registry/commit/b0caa5a19ef97b2cdee39ebd750681392f819b3d))
* or-3114 replace role checks in list queries with permissions ([f587372](https://github.com/informatievlaanderen/organisation-registry/commit/f587372c9d295072a9adf0b42d2c04b4a042f2f9))
* or-3114 split CanManageParent from CanManageChildren for reparenting ([e1d51d0](https://github.com/informatievlaanderen/organisation-registry/commit/e1d51d045f39b35f7fe5bc4d837386389e896cbb))
* or-3114 use policy for creating org and remove old handler role check ([766df3c](https://github.com/informatievlaanderen/organisation-registry/commit/766df3c9975ddc0ce95a065e6d4c303adda83115))
* or-3114 wire permission checks on Edit API mutating controllers ([40e4a42](https://github.com/informatievlaanderen/organisation-registry/commit/40e4a42e87ff6b743cd32e1d74079659393a87a2))
* remove CanAssignManualIdentifiers and inline controller checks ([7d5c767](https://github.com/informatievlaanderen/organisation-registry/commit/7d5c76768377a22dc278653421aa2271bbc12293))
* restore CanAssignManualIdentifiers for developer role ([3dfe584](https://github.com/informatievlaanderen/organisation-registry/commit/3dfe58403690c3a0528c39a008b9661f7a6939ee))

## [1.339.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.339.3...v1.339.4) (2026-09-22)


### Bug Fixes

* allow anonymous formal framework reads ([ce913f7](https://github.com/informatievlaanderen/organisation-registry/commit/ce913f7eed6ad14d19edd95a216b062d714be778))

## [1.339.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.339.2...v1.339.3) (2026-09-22)


### Bug Fixes

* allow env_name from env vars in UI ([4dd90d5](https://github.com/informatievlaanderen/organisation-registry/commit/4dd90d5e1cfab855cf837eb50d43611f78d3707f))

## [1.339.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.339.1...v1.339.2) (2026-09-18)


### Bug Fixes

* **deps:** update dependency core-js to v2.6.12 ([7741700](https://github.com/informatievlaanderen/organisation-registry/commit/7741700e95753eed941a3ada0f6fe85f2b295f65))

## [1.339.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.339.0...v1.339.1) (2026-09-16)


### Bug Fixes

* enable TokenExchange in Tilt environment for integration tests ([a89250e](https://github.com/informatievlaanderen/organisation-registry/commit/a89250e9ff10e48a02dc4cf2cb2d13a4b01ecbe2))
* prevent TokenExchange scheme from crashing when not configured ([ba031d5](https://github.com/informatievlaanderen/organisation-registry/commit/ba031d510b369d8c67b5b57d0b48db1f32086326))


### Reverts

* Revert "fix: temp remove me controller" ([bf716f8](https://github.com/informatievlaanderen/organisation-registry/commit/bf716f849021d86dfa7333be2eb02788397b9a6c))

# [1.339.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.338.2...v1.339.0) (2026-09-16)


### Features

* or-3543 check on whitespace for add organistation ([717dc32](https://github.com/informatievlaanderen/organisation-registry/commit/717dc32ee4f316e253c3f9be713bf1af52e2daa5))

## [1.338.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.338.1...v1.338.2) (2026-09-08)


### Bug Fixes

* temp remove me controller ([f72a93e](https://github.com/informatievlaanderen/organisation-registry/commit/f72a93e4989e4d9f0e3a2b4e08f0d9e5a53c728d))

## [1.338.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.338.0...v1.338.1) (2026-09-01)


### Bug Fixes

* or-3293 inject right logger in elastic facade ([e8649be](https://github.com/informatievlaanderen/organisation-registry/commit/e8649be2a97ad77d95df4b5d164343a80131eb25))

# [1.338.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.337.0...v1.338.0) (2026-09-01)


### Bug Fixes

* or-3293 add nullcheck for server error in elastic facade ([a2080b3](https://github.com/informatievlaanderen/organisation-registry/commit/a2080b323e92f27532fe33180ab434a5f388128a))
* or-3293 stop the search tests from mutating JsonConvert.DefaultSettings ([800e3b9](https://github.com/informatievlaanderen/organisation-registry/commit/800e3b92787351b7642b43ec4e325dfcbe9a2d8e))


### Features

* or-3293 dont return bankaccounts when searching ([562485b](https://github.com/informatievlaanderen/organisation-registry/commit/562485bc3a6e288b21656bcb145fa599b5276a90))
* or-3293 register IElasticSearchFacade ([c0b33ed](https://github.com/informatievlaanderen/organisation-registry/commit/c0b33edfbec126b1c5b98d6d24aa6b9b8325cb5b))

# [1.337.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.336.1...v1.337.0) (2026-08-27)


### Bug Fixes

* or-3414 wire up and cover the extra issuers ([7612bf8](https://github.com/informatievlaanderen/organisation-registry/commit/7612bf824b4815ab9fa6407b1097082fa4eae08a))
* or-3513 drop rebuild queue entries that have no envelopes to replay ([12e1052](https://github.com/informatievlaanderen/organisation-registry/commit/12e1052a82a1f104dc9843dd5a67396ab91a6ec7))
* or-3513 queue the rebuild by missing document type ([917d0da](https://github.com/informatievlaanderen/organisation-registry/commit/917d0da8896c3bcb30ac8ccf1b46be0b7c05b803))
* or-3513 update projection state on the last change in a set ([5cd481b](https://github.com/informatievlaanderen/organisation-registry/commit/5cd481b04c2716ad4222292c8da4f6466a96bb07))


### Features

* or-3513 name the offending documents when a flush is refused ([eb0ca98](https://github.com/informatievlaanderen/organisation-registry/commit/eb0ca9817824a7f5781df6400af596562f61c46b))

## [1.336.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.336.0...v1.336.1) (2026-08-26)


### Bug Fixes

* remove unused using ([bb95e6e](https://github.com/informatievlaanderen/organisation-registry/commit/bb95e6eeb60cc778400dc6589509cc6c5b39faa7))

# [1.336.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.335.0...v1.336.0) (2026-08-26)


### Features

* or-3293 disable searching on bankaccounts ([3394ad4](https://github.com/informatievlaanderen/organisation-registry/commit/3394ad4a48023b961bf5dc884633322dfb76ef63))
* or-3414 allow multiple issuers ([0bdfdb9](https://github.com/informatievlaanderen/organisation-registry/commit/0bdfdb90402465cf4e1df7d6ea5f1cb77230a65d))

# [1.335.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.334.0...v1.335.0) (2026-08-19)


### Features

* or-3414 log actual index names for elasticsearch ([7c2d669](https://github.com/informatievlaanderen/organisation-registry/commit/7c2d669962bbd10f78aa3c30731d4ca8a53dff7e))

# [1.334.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.333.0...v1.334.0) (2026-08-18)


### Bug Fixes

* nuxt-bff fix ([408aed7](https://github.com/informatievlaanderen/organisation-registry/commit/408aed750d9a4848e883605efc92155a8b693d46))


### Features

* dispatch aggregate rebuild by document type in BaseRunner ([93248eb](https://github.com/informatievlaanderen/organisation-registry/commit/93248ebd9bdad91fe7ae43db8b81f5b2d4cb1b79))
* or-3414 rebuild people when in queue ([49fb1ab](https://github.com/informatievlaanderen/organisation-registry/commit/49fb1aba379932a1e047e485a0a84020e8a74832))

# [1.333.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.332.0...v1.333.0) (2026-08-13)


### Features

* or-3296 get global permissions based on role ([8781dff](https://github.com/informatievlaanderen/organisation-registry/commit/8781dfffd173b0614de00e4bb33e835b35bef589))

# [1.332.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.331.1...v1.332.0) (2026-08-13)


### Bug Fixes

* add swagger docs ([46ae3d7](https://github.com/informatievlaanderen/organisation-registry/commit/46ae3d7d4cb6f18bf8aecf7d407b3f41ec864640))
* finalize ticket #OR-3297 ([e97edf6](https://github.com/informatievlaanderen/organisation-registry/commit/e97edf69d7de81b4adead196527f1d420691d246)), closes [#OR-3297](https://github.com/informatievlaanderen/organisation-registry/issues/OR-3297)
* missing orafin role mapping ([d5eaa91](https://github.com/informatievlaanderen/organisation-registry/commit/d5eaa91ac958d98cfbd93e9400517ca575bb3bfa))
* swagger ([be1f7b1](https://github.com/informatievlaanderen/organisation-registry/commit/be1f7b1b971132fa9b5cbe77a212007c39bbefb3))


### Features

* add me endpoint (WIP) ([e702bc4](https://github.com/informatievlaanderen/organisation-registry/commit/e702bc47ac0c97536964c452f49cf31e95a81935))

## [1.331.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.331.0...v1.331.1) (2026-08-12)


### Bug Fixes

* remove structurizr from readme ([0ce618e](https://github.com/informatievlaanderen/organisation-registry/commit/0ce618e528bf76059435ff9454f9813cfa1d0bd1))

# [1.331.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.330.0...v1.331.0) (2026-08-11)


### Features

* or-3304 throw KboOrganisationNotFound when organisation not found in magda ([71dc9ab](https://github.com/informatievlaanderen/organisation-registry/commit/71dc9ab94f18caabe5b2b2f231ff4ef2f00a57fe))
* or-3304 Validate KBO number input in backoffice ([e21d59d](https://github.com/informatievlaanderen/organisation-registry/commit/e21d59dd5fc44d31f8fbe8e5b4d928b0a82a569b))

# [1.330.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.329.3...v1.330.0) (2026-07-30)


### Bug Fixes

* dotnet build no longer needs --os ([6cfa2eb](https://github.com/informatievlaanderen/organisation-registry/commit/6cfa2eb2b9adb4937c51453b99f5219657ab265b))
* pass release configuration ([eb3f5b4](https://github.com/informatievlaanderen/organisation-registry/commit/eb3f5b43ca25ec5ece0ff55f749d28cf0ad9a618))


### Features

* update readme with tilt (force build) ([295ed3f](https://github.com/informatievlaanderen/organisation-registry/commit/295ed3f3a23f551e9d6b404aaffe252fc6c0d25e))

## [1.329.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.329.2...v1.329.3) (2026-06-24)


### Bug Fixes

* or-3064 check whether auth info returns success ([1953e14](https://github.com/informatievlaanderen/organisation-registry/commit/1953e142c2bb3e546860cf05cd39647844c9b8c4))

## [1.329.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.329.1...v1.329.2) (2026-06-24)


### Bug Fixes

* or-3064 allow TX scheme for claimsprincipal middleware ([29c8bc8](https://github.com/informatievlaanderen/organisation-registry/commit/29c8bc8fef5b7b8f8b5ca42d9c1f347a1e3826b5))

## [1.329.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.329.0...v1.329.1) (2026-06-24)


### Bug Fixes

* or-3064 add logging for TX ([05d177a](https://github.com/informatievlaanderen/organisation-registry/commit/05d177a139882daeaf366e299a5a73ee1132e108))

# [1.329.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.328.0...v1.329.0) (2026-06-16)


### Features

* log exception info on index creation failure ([2b1c632](https://github.com/informatievlaanderen/organisation-registry/commit/2b1c63218476b87e6e0ff9e38ae70e60fcf0167f))

# [1.328.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.327.0...v1.328.0) (2026-05-07)


### Features

* or-3060 add new tst deployment ([3e25776](https://github.com/informatievlaanderen/organisation-registry/commit/3e2577607810f6ab357718ce057b3994600146a2))

# [1.327.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.326.0...v1.327.0) (2026-05-06)


### Features

* add docs for k3d tilt ([e97e5c5](https://github.com/informatievlaanderen/organisation-registry/commit/e97e5c544af7b28980d98fe6b45053166c5a1e73))

# [1.326.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.325.0...v1.326.0) (2026-05-05)


### Bug Fixes

* align api image startup script paths ([bc45a9d](https://github.com/informatievlaanderen/organisation-registry/commit/bc45a9d2822d27a1a309f22880d90d044ed66401))
* include client_id in OIDC logout request ([ee3d452](https://github.com/informatievlaanderen/organisation-registry/commit/ee3d452c9b046f379bf16e3e10c5610cf332d7ca))
* or-3080 add authentication schemes to backoffice policy ([7cec078](https://github.com/informatievlaanderen/organisation-registry/commit/7cec0784ae16b6266b34255943fe0f19d525a036))
* or-3080 demo app & integration tests updated to prod behaviour ([e25d7ee](https://github.com/informatievlaanderen/organisation-registry/commit/e25d7ee2c23837c02f308a68f88ae6ae3635b769))
* or-3080 exclude Nuxt demo from Angular TypeScript build ([b06278c](https://github.com/informatievlaanderen/organisation-registry/commit/b06278cd1139854f492c732a0c6ab58a1f8c7f8c))
* or-3080 stabilize external token auth demo and API integration tests ([480a25d](https://github.com/informatievlaanderen/organisation-registry/commit/480a25d25f152d6dda3669140b9fa6e2d5486ae3))
* or-3080 update token exchange client secret ([c519a0a](https://github.com/informatievlaanderen/organisation-registry/commit/c519a0a8a74647917c9bf94adb55907d238e8385))
* or-3080 use correct client ids ([9e0fab6](https://github.com/informatievlaanderen/organisation-registry/commit/9e0fab6c6b24fe800045715fb6df44211cae3fdb))
* prevent OAuth2 URL encoding corruption in Angular UI ([8883045](https://github.com/informatievlaanderen/organisation-registry/commit/888304507921dffcdc4f115327603505b5a6487c))
* repair local OIDC login and demo auth flow ([701f332](https://github.com/informatievlaanderen/organisation-registry/commit/701f332fbac7c7ae69cb8e765bf454c0b1216a5f))
* rights in keycloack ([9eb7b70](https://github.com/informatievlaanderen/organisation-registry/commit/9eb7b70f77079d708b668cd2c26f51093879b035))
* stabilize API integration tests for Tilt Keycloak setup ([3cfd6d9](https://github.com/informatievlaanderen/organisation-registry/commit/3cfd6d9493995d87990e2d4e83d7a0f1ef27b617))
* support OAuth2 public clients in API configuration ([8f94884](https://github.com/informatievlaanderen/organisation-registry/commit/8f948847ab52281c4df2fc5723a35e1c85a6482c))
* update OAuth2 client configurations across all environments ([4d70e63](https://github.com/informatievlaanderen/organisation-registry/commit/4d70e6373529c4ad44e6300a17da3276e137ed3c))


### Features

* add external token auth specification and contracts ([a5d2949](https://github.com/informatievlaanderen/organisation-registry/commit/a5d2949be0d65ace74616578f29b7f06cdc8d380))
* implement OAuth2 introspection authentication with complete Tilt infrastructure ([58c4f1b](https://github.com/informatievlaanderen/organisation-registry/commit/58c4f1befd276f78eb5e978bccd8cb19478d23ba))
* or-3080 new git workflow with tilt ([2b7bfab](https://github.com/informatievlaanderen/organisation-registry/commit/2b7bfabbfd6601ceec3baedb9225fbacf758650b))

# [1.325.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.324.2...v1.325.0) (2026-03-19)


### Features

* or-3006 set up speckit framework and frontend-api-docs specification ([2bc4de2](https://github.com/informatievlaanderen/organisation-registry/commit/2bc4de22d432f6dde9119f9012370ce839ecc990))

## [1.324.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.324.1...v1.324.2) (2026-01-06)


### Bug Fixes

* force build ([55cae51](https://github.com/informatievlaanderen/organisation-registry/commit/55cae5157d6b2ab9fb15f2ed2ec7da6ee8b705f4))

## [1.324.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.324.0...v1.324.1) (2025-08-19)


### Bug Fixes

* or-2893 ensure bodies rebuild on failure ([c5df76f](https://github.com/informatievlaanderen/organisation-registry/commit/c5df76f7c46d50d6ba113761e28a260bcbfd0cf7))
* or-2893 use correct rebuild table ([23bfa38](https://github.com/informatievlaanderen/organisation-registry/commit/23bfa38c51ca694324f9f27eac561466c3c76e8d))

# [1.324.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.323.0...v1.324.0) (2025-05-05)


### Bug Fixes

* or-2650 make sure the dutch address is being used ([9643d89](https://github.com/informatievlaanderen/organisation-registry/commit/9643d89a45019405a9b65c2d013275cc364414cd))


### Features

* or-2650 use nl address when syncing kbo ([0ae1345](https://github.com/informatievlaanderen/organisation-registry/commit/0ae1345d8935521e42921e3849f35df6caa91a5e))

# [1.323.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.322.0...v1.323.0) (2025-02-25)


### Features

* autofix elastic search ([edc710e](https://github.com/informatievlaanderen/organisation-registry/commit/edc710e58a5b2476da57b6f4157e2a7095621218))

# [1.322.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.321.1...v1.322.0) (2024-09-25)


### Features

* or-2535 clear legal entity type when clearing kbo state ([0487762](https://github.com/informatievlaanderen/organisation-registry/commit/0487762cf6e55b29aefdb6ef82cdcb7d2629972c))

## [1.321.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.321.0...v1.321.1) (2024-09-25)


### Bug Fixes

* use release version ([901ba25](https://github.com/informatievlaanderen/organisation-registry/commit/901ba25c5fb410890c78c5cf8509b9586b5c104c))

# [1.321.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.320.0...v1.321.0) (2024-09-24)


### Features

* or-2535 remove legal ent type when decoupled ([84efcc0](https://github.com/informatievlaanderen/organisation-registry/commit/84efcc097c6afe9ef0c6d34e7d8641dbb29809f9))

# [1.320.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.319.0...v1.320.0) (2024-09-17)


### Features

* or-2353 also add kbo legal entity when syncing ([dd0f15c](https://github.com/informatievlaanderen/organisation-registry/commit/dd0f15c1e6881e3e8c6da6a014780398c7ce0f02))

# [1.319.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.318.4...v1.319.0) (2024-09-16)


### Features

* or-2353 also add kbo legal entity when coupling ([71bdc00](https://github.com/informatievlaanderen/organisation-registry/commit/71bdc0045b9937bdc7622a0c0832a11dc34dc98f))

## [1.318.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.318.3...v1.318.4) (2024-08-19)


### Bug Fixes

* or-1894 return bad request instead of server error when scroll timed out ([c2c8955](https://github.com/informatievlaanderen/organisation-registry/commit/c2c895558b532b4c588863194c3cb1be65314f03))

## [1.318.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.318.2...v1.318.3) (2024-08-14)


### Bug Fixes

* or-1394 place property as last in doc ([4cefd20](https://github.com/informatievlaanderen/organisation-registry/commit/4cefd20cbe4e370d37f3c85b060c0dc17b2f77a8))

## [1.318.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.318.1...v1.318.2) (2024-08-14)


### Bug Fixes

* or-1394 use beschrijving field instead of code ([31f1b62](https://github.com/informatievlaanderen/organisation-registry/commit/31f1b62d035fffe9bcd48880928c310a575a1ad0))
* or-1394 use omschrijving field instead of code ([5c19283](https://github.com/informatievlaanderen/organisation-registry/commit/5c192838ae47a1a48f7e76d4efa9bd1c96a35153))

## [1.318.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.318.0...v1.318.1) (2024-08-14)


### Bug Fixes

* or-2282 include deployment to old staging environment ([deeca48](https://github.com/informatievlaanderen/organisation-registry/commit/deeca48e889dfed2ec7b7bfd560fc9cc17cd2dfe))

# [1.318.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.11...v1.318.0) (2024-08-13)


### Features

* or-1394 add legal entity type field ([8ff7188](https://github.com/informatievlaanderen/organisation-registry/commit/8ff71889700733c59d3e27c22ed875bcbad4800f))

## [1.317.11](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.10...v1.317.11) (2024-08-07)


### Bug Fixes

* or-2282 incorrect build docker registry ([1aa9c8f](https://github.com/informatievlaanderen/organisation-registry/commit/1aa9c8f0edbf2e1d1b636b800f2ae457e3099115))
* or-2282 update flow to build and deploy from devops account ([12adb20](https://github.com/informatievlaanderen/organisation-registry/commit/12adb20bd5b178e263a86f60a93d9073b0c4da52))

## [1.317.10](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.9...v1.317.10) (2024-08-07)


### Bug Fixes

* or-2282 add source and destination docker registry to main workflow ([0862167](https://github.com/informatievlaanderen/organisation-registry/commit/08621677cb4c5238eb42319b793f2afe9658935b))

## [1.317.9](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.8...v1.317.9) (2024-08-07)


### Bug Fixes

* or-2282 add output to main workflow ([2d17ed2](https://github.com/informatievlaanderen/organisation-registry/commit/2d17ed2f2d8786af9d490b638574be42a57323cc))

## [1.317.8](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.7...v1.317.8) (2024-08-07)


### Bug Fixes

* or-2282 add output to main workflow ([2c66e08](https://github.com/informatievlaanderen/organisation-registry/commit/2c66e081ad99203a615a4979e87bacf9ed5ee4c8))

## [1.317.7](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.6...v1.317.7) (2024-08-05)


### Bug Fixes

* or-2282 revert commented workflow steps ([d762356](https://github.com/informatievlaanderen/organisation-registry/commit/d7623566571b5ba30448fb733a698f5fe13871a4))

## [1.317.6](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.5...v1.317.6) (2024-08-05)


### Bug Fixes

* or-2282 comment old staging environment ([109819b](https://github.com/informatievlaanderen/organisation-registry/commit/109819b20f658472ae22e331a4e4ccb1d52e67c3))
* or-2282 only keep push to devops instead of different environments ([0526baf](https://github.com/informatievlaanderen/organisation-registry/commit/0526baf369f0538412835c2a3d10669fd612bf04))

## [1.317.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.4...v1.317.5) (2024-08-05)


### Bug Fixes

* or-2282 bugfixes for upload and download artifacts v4 ([43c3121](https://github.com/informatievlaanderen/organisation-registry/commit/43c3121ace4a9458cee31a37e537ed50bfa9deee))
* use v3 for artifacts upload and download ([1c6589e](https://github.com/informatievlaanderen/organisation-registry/commit/1c6589e1396b513883841c1209f82bb1eab2494a))

## [1.317.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.3...v1.317.4) (2024-07-31)


### Bug Fixes

* or-2282 incorrect path for artifacts download ([65996f3](https://github.com/informatievlaanderen/organisation-registry/commit/65996f370be6a9314a01338e9adf1cfcce70e252))

## [1.317.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.2...v1.317.3) (2024-07-30)


### Bug Fixes

* or-2282 artifacts into folder download ([bdb4d12](https://github.com/informatievlaanderen/organisation-registry/commit/bdb4d128dc5773b73c6bdc3ccb4f6df53eee1a57))

## [1.317.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.1...v1.317.2) (2024-07-30)


### Bug Fixes

* or-2282 artifacts files return incorrect ([1a7f9ee](https://github.com/informatievlaanderen/organisation-registry/commit/1a7f9ee856a414f9fbf9d0fc49f119aab66fd0fd))
* or-2282 artifacts uploaded as folder ([70c051e](https://github.com/informatievlaanderen/organisation-registry/commit/70c051e8b517d4e5f12f9c6b00c80c9384794131))
* or2282 add some output so we know what is happening ([cdb8310](https://github.com/informatievlaanderen/organisation-registry/commit/cdb83102dfff83ff4d90c718270fb48babfe2ea8))

## [1.317.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.317.0...v1.317.1) (2024-07-26)


### Bug Fixes

* or-2282 artifact could not be found ([11c08be](https://github.com/informatievlaanderen/organisation-registry/commit/11c08be713f0d190394a227523327def4d3c2383))
* or-2282 incorrect artifact upload download ([c8f3373](https://github.com/informatievlaanderen/organisation-registry/commit/c8f3373b72e33c46bce6d083df443a027a6c5c68))
* or-2282 upload artifact did not upload as archive ([5cf6009](https://github.com/informatievlaanderen/organisation-registry/commit/5cf60099335787a9dd07d2eedec2e9368630b899))

# [1.317.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.316.2...v1.317.0) (2024-07-25)


### Bug Fixes

* or-2282 main workflow syntax error ([4c3b3b3](https://github.com/informatievlaanderen/organisation-registry/commit/4c3b3b39f69f40a375332fa8cc378b8d2f027cf6))
* or-2282 optimized github workflow ([332d43d](https://github.com/informatievlaanderen/organisation-registry/commit/332d43d706d3ebb1aa4bd0602f55bbf37c20c83e))


### Features

* or-2282 migrate staging environment to new AWS setup ([e00d4f9](https://github.com/informatievlaanderen/organisation-registry/commit/e00d4f9eecc622634956703be26b72a3adc37cd6))

## [1.316.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.316.1...v1.316.2) (2024-07-25)


### Bug Fixes

* rename incorrect workflow and provide prefix for services ([af8398f](https://github.com/informatievlaanderen/organisation-registry/commit/af8398fae41cc654c990ab8d1649121cb8332311))

## [1.316.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.316.0...v1.316.1) (2024-07-25)


### Bug Fixes

* incorrect service names ([f26fe8a](https://github.com/informatievlaanderen/organisation-registry/commit/f26fe8a6fc80f3d950e830265036e2de867f91cd))

# [1.316.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.315.1...v1.316.0) (2024-07-25)


### Bug Fixes

* incorrect workflow for new staging environment ([c35828c](https://github.com/informatievlaanderen/organisation-registry/commit/c35828cb6a758313cd3357c2178c6a5b00e8ecab))


### Features

* add worklow for the new staging environment ([c2dfd53](https://github.com/informatievlaanderen/organisation-registry/commit/c2dfd53c87663fff5e3aa317ac973f05c28eaef5))

## [1.315.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.315.0...v1.315.1) (2024-04-03)


### Bug Fixes

* split deployment to production and devops ([68d6c32](https://github.com/informatievlaanderen/organisation-registry/commit/68d6c32fac6b05478aa99629f8485090e7b6723c))

# [1.315.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.314.0...v1.315.0) (2024-04-03)


### Bug Fixes

* push ecr devops images ([a9735bf](https://github.com/informatievlaanderen/organisation-registry/commit/a9735bfe4f340ad9b3f5ce05d820a5d967fbf9bf))
* update access key and secret key ([55aeb2d](https://github.com/informatievlaanderen/organisation-registry/commit/55aeb2dce10822fa2512900cb7183e99ab862a0c))
* use correct environment parameter inside workflow ([fa388f2](https://github.com/informatievlaanderen/organisation-registry/commit/fa388f209130afc47cd53ad0ce5849c80f165158))


### Features

* add workflow with prd-new target ([61cc893](https://github.com/informatievlaanderen/organisation-registry/commit/61cc89370f9d6c76d2f531e1527500071f645a42))
* support scheduled tasks from workflow ([89a5f2c](https://github.com/informatievlaanderen/organisation-registry/commit/89a5f2cf36d978a225fd16b3708e78ec8d9106e4))
* support scheduled tasks from workflow ([7b1cc1c](https://github.com/informatievlaanderen/organisation-registry/commit/7b1cc1c469fb5f5462cb1b5024aa8dab3abe92d1))

# [1.314.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.313.1...v1.314.0) (2024-04-02)


### Features

* try to improve first org creation perf ([1f3367b](https://github.com/informatievlaanderen/organisation-registry/commit/1f3367b7ccbf443f96f871fd5fd1824014451df9))

## [1.313.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.313.0...v1.313.1) (2024-04-02)


### Reverts

* Revert "feat: or-2146 move osc to nuget lib" ([86a95ed](https://github.com/informatievlaanderen/organisation-registry/commit/86a95ed66276cf033c59f362a7c5f487e7eb1d33))
* Revert "feat: or-2146 use paket and rm original sources" ([4e80306](https://github.com/informatievlaanderen/organisation-registry/commit/4e80306162cedbabba08dd58080a5419b6f1a1fd))
* Revert "feat: or-2146 upgrade opensearch server in compose file" ([84f1070](https://github.com/informatievlaanderen/organisation-registry/commit/84f1070aaef84d74cb975bdf735cdc99559aea9e))

# [1.313.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.25...v1.313.0) (2024-03-26)


### Features

* or-2146 move osc to nuget lib ([59e8f2b](https://github.com/informatievlaanderen/organisation-registry/commit/59e8f2b5a937f1b9db869919d15b22726031dfae))
* or-2146 upgrade opensearch server in compose file ([1584cb6](https://github.com/informatievlaanderen/organisation-registry/commit/1584cb638837eb2fefbf1e320490d0089f32304e))
* or-2146 use paket and rm original sources ([676be36](https://github.com/informatievlaanderen/organisation-registry/commit/676be360241d6f8fa56c3e4aff38bbc209fb48de))

## [1.312.25](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.24...v1.312.25) (2024-01-05)


### Bug Fixes

* or-2025 allow kbo nr to start with 1 ([d642391](https://github.com/informatievlaanderen/organisation-registry/commit/d6423910a28f9d2b5d7ffb18396ab9589b232d7d))

## [1.312.24](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.23...v1.312.24) (2023-10-25)


### Bug Fixes

* OR-1956 add nightly build ([ac01a0f](https://github.com/informatievlaanderen/organisation-registry/commit/ac01a0fdc5d88b1b4a4bc3c7f56099af7eff7fa8))

## [1.312.23](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.22...v1.312.23) (2023-10-25)


### Bug Fixes

* OR-1958 add manual trigger on the nightly ([#1219](https://github.com/informatievlaanderen/organisation-registry/issues/1219)) ([c7f9451](https://github.com/informatievlaanderen/organisation-registry/commit/c7f9451a3aa903eaff3880ccbe712b6fb4338ed2))
* OR-1958 set nightly build version to match semver ([#1218](https://github.com/informatievlaanderen/organisation-registry/issues/1218)) ([124278d](https://github.com/informatievlaanderen/organisation-registry/commit/124278dde29b31e6e9b07a5dc4f7ddb42bf66be9))

## [1.312.22](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.21...v1.312.22) (2023-10-19)


### Bug Fixes

* OR-1955 changed cron expression ([8fde165](https://github.com/informatievlaanderen/organisation-registry/commit/8fde165e6663155bacac12836533847c43db0752))
* OR-1955 nightly build and dropped NuGet publish ([7b1b1db](https://github.com/informatievlaanderen/organisation-registry/commit/7b1b1db12060fb8ae891fa7f02069b291377533e))

## [1.312.21](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.20...v1.312.21) (2023-10-19)


### Bug Fixes

* OR-1955 add cache paket for NuGet publish ([40a77e3](https://github.com/informatievlaanderen/organisation-registry/commit/40a77e3f1ad08fbe57b56b8454ff9812fe8ad514))

## [1.312.20](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.19...v1.312.20) (2023-10-19)


### Bug Fixes

* OR-1955 add publish to nuget ([d7379c6](https://github.com/informatievlaanderen/organisation-registry/commit/d7379c66f8726a83c9264c6237f8ada863817bf5))

## [1.312.19](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.18...v1.312.19) (2023-10-19)


### Bug Fixes

* OR-1955 run nightly build ([127cd95](https://github.com/informatievlaanderen/organisation-registry/commit/127cd95cdcb5cc863e4f703bd92e5778a15d30a6))

## [1.312.18](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.17...v1.312.18) (2023-10-19)


### Bug Fixes

* OR-1955 added correction for deploy and added nightly build workflow ([31e1a47](https://github.com/informatievlaanderen/organisation-registry/commit/31e1a47106d07e0c21db949b53d8159513650706))
* OR-1955 added status badge for nightly build in README.md ([fc2b2f6](https://github.com/informatievlaanderen/organisation-registry/commit/fc2b2f6444676f5e543996700be0aa46f520ed96))

## [1.312.17](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.16...v1.312.17) (2023-10-19)


### Bug Fixes

* OR-1955 incorrect output source for deployment ([f32d43f](https://github.com/informatievlaanderen/organisation-registry/commit/f32d43f45af2b7c8545a5a350c1d90564f329bd5))

## [1.312.16](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.15...v1.312.16) (2023-10-19)


### Bug Fixes

* or-1941 don't clean before every script ([f1c94e6](https://github.com/informatievlaanderen/organisation-registry/commit/f1c94e6a235f30944a79cca744dddf8ef4a2b6f8))
* OR-1955 added folder for actions and action.yml for setup-dotnet ([6fd3c37](https://github.com/informatievlaanderen/organisation-registry/commit/6fd3c372d3c3c9c66b392b0936aafee8a1bda7f3))
* OR-1955 cleanup in several jobs and steps ([e199e67](https://github.com/informatievlaanderen/organisation-registry/commit/e199e67b7d9c6d72713327b065c13a6acaf622ca))
* or-1955 correct path to identityserver ([6849f1e](https://github.com/informatievlaanderen/organisation-registry/commit/6849f1ee3aff9dbcace756c43a721a08c4eb54f9))
* OR-1955 deduplicated push to staging and production ([08013dd](https://github.com/informatievlaanderen/organisation-registry/commit/08013dd36bd5885e6a227990220ae48f3d857bac))
* OR-1955 install npm dependencies before semantic release ([c49ef19](https://github.com/informatievlaanderen/organisation-registry/commit/c49ef199323b8eeaab7ee8807e3e47292087024c))
* OR-1955 move token generator into higher level and reuse token ([01ceb3a](https://github.com/informatievlaanderen/organisation-registry/commit/01ceb3a5a49f118047565be17016f1ef86c9a5b5))
* OR-1955 removed trailing slashes in project names ([0ef64f2](https://github.com/informatievlaanderen/organisation-registry/commit/0ef64f273903ccbaa9da4c61ad36d6198308cab6))
* or-1955 setup node before generating token ([60d45d8](https://github.com/informatievlaanderen/organisation-registry/commit/60d45d8b1e15f6ea140d7ebbfc9f7a3899f90bb6))
* OR-1955 updated build statement to allow self-contained ([c5efc08](https://github.com/informatievlaanderen/organisation-registry/commit/c5efc081be4516771a9908807312a893f5470cbb))

## [1.312.15](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.14...v1.312.15) (2023-10-17)


### Bug Fixes

* or-1955 restore dotnet tools ([42e7ef4](https://github.com/informatievlaanderen/organisation-registry/commit/42e7ef4d79866f8aa6c424758b36e9a861c44686))

## [1.312.14](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.13...v1.312.14) (2023-10-17)


### Bug Fixes

* or-1955 check if version is != none ([02bffa6](https://github.com/informatievlaanderen/organisation-registry/commit/02bffa62beb20980de31efa1fdb1a66e2fc1c6ad))

## [1.312.13](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.12...v1.312.13) (2023-10-17)


### Bug Fixes

* OR-1955 add paket commands to push to staging ([bc8e8a0](https://github.com/informatievlaanderen/organisation-registry/commit/bc8e8a003d24d6a55c9253553dffbae827ebbe59))

## [1.312.12](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.11...v1.312.12) (2023-10-13)


### Bug Fixes

* install dependencies ([0e390b8](https://github.com/informatievlaanderen/organisation-registry/commit/0e390b8be62d2a033e92d1b598562ce3fe935f77))

## [1.312.11](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.10...v1.312.11) (2023-10-13)


### Bug Fixes

* don't publish to nuget for now ([b43ecbd](https://github.com/informatievlaanderen/organisation-registry/commit/b43ecbdbe9c715b7e3eb675cfa09c8660464e36a))

## [1.312.10](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.9...v1.312.10) (2023-10-13)


### Bug Fixes

* re-enable rebuilder ([79da0ab](https://github.com/informatievlaanderen/organisation-registry/commit/79da0ab11e1f357247c4c5618e48b692c1e7dc9e))
* temp disable pushing rebuilder ([e4329c6](https://github.com/informatievlaanderen/organisation-registry/commit/e4329c61648c54af0d3c1215605f86d9152e4180))

## [1.312.9](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.8...v1.312.9) (2023-10-12)


### Bug Fixes

* don't use test registry ([f33cd8a](https://github.com/informatievlaanderen/organisation-registry/commit/f33cd8abe89498766a5c79704929390d33aeed5d))
* don't use test registry ([d5000a6](https://github.com/informatievlaanderen/organisation-registry/commit/d5000a68dcb852d3a66138cd5c1f6172584d7d14))

## [1.312.8](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.7...v1.312.8) (2023-10-12)


### Bug Fixes

* debug needs ([c9dd856](https://github.com/informatievlaanderen/organisation-registry/commit/c9dd856de396afe955ce953b9f33c0bedfd8f5ed))

## [1.312.7](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.6...v1.312.7) (2023-10-12)


### Bug Fixes

* debug output ([a5f763c](https://github.com/informatievlaanderen/organisation-registry/commit/a5f763c09fa598ed5a05989115fd6bba110f5d36))

## [1.312.6](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.5...v1.312.6) (2023-10-12)


### Bug Fixes

* use needs.release.outputs.version ([4cd2f01](https://github.com/informatievlaanderen/organisation-registry/commit/4cd2f019ee5dcd99686f35b9dd9cf31b4a977f01))

## [1.312.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.4...v1.312.5) (2023-10-12)


### Bug Fixes

* remove adm idm push for now ([7097c6b](https://github.com/informatievlaanderen/organisation-registry/commit/7097c6ba4c77a4ae7a0c9731349fd47bc2258ba0))

## [1.312.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.3...v1.312.4) (2023-10-12)


### Bug Fixes

* add .tar ([78e3322](https://github.com/informatievlaanderen/organisation-registry/commit/78e332284ec99fe9a79575f2aaa9bb9cc7ee3df6))

## [1.312.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.2...v1.312.3) (2023-10-12)


### Bug Fixes

* correct tar names ([30861d8](https://github.com/informatievlaanderen/organisation-registry/commit/30861d88969c537479c6046bd951dde22dd7b342))

## [1.312.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.1...v1.312.2) (2023-10-12)


### Bug Fixes

* use correct version ([27da56b](https://github.com/informatievlaanderen/organisation-registry/commit/27da56bb59c6a1de32298352efe400895f5d17dc))

## [1.312.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.312.0...v1.312.1) (2023-10-11)


### Bug Fixes

* only build images if needed ([037a67c](https://github.com/informatievlaanderen/organisation-registry/commit/037a67c283e1efa9ab41c997cf0fe0af4e9edb32))

# [1.312.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.311.2...v1.312.0) (2023-10-11)


### Bug Fixes

* wait for tests ([a4c8a03](https://github.com/informatievlaanderen/organisation-registry/commit/a4c8a03d87d955484440a7a1f59790a69bf31f48))
* wrong needs ([43176ed](https://github.com/informatievlaanderen/organisation-registry/commit/43176ed85625eca6e39f2363e9dea1eca61434da))


### Features

* build before semantic release ([d277abe](https://github.com/informatievlaanderen/organisation-registry/commit/d277abed42144f4813ca769ab1387123e2ba50da))
* or-1951 allow individual rebuild of bodies ([88ca574](https://github.com/informatievlaanderen/organisation-registry/commit/88ca57448e49c83d1d3a8742aa62a7a20a7bb1f9))
* split up test & release ([6a89d96](https://github.com/informatievlaanderen/organisation-registry/commit/6a89d966f0118f0177c22ddf5b6573b5df4db06a))

## [1.311.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.311.1...v1.311.2) (2023-08-21)


### Bug Fixes

* or-1876 use key pollicy i.o. securityservice to verify if a user can create or edit a key ([032afe8](https://github.com/informatievlaanderen/organisation-registry/commit/032afe88e3f16be087cf0140ce7c314fda6dbc51))

## [1.311.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.311.0...v1.311.1) (2023-07-12)


### Bug Fixes

* or-1805 terminate people function when organisation is terminated ([5809d9e](https://github.com/informatievlaanderen/organisation-registry/commit/5809d9ec9466be4f03dac5b635157176f9c6060c))

# [1.311.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.310.0...v1.311.0) (2023-07-12)


### Features

* or-1312 show adres components in search API ([840087e](https://github.com/informatievlaanderen/organisation-registry/commit/840087e6b7e241f76f01154187bb8f7df3fd5c4c))

# [1.310.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.309.0...v1.310.0) (2023-07-10)


### Features

* or-1595 allow orgaanbeheerder to change MEP ([0e2eabb](https://github.com/informatievlaanderen/organisation-registry/commit/0e2eabb0893b209c97387d1c6708ace6c9c6232c))

# [1.309.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.308.0...v1.309.0) (2023-05-31)


### Features

* or-1651 change geo url ([05b773c](https://github.com/informatievlaanderen/organisation-registry/commit/05b773c84f03f1311058f54ff7a1c9a5fc4d55c8))

# [1.308.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.307.0...v1.308.0) (2023-03-20)


### Features

* or-1617 record handled when any envelopes ([3b01a7f](https://github.com/informatievlaanderen/organisation-registry/commit/3b01a7fd47f9113093f7cb6989b68f9cb688eced))
* or-1642 remove metrics from individualrebuild runner for now ([3e95b68](https://github.com/informatievlaanderen/organisation-registry/commit/3e95b68ca9ba8c9148a420050e30b0c59aaad23e))

# [1.307.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.306.1...v1.307.0) (2023-03-20)


### Features

* or-1642 use histogram for envelopes behind ([9041173](https://github.com/informatievlaanderen/organisation-registry/commit/904117352a359b24a4b066f90625e8e8d8dd44eb))

## [1.306.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.306.0...v1.306.1) (2023-03-19)


### Bug Fixes

* or-1642 don't update projection state if not last change in set ([951e991](https://github.com/informatievlaanderen/organisation-registry/commit/951e991052ade57cfa0e189c2c76537604c56deb))

# [1.306.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.305.0...v1.306.0) (2023-03-19)


### Features

* or-1642 return when no envelopes ([ee3471a](https://github.com/informatievlaanderen/organisation-registry/commit/ee3471a7ee3df9548399aad0aa7314e8a730ace1))

# [1.305.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.304.0...v1.305.0) (2023-03-19)


### Features

* or-1642 use counter ([dc81d0a](https://github.com/informatievlaanderen/organisation-registry/commit/dc81d0a4a2e1fed4210a14e6ef721f65cd6c7c3f))

# [1.304.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.303.0...v1.304.0) (2023-03-19)


### Features

* or-1642 Add console exporter; fix meter name ([c05804e](https://github.com/informatievlaanderen/organisation-registry/commit/c05804e31e422cdd83380f2b1f31a549e3413aef))

# [1.303.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.302.0...v1.303.0) (2023-03-19)


### Features

* or-1642 add counter for envelopes handled ([a7cf6c0](https://github.com/informatievlaanderen/organisation-registry/commit/a7cf6c067b3466bdeb58e2ac3dc53ca75ff2b151))

# [1.302.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.301.1...v1.302.0) (2023-03-19)


### Features

* or-1636 try all sorts of metrics ([87eae15](https://github.com/informatievlaanderen/organisation-registry/commit/87eae152d37317de8af6577497b81af6d288ef9a))

## [1.301.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.301.0...v1.301.1) (2023-03-18)


### Bug Fixes

* or-1636 reduce logging; make meter non-static ([3c06263](https://github.com/informatievlaanderen/organisation-registry/commit/3c06263b80f9740cf6dd4c718ba2cf22fb558756))

# [1.301.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.300.0...v1.301.0) (2023-03-18)


### Features

* or-1642 add number of envelopes behind ([3947757](https://github.com/informatievlaanderen/organisation-registry/commit/3947757a445957d53a04dde114acb068c3c3a8d9))

# [1.300.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.299.0...v1.300.0) (2023-03-17)


### Features

* or-1642 use histogram again; remove unused fields ([b666369](https://github.com/informatievlaanderen/organisation-registry/commit/b666369c74971220d2848b0185980f99c14e6214))

# [1.299.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.298.2...v1.299.0) (2023-03-17)


### Bug Fixes

* or-1642 fix if ([52e3c31](https://github.com/informatievlaanderen/organisation-registry/commit/52e3c31d5b85105d8c9d1f322f1efae5f389d537))


### Features

* or-1642 add elasticsearch projections  metrics ([bef507d](https://github.com/informatievlaanderen/organisation-registry/commit/bef507dc5c77e1743d6a58e6d2f24e0b94801eaf))
* or-1642 use gauge io histogram ([e3b28b4](https://github.com/informatievlaanderen/organisation-registry/commit/e3b28b41d7e3f986919d6e7610d35dfa8a6198ae))

## [1.298.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.298.1...v1.298.2) (2023-03-16)


### Bug Fixes

* remove unnecessary using ([b32b271](https://github.com/informatievlaanderen/organisation-registry/commit/b32b271a664e74de66600b43f73d44064173463c))

## [1.298.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.298.0...v1.298.1) (2023-03-14)


### Bug Fixes

* or-1637 don't try to end span when there is none ([bc87041](https://github.com/informatievlaanderen/organisation-registry/commit/bc8704120e3896e5691532fb1935b47465b286c3))
* or-1637 fix cookie error in chrome ([426dcb4](https://github.com/informatievlaanderen/organisation-registry/commit/426dcb485d71f9d7d5fdccff6e5d1f189f2f36fd))

# [1.298.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.297.0...v1.298.0) (2023-03-13)


### Features

* or-1634 add aws-cli image workflow ([ce75d81](https://github.com/informatievlaanderen/organisation-registry/commit/ce75d81f6aeccc39e355b5b6d95c1f0b79c573b3))

# [1.297.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.296.0...v1.297.0) (2023-03-09)


### Features

* or-1618 add OTLP to all projects ([#1057](https://github.com/informatievlaanderen/organisation-registry/issues/1057)) ([35f851f](https://github.com/informatievlaanderen/organisation-registry/commit/35f851f4ad9abd26d89cf2bb7ceb35b93454115b))

# [1.296.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.295.0...v1.296.0) (2023-03-06)


### Bug Fixes

* or-1613 fix npmrc ([047ee98](https://github.com/informatievlaanderen/organisation-registry/commit/047ee98558d06da49b1d80f7c58d2f9937dedf5e))


### Features

* or-1613 clean up appmetrics ([214da55](https://github.com/informatievlaanderen/organisation-registry/commit/214da55e2ef6cb7e1631ca11504ebde674da469d))
* or-1613 clean up some more appmetrics ([cc06eb5](https://github.com/informatievlaanderen/organisation-registry/commit/cc06eb5f1ec9c9445dc0ef25be9330c8644cbe88))
* or-1613 throw and add to individual rebuild when 404; remove appmetrics ([b8241c5](https://github.com/informatievlaanderen/organisation-registry/commit/b8241c5e8432764e5fae840d0569a140c1f125a9))

# [1.295.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.294.2...v1.295.0) (2023-02-13)


### Features

* or-1593 add otel ([f34d215](https://github.com/informatievlaanderen/organisation-registry/commit/f34d2156cd327874222fa19d34eb32374261af5f))

## [1.294.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.294.1...v1.294.2) (2023-02-08)


### Bug Fixes

* or-1568 fix create flow ([34ddc51](https://github.com/informatievlaanderen/organisation-registry/commit/34ddc518f43fa62141b6175d9eb34a1607eeb32f))
* or-1568 unsub after first result ([c3aced4](https://github.com/informatievlaanderen/organisation-registry/commit/c3aced41e199cfb4272541c08a53300e291c817e))

## [1.294.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.294.0...v1.294.1) (2023-02-07)


### Bug Fixes

* or-1568 pass error message if duplicate ([5299197](https://github.com/informatievlaanderen/organisation-registry/commit/52991973fecfebada8dc89dc2e585c698efc3f12))
* or-1578 send relatedOrganisationId to update ([acd156b](https://github.com/informatievlaanderen/organisation-registry/commit/acd156b1b8a4ed0df8463b81b2ee18f9c7763a67))

# [1.294.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.293.5...v1.294.0) (2023-02-07)


### Bug Fixes

* or-1573 make oidc client on request ([b570dcb](https://github.com/informatievlaanderen/organisation-registry/commit/b570dcbf97fd7457cf08aa9aa180f5a3c6cda373))
* or-1573 replace get by update ([55cf077](https://github.com/informatievlaanderen/organisation-registry/commit/55cf0779eec091a057c14608e75937847e20fc49))


### Features

* or-1573 update login info ([249b7af](https://github.com/informatievlaanderen/organisation-registry/commit/249b7af939d865dec9cf273d5525c73e11bd0c41))

## [1.293.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.293.4...v1.293.5) (2023-01-03)


### Bug Fixes

* or-1411 possible fix for 33 organen ([7003cff](https://github.com/informatievlaanderen/organisation-registry/commit/7003cff7885a99dc2ae0faab3677352870685ab8))

## [1.293.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.293.3...v1.293.4) (2022-12-15)


### Bug Fixes

* or-1384 add id to logging MEP ([0fa0eae](https://github.com/informatievlaanderen/organisation-registry/commit/0fa0eae9b69d563901979f2851b0487eac1d03d2))

## [1.293.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.293.2...v1.293.3) (2022-12-13)


### Bug Fixes

* or-1381 retry if ProcessImportedFilesService crashes ([92adbbb](https://github.com/informatievlaanderen/organisation-registry/commit/92adbbb2b8773ffd2abf9568851ff9db8633ff01))

## [1.293.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.293.1...v1.293.2) (2022-12-05)


### Bug Fixes

* or-1366 allow automatedTask to sync organisation with kbo ([7889853](https://github.com/informatievlaanderen/organisation-registry/commit/7889853af02b42bdabfe82e245a1dd69821e310e))

## [1.293.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.293.0...v1.293.1) (2022-12-05)


### Bug Fixes

* or-1375 resume after event processor crash ([#980](https://github.com/informatievlaanderen/organisation-registry/issues/980)) ([df7b93d](https://github.com/informatievlaanderen/organisation-registry/commit/df7b93d5e3dee0c8af0cf04a28857e207d7033cd))

# [1.293.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.292.0...v1.293.0) (2022-12-02)


### Features

* or-1368 add version usage ([a45e3a1](https://github.com/informatievlaanderen/organisation-registry/commit/a45e3a128b701c3827251416180c04cc77f7f45d))

# [1.292.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.291.0...v1.292.0) (2022-12-02)


### Features

* or-1143 correct MEP logic to match logic used in FE ([a0e1d69](https://github.com/informatievlaanderen/organisation-registry/commit/a0e1d69bdab88070ea30366c7f2369223be39906))
* or-1143 use NoSeats as default ([fd35784](https://github.com/informatievlaanderen/organisation-registry/commit/fd357848b257cca44437b116062fda3d16af1f3a))
* or-1143 use NoSeats as default with correct numeric values ([405b1b6](https://github.com/informatievlaanderen/organisation-registry/commit/405b1b66f141e82f9a517a5472e52c04e1e01a77))

# [1.291.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.290.1...v1.291.0) (2022-12-01)


### Bug Fixes

* or-1143 fix mep calculation test setup ([a785c1e](https://github.com/informatievlaanderen/organisation-registry/commit/a785c1e70277021bb0dd121f00c05744ccf418ce))
* or-1143 fix mep calculation total ([3831f7e](https://github.com/informatievlaanderen/organisation-registry/commit/3831f7efa14e99ad5af86c32acfb9b88bced4669))


### Features

* or-1134 add extra test case ([f703a3d](https://github.com/informatievlaanderen/organisation-registry/commit/f703a3dbf1eaaed060ee303cfe6a35f2119cf838))
* or-1143 add unittests ([48a58d6](https://github.com/informatievlaanderen/organisation-registry/commit/48a58d636afe9889dea9344b4239c7c7baaf7e7a))

## [1.290.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.290.0...v1.290.1) (2022-11-30)


### Bug Fixes

* or-1356 add eventhandler for BodyFormalValidityChanged ([579726a](https://github.com/informatievlaanderen/organisation-registry/commit/579726a412852f9e64ab6295cf941bd7023eff78))

# [1.290.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.289.0...v1.290.0) (2022-11-28)


### Features

* or-1195 add remove for organisation locations ([65e0890](https://github.com/informatievlaanderen/organisation-registry/commit/65e0890544a12f4cd0c813bc141562dc438f4524))
* or-1195 add roles permition to command handler ([1771b74](https://github.com/informatievlaanderen/organisation-registry/commit/1771b741ad31af10ae35f1b4814735ec2357f0e4))

# [1.289.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.288.0...v1.289.0) (2022-11-28)


### Bug Fixes

* or-1143 fix name in logging ([2b8f5ca](https://github.com/informatievlaanderen/organisation-registry/commit/2b8f5ca33f512860faa203f260855df8dc3a6bab))


### Features

* or-1143 disable service in dev ([9aea983](https://github.com/informatievlaanderen/organisation-registry/commit/9aea98392a2a0400249363adcea70e88447c542f))
* or-1143 don't run service when not enabled ([7599497](https://github.com/informatievlaanderen/organisation-registry/commit/75994979cab3a8f1355524b806e1f60e56781152))
* or-1143 use Dutch docs ([310de7c](https://github.com/informatievlaanderen/organisation-registry/commit/310de7c2ddb85d5e00c5940f9c668d8c60f68047))

# [1.288.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.287.0...v1.288.0) (2022-11-28)


### Features

* or-1143 use english names ([689666c](https://github.com/informatievlaanderen/organisation-registry/commit/689666c02ffe36c9ae7bffbe9cda34636b9245e7))

# [1.287.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.286.0...v1.287.0) (2022-11-25)


### Features

* or-1143 include default values ([31e2bb8](https://github.com/informatievlaanderen/organisation-registry/commit/31e2bb83de733ce0ff54bc0eb34ac0f4adf30e82))

# [1.286.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.285.0...v1.286.0) (2022-11-24)


### Bug Fixes

* or-1143 increase limit for body processing ([c1d4aae](https://github.com/informatievlaanderen/organisation-registry/commit/c1d4aae9a56d7b6480abd017a39d457a27ef04c2))


### Features

* or-1138 add  domain unit tests ([b2de335](https://github.com/informatievlaanderen/organisation-registry/commit/b2de335f48a9c76bf3596609b80aa887d4fe5dec))
* or-1138 cleanup ([9b8f7b0](https://github.com/informatievlaanderen/organisation-registry/commit/9b8f7b005395bdf9bf351c39e0226cf52056d1d2))
* or-1138 create delete endpoint in admin api for organisationlocations ([c115180](https://github.com/informatievlaanderen/organisation-registry/commit/c11518007422105bac3587b5e717b60727c4e513))
* or-1138 create endpoint in backoffice api for removing organisationlocations ([45e30c5](https://github.com/informatievlaanderen/organisation-registry/commit/45e30c569bc6f9d9541c6a1411d94d3fe98f363f))

# [1.285.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.284.0...v1.285.0) (2022-11-24)


### Features

* or-1143 add logging ([568df9b](https://github.com/informatievlaanderen/organisation-registry/commit/568df9bb04469b33e7e3265c16b385fad78beea3))

# [1.284.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.283.0...v1.284.0) (2022-11-24)


### Features

* or-1143 clean up & refactoring ([2c64d0d](https://github.com/informatievlaanderen/organisation-registry/commit/2c64d0dded6b0724569b20f39cfca58539e1507f))
* or-1143 run on selfhosted ([5c5aab3](https://github.com/informatievlaanderen/organisation-registry/commit/5c5aab31a631cb7be340bbf98e8cd1c632cf9f37))
* or-1143 run on selfhosted and ubuntu ([faf0021](https://github.com/informatievlaanderen/organisation-registry/commit/faf00217f7ef866f88b4142b8d60d04579dd75ff))
* or-1143 run on ubuntu ([408276c](https://github.com/informatievlaanderen/organisation-registry/commit/408276cb515fc9139526bb78b97c949bf8f1e27d))
* or-1143 try self-hosted runner ([e0c10e0](https://github.com/informatievlaanderen/organisation-registry/commit/e0c10e0440d97f0bb95900975f0de965d6fd0749))

# [1.283.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.282.0...v1.283.0) (2022-11-24)


### Features

* or-1134 mob ([5b0ac62](https://github.com/informatievlaanderen/organisation-registry/commit/5b0ac62a279e7c13de89fb2cb3484f647f4b1a30))
* or-1143 add MEP background service ([e7bdef6](https://github.com/informatievlaanderen/organisation-registry/commit/e7bdef6b3d44b0b5c77107153ee100979f4f461a))
* or-1143 add MEP fields to document ([cde4f08](https://github.com/informatievlaanderen/organisation-registry/commit/cde4f08137a47620f1c7593e835811d1b239b83b))
* or-1143 search for entitledtovote ([a2a9b18](https://github.com/informatievlaanderen/organisation-registry/commit/a2a9b1844a0fa19aafaa93427b8567058fafdd76))
* or-1143 temp ([d7bd43e](https://github.com/informatievlaanderen/organisation-registry/commit/d7bd43e4403d698de7687c3221e4eb883387ccec))

# [1.282.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.281.1...v1.282.0) (2022-11-03)


### Features

* or-1284 change footer ([6ad66a1](https://github.com/informatievlaanderen/organisation-registry/commit/6ad66a1d5bea5f1fff5f342ea83989e65dc12599))

## [1.281.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.281.0...v1.281.1) (2022-11-02)


### Bug Fixes

* or-1284 update footer text ([d81284b](https://github.com/informatievlaanderen/organisation-registry/commit/d81284b4b3f6be80cf290c217bdcf0e49893d160))

# [1.281.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.280.0...v1.281.0) (2022-11-02)


### Features

* or-1283 add cancellation to powerbi ([e237ed5](https://github.com/informatievlaanderen/organisation-registry/commit/e237ed5131c37241112cb4c0070286db98a1f3b7))
* or-1283-add-scrollsize-to-config ([05cd50c](https://github.com/informatievlaanderen/organisation-registry/commit/05cd50c6c17c90315e52c29446b0aad9e643ef21))

# [1.280.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.279.0...v1.280.0) (2022-10-31)


### Features

* or-1284 change Agentschap -> agentschap ([11e4f07](https://github.com/informatievlaanderen/organisation-registry/commit/11e4f071b7304158174311aa54d8bc68351768e0))

# [1.279.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.278.0...v1.279.0) (2022-10-31)


### Features

* or-1284 change informatie -> digitaal vlaanderen ([cb110db](https://github.com/informatievlaanderen/organisation-registry/commit/cb110db0fedf4091091539dbffc89bda3477f5bd))

# [1.278.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.277.0...v1.278.0) (2022-10-27)


### Features

* or-1269 fix power bi again ([b041b4f](https://github.com/informatievlaanderen/organisation-registry/commit/b041b4f51c3a54246cc0c430b1056bfaf2f0e8f8))

# [1.277.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.276.0...v1.277.0) (2022-10-26)


### Features

* or-1269 add scrolltimeout to configuration ([7822473](https://github.com/informatievlaanderen/organisation-registry/commit/78224730f45ef900161cbec89b5e226d953d6d8f))
* or-1269 remove query parameters from api + default sort ([6ec309e](https://github.com/informatievlaanderen/organisation-registry/commit/6ec309e2107a0f9b53a3e0a7601815b8d135c743))
* or-1269 start with fresh search when scroll timed out ([6658808](https://github.com/informatievlaanderen/organisation-registry/commit/665880896810d3ec05004536c4293bd7e195e821))

# [1.276.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.275.1...v1.276.0) (2022-10-07)


### Features

* or-1243 enable ImportApi and PowerBIApi Features in prd ([fead58a](https://github.com/informatievlaanderen/organisation-registry/commit/fead58a02a94095fc45261f200938f461e2c88bc))

## [1.275.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.275.0...v1.275.1) (2022-08-31)


### Bug Fixes

* or-1153 resolve nullreference for bodyregistered event ([a7b507b](https://github.com/informatievlaanderen/organisation-registry/commit/a7b507bc26a7f87eba384067b95fd6b5a183c016))

# [1.275.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.274.0...v1.275.0) (2022-08-31)


### Bug Fixes

* add null check in organisationformalframeworkupdated event ([e6659cc](https://github.com/informatievlaanderen/organisation-registry/commit/e6659cc0190a158c930e0b016583393f4763a67b))


### Features

* or-1158 add rebuilder to deployment ([2b15192](https://github.com/informatievlaanderen/organisation-registry/commit/2b15192f52967d1a7f910866655a293840a593a1))

# [1.274.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.273.0...v1.274.0) (2022-08-31)


### Features

* or-1158 rebuild events on staging ([77ef733](https://github.com/informatievlaanderen/organisation-registry/commit/77ef7334c0efd5a51e599d1d88897c491986792f))

# [1.273.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.272.0...v1.273.0) (2022-08-29)


### Features

* or-1142 public search api returns bodyclassifications ([28ca88e](https://github.com/informatievlaanderen/organisation-registry/commit/28ca88e8e2060e7913a350ad97451ff27a7c5a93))

# [1.272.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.271.0...v1.272.0) (2022-08-29)


### Features

* or-1154 minor additions for automated tests ([2ed8dff](https://github.com/informatievlaanderen/organisation-registry/commit/2ed8dff80657ca52da3e96aaecab31e452b88917))

# [1.271.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.270.0...v1.271.0) (2022-08-25)


### Features

* or-1159 add get aggregate endpoint ([9b1590f](https://github.com/informatievlaanderen/organisation-registry/commit/9b1590feed135af28482a28fc912bf765aa1af10))

# [1.270.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.269.0...v1.270.0) (2022-08-23)


### Bug Fixes

* or-1070 guard remove capacities in UI ([93d0d19](https://github.com/informatievlaanderen/organisation-registry/commit/93d0d19cc89ba62efd6740240b41d23e1ffbe69d))


### Features

* or-1140 add final unit tests ([7321898](https://github.com/informatievlaanderen/organisation-registry/commit/7321898a86f9de619dec48b85a8552e7eb11d99a))

# [1.269.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.268.1...v1.269.0) (2022-08-22)


### Bug Fixes

* properly end expression ([8d9a479](https://github.com/informatievlaanderen/organisation-registry/commit/8d9a479cb54201556ba3909fb8406cd456ec0dc2))
* use job's needs ([0283fed](https://github.com/informatievlaanderen/organisation-registry/commit/0283fed503b2969bd644c48ce0fa3eaf45909328))
* use job's needs with proper syntax ([def5028](https://github.com/informatievlaanderen/organisation-registry/commit/def5028844fb78df719ef714543fb8afdaa0e135))
* use result io status, and hard-coded name ([ffd3f46](https://github.com/informatievlaanderen/organisation-registry/commit/ffd3f464ebfdd32d3cc03025400b38ebfc8cb271))


### Features

* provide more useful slack notification ([5140114](https://github.com/informatievlaanderen/organisation-registry/commit/514011426f7cc963c7332690f3201cfc5dd8c9fa))
* use needs io jobs ([436a427](https://github.com/informatievlaanderen/organisation-registry/commit/436a4276c5e51fa043adae6b1a355c25a3f71fc9))

## [1.268.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.268.0...v1.268.1) (2022-08-18)


### Bug Fixes

* or-1155 clear spaces (to force build) ([a84d383](https://github.com/informatievlaanderen/organisation-registry/commit/a84d38354b86253c75585f8b68d6d7a830691c75))
* or-1155 use correct name now repo has changed ([e6dd8f1](https://github.com/informatievlaanderen/organisation-registry/commit/e6dd8f1619343f08d34f1ec24b1b1139031724a9))

# [1.268.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.267.1...v1.268.0) (2022-08-16)


### Features

* or-1154 add bodylifecyclephase tests ([c2147e8](https://github.com/informatievlaanderen/organisation-registry/commit/c2147e8afb57af252309dfdb349c26f54ccecb43))

## [1.267.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.267.0...v1.267.1) (2022-08-14)


### Bug Fixes

* or-1111 various fixes to cjmBeheerder ([fa9f5ff](https://github.com/informatievlaanderen/organisation-registry/commit/fa9f5ffdf4c980df9da77ad9be3df75a8a28c585))

# [1.267.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.266.0...v1.267.0) (2022-08-12)


### Features

* or-1139 add more unit tests ([e581f49](https://github.com/informatievlaanderen/organisation-registry/commit/e581f4930305dfeec99b751e2afeafe4f21b1fce))
* or-1154 create tests for bodycontacts and bodyformalframeworks (coverage) ([e1bc1ec](https://github.com/informatievlaanderen/organisation-registry/commit/e1bc1eca274050b80c8a97d71f9bf3e509996e74))

# [1.266.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.265.0...v1.266.0) (2022-08-11)


### Features

* or-1139 add unit tests ([9ec21e8](https://github.com/informatievlaanderen/organisation-registry/commit/9ec21e80b1ccc573e5cb244904663ec29aeab38f))
* or-1160 expose parameters via public api ([efdf1c4](https://github.com/informatievlaanderen/organisation-registry/commit/efdf1c4c396d68796d354e438220221312d46b1b))

# [1.265.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.264.0...v1.265.0) (2022-08-11)


### Features

* or-1154 add tests ([7fb4feb](https://github.com/informatievlaanderen/organisation-registry/commit/7fb4feb806aece297ad5458addd1b408f8f295a1))

# [1.264.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.263.1...v1.264.0) (2022-08-11)


### Features

* separate powerbi export docs ([1b56222](https://github.com/informatievlaanderen/organisation-registry/commit/1b56222c85e492ced0be477473a0784890200408))

## [1.263.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.263.0...v1.263.1) (2022-08-10)


### Bug Fixes

* or-1111 prevent crashes on body ([77742df](https://github.com/informatievlaanderen/organisation-registry/commit/77742df64a7958c635671be74c8cc9b45f8e775e))

# [1.263.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.262.0...v1.263.0) (2022-08-10)


### Features

* or-1111 add tests for role parsing ([70f13dc](https://github.com/informatievlaanderen/organisation-registry/commit/70f13dc3c779112bcad78ec04d1ea57010290d7f))

# [1.262.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.261.2...v1.262.0) (2022-08-10)


### Features

* or-1111 add support for cjmBeheerder role claim ([24a920b](https://github.com/informatievlaanderen/organisation-registry/commit/24a920b672425cb2f5ebb2e72d26a0fc28b79870))

## [1.261.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.261.1...v1.261.2) (2022-08-09)


### Bug Fixes

* or-1136 organisation guard ([4a54d94](https://github.com/informatievlaanderen/organisation-registry/commit/4a54d9438a2954767f6e7175986050a042b452f6))
* or-1136 show buttons if logged in ([f4fabd3](https://github.com/informatievlaanderen/organisation-registry/commit/f4fabd3270d25b50254d4a668ba110f8b7144261))

## [1.261.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.261.0...v1.261.1) (2022-08-09)


### Bug Fixes

* or-1125 don't use period anymore ([9b18079](https://github.com/informatievlaanderen/organisation-registry/commit/9b180797a5066599e7ff17b7f593153c7522c60d))

# [1.261.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.260.1...v1.261.0) (2022-08-09)


### Features

* or-1136 remove cjm rights ([57c60b9](https://github.com/informatievlaanderen/organisation-registry/commit/57c60b9baeceac3f75a115c39087da4669f5a36f))
* or-1140 cleanup ([5ac08c0](https://github.com/informatievlaanderen/organisation-registry/commit/5ac08c074e420a891c5ed08034ac134505922a67))

## [1.260.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.260.0...v1.260.1) (2022-08-09)


### Bug Fixes

* or-1139 show username and role on login ([888a73d](https://github.com/informatievlaanderen/organisation-registry/commit/888a73d0460161aa2a66ac6f9f308855efaf7492))

# [1.260.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.259.0...v1.260.0) (2022-08-07)


### Features

* use test solution again ([ffeae2b](https://github.com/informatievlaanderen/organisation-registry/commit/ffeae2bfbf06189b29001037f4d2a1b324c1d9be))

# [1.259.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.258.0...v1.259.0) (2022-08-07)


### Features

* use dotCover for coverage ([3abbb32](https://github.com/informatievlaanderen/organisation-registry/commit/3abbb32bc96403a8b3940897b73f6801794f8027))
* use prebuilt image for acm ([c2bcd78](https://github.com/informatievlaanderen/organisation-registry/commit/c2bcd781789dbf7eaf836a215ed188d2d489ce22))

# [1.258.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.257.0...v1.258.0) (2022-08-07)


### Features

* add coverage with dotnet-coverage ([324af22](https://github.com/informatievlaanderen/organisation-registry/commit/324af221be8e813f7070a0243b92addefe80e770))
* add ng and vue build to pre-merge checks ([2dc76b0](https://github.com/informatievlaanderen/organisation-registry/commit/2dc76b0d5e216efbe8764bfde743872a9434efeb))
* add workflow for pr's ([1fe7e04](https://github.com/informatievlaanderen/organisation-registry/commit/1fe7e0429b48fb9144bc06e49b8f855191f946a1))
* build sln using build script first ([07a4f29](https://github.com/informatievlaanderen/organisation-registry/commit/07a4f29dc7326e3a8a3ae59ccc9dca64606f815f))
* fix name and stuff ([82f9972](https://github.com/informatievlaanderen/organisation-registry/commit/82f99728a376d753c7d20f22856b4bf74a7ec53d))
* move dotnet tool restore ([04abaee](https://github.com/informatievlaanderen/organisation-registry/commit/04abaeecc46e10c60d1ca14d9309d9454ab44ef1))
* or-1126 remove logging ([e86db4a](https://github.com/informatievlaanderen/organisation-registry/commit/e86db4a92c6824848a587894969f299307d144ab))
* re-add condition for sonar ([6583aa3](https://github.com/informatievlaanderen/organisation-registry/commit/6583aa305a03cafb9d6e9a071729416e42b614f1))
* remove condition for dotnet tool restore ([891b729](https://github.com/informatievlaanderen/organisation-registry/commit/891b7296991114cb325a18802fa25dcb2d3e55f0))
* remove condition for sonar ([a112806](https://github.com/informatievlaanderen/organisation-registry/commit/a11280600c670cbf3a0965ef00d71bab01fa86f5))
* remove duplicate build step ([adc963e](https://github.com/informatievlaanderen/organisation-registry/commit/adc963ee96441fc352a3470ec14671c8748a2762))
* rename actions ([f361866](https://github.com/informatievlaanderen/organisation-registry/commit/f361866a5c62eba0a278e9d02e1c13699efce145))
* rename steps ([3230b5c](https://github.com/informatievlaanderen/organisation-registry/commit/3230b5ccd14d853b9aaad57a39b56b037b8ff561))
* rename workflow ([0d7c129](https://github.com/informatievlaanderen/organisation-registry/commit/0d7c12950c70e28898a4e9bbf350b2de877958b7))
* rename workflow step & fix typo ([6ec6bba](https://github.com/informatievlaanderen/organisation-registry/commit/6ec6bba65c496ab4529508735b65db99848d20b6))
* restore dotnet tools ([02e22cd](https://github.com/informatievlaanderen/organisation-registry/commit/02e22cde426bff23708626160b894d694f764510))
* run code analysis without caching ([a027022](https://github.com/informatievlaanderen/organisation-registry/commit/a027022062a4c03c10d2bab701f4933fa58f3dd4))
* run dotnet-coverage through local tools ([655d35c](https://github.com/informatievlaanderen/organisation-registry/commit/655d35c874fe4da2a45a6de4d9f258bd118a1ae0))
* try sonarcloud on PR ([b63fd9e](https://github.com/informatievlaanderen/organisation-registry/commit/b63fd9e3cd463090fdd197866483a4ef3569240b))
* update workflow name ([c8b8938](https://github.com/informatievlaanderen/organisation-registry/commit/c8b8938e41d9707a5d818a0f83467f527bb9c72f))
* use ./ syntax ([bf68db6](https://github.com/informatievlaanderen/organisation-registry/commit/bf68db68bd3dedccce4c1e0b8c836b100c94fc6a))

# [1.257.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.256.0...v1.257.0) (2022-08-05)


### Features

* or-1111 add CjmBeheerder role in Angular ([a896271](https://github.com/informatievlaanderen/organisation-registry/commit/a8962712403683b79f175016f42b567984b9e3a1))
* or-1111 add CjmBeheerder role in Angular ([ad99037](https://github.com/informatievlaanderen/organisation-registry/commit/ad990374096936fdc06e805ad7c612f8a1429435))

# [1.256.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.255.0...v1.256.0) (2022-08-04)


### Bug Fixes

* or-1111 repair unittests ([baf85c0](https://github.com/informatievlaanderen/organisation-registry/commit/baf85c098b9a987a88f146b0be853ecfdf491c58))


### Features

* or-1111 cjm beheerder can do algemeen beheer ([0742bb8](https://github.com/informatievlaanderen/organisation-registry/commit/0742bb80e08b46d8ee6b7d8c3d77849f3cff843b))
* or-1111 enabling cjm beheerder: policies ([57589a3](https://github.com/informatievlaanderen/organisation-registry/commit/57589a3912e02d629708145a16a63748fa5d3312))

# [1.255.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.254.0...v1.255.0) (2022-08-02)


### Features

* or-1126 add console again ([619e626](https://github.com/informatievlaanderen/organisation-registry/commit/619e626c1f27370e7befee2fd6d30a75ffbe4c5f))
* or-1126 correctly substitute prefix from resources ([ae74150](https://github.com/informatievlaanderen/organisation-registry/commit/ae74150bc7711d3ce8db8abd0ac25580fa0093cc))
* or-1126 perform wiremock setup if none ([4e6fbe9](https://github.com/informatievlaanderen/organisation-registry/commit/4e6fbe9fba671129cfa6cecf9add4b6e20fa5523))
* or-1126 put files for wiremock mapping ([05c4757](https://github.com/informatievlaanderen/organisation-registry/commit/05c4757930239e1ac67bc36f3cc5a5241d8c61cd))
* or-1126 try putting via api fixture ([07bf04a](https://github.com/informatievlaanderen/organisation-registry/commit/07bf04ac0f2cda4f0b5a1c23e44d1a5b320f839d))
* or-1126 use System.Net.Http.Json & optimize includes ([980d9a4](https://github.com/informatievlaanderen/organisation-registry/commit/980d9a47fba81e47f1c3149d3e3b331cdaab1a0e))
* use prebuilt wiremock image ([cfe5f72](https://github.com/informatievlaanderen/organisation-registry/commit/cfe5f727cd867d703d20ff2afc4e8932619fd3ee))

# [1.254.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.253.0...v1.254.0) (2022-08-01)


### Features

* or-1126 don't skip tests ([12e89f6](https://github.com/informatievlaanderen/organisation-registry/commit/12e89f69aca706875d365c8b967d015dc7a62ac0))
* or-1126 ignore failing tests for now ([3a7a836](https://github.com/informatievlaanderen/organisation-registry/commit/3a7a83667c34b50d6c1ba62cd06344982e103cf6))
* or-1126 log webhost to console ([153641a](https://github.com/informatievlaanderen/organisation-registry/commit/153641a933840f7f944c07127c9dc8fbda041652))
* or-1126 remove logging from test webserver ([70b3183](https://github.com/informatievlaanderen/organisation-registry/commit/70b3183230e20aed449bfbec8eacfe34c565c6f0))
* or-1126 use acm image in tests ([3b4f737](https://github.com/informatievlaanderen/organisation-registry/commit/3b4f737d3929ad76d6b1b5918a10b14a875637b9))
* or-1126 use localhost ([c59559e](https://github.com/informatievlaanderen/organisation-registry/commit/c59559ec19303ece1ea3c9c8a76764bd0af1e4e4))
* or-1126 use localhost ([69894f9](https://github.com/informatievlaanderen/organisation-registry/commit/69894f976564bd7d9ca238509f541d47a9139eaf))

# [1.253.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.252.0...v1.253.0) (2022-08-01)


### Features

* or-1126 push to ghcr ([e7e3bd9](https://github.com/informatievlaanderen/organisation-registry/commit/e7e3bd962d07ee0c20cf6b087f1e8e1e37f3ccea))

# [1.252.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.251.0...v1.252.0) (2022-08-01)


### Features

* or-1126 login to ghcr ([243b2a4](https://github.com/informatievlaanderen/organisation-registry/commit/243b2a44b17ec8f0af9d466c6ac28406721617cf))

# [1.251.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.250.0...v1.251.0) (2022-08-01)


### Features

* or-1126 use interpolation ([b71da25](https://github.com/informatievlaanderen/organisation-registry/commit/b71da25c076b05765ee6a371a4b9bc7aba57c71e))

# [1.250.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.249.0...v1.250.0) (2022-08-01)


### Features

* or-1126 fix typ ([d2509e6](https://github.com/informatievlaanderen/organisation-registry/commit/d2509e638e58d49818e61f205f3b41d9de8ba011))

# [1.249.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.248.0...v1.249.0) (2022-07-31)


### Features

* or-1126 push acm through build-push-action ([86d2f25](https://github.com/informatievlaanderen/organisation-registry/commit/86d2f253160c7d4ef3959594178d5e2ddfbe6041))

# [1.248.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.247.0...v1.248.0) (2022-07-31)


### Features

* or-1126 only use 2 cpus ([3be3f8e](https://github.com/informatievlaanderen/organisation-registry/commit/3be3f8e1c93cf87361e19359dd16c903bfb06a41))
* or-1126 push acm image ([0a5f62f](https://github.com/informatievlaanderen/organisation-registry/commit/0a5f62fe7af559c40f2aff2ff322f41f64a9abd1))

# [1.247.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.246.0...v1.247.0) (2022-07-31)


### Features

* or-1126 run targets in parallel ([0560e98](https://github.com/informatievlaanderen/organisation-registry/commit/0560e987a616a94750c2a25e67ddaa4ed3659a31))

# [1.246.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.245.1...v1.246.0) (2022-07-29)


### Features

* or-1126 don't push scheduler ([23e8335](https://github.com/informatievlaanderen/organisation-registry/commit/23e8335724b0b189e0704513e9e9e499b1f1ae33))

## [1.245.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.245.0...v1.245.1) (2022-07-29)


### Reverts

* Revert all build script changes ([3d91187](https://github.com/informatievlaanderen/organisation-registry/commit/3d9118783ffe0177e6fd98f38cda49f76bbe4661))

# [1.245.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.244.0...v1.245.0) (2022-07-29)


### Features

* or-1126 fix indenting ([b1dbc58](https://github.com/informatievlaanderen/organisation-registry/commit/b1dbc5881a77851d3fe25081031c22b47d74c0ce))
* or-1126 fix indenting (again) ([6acedc8](https://github.com/informatievlaanderen/organisation-registry/commit/6acedc83456d238c0a8b2f07ee26a0867e1ee1d6))
* or-1126 fix more indenting ([2cf64ca](https://github.com/informatievlaanderen/organisation-registry/commit/2cf64ca8eb5cb67dbcc32e1884904e469d9cc612))
* or-1126 tag image before pushing & run in parallel ([8085519](https://github.com/informatievlaanderen/organisation-registry/commit/808551953c711fc641375294433666a53c45aaf1))
* or-1139 redirect decentraal beheerder on login ([8954c1d](https://github.com/informatievlaanderen/organisation-registry/commit/8954c1df899701c27c4ee198fcb12415fe466d53))

# [1.244.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.243.0...v1.244.0) (2022-07-29)


### Features

* or-1126 push acm image to ghcr ([8a9cd16](https://github.com/informatievlaanderen/organisation-registry/commit/8a9cd16696127ef07a7ddc7fa18013793877de8c))

# [1.243.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.242.0...v1.243.0) (2022-07-28)


### Features

* or-1126 remove scheduler push ([10a5d73](https://github.com/informatievlaanderen/organisation-registry/commit/10a5d738df14710050db9eeb6da8181d86854791))

# [1.242.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.241.2...v1.242.0) (2022-07-28)


### Features

* or-1126 containerize identity server ([30c8764](https://github.com/informatievlaanderen/organisation-registry/commit/30c87641c5134d26b40370fb76435c329424198d))
* or-1126 push identity server ([76dde42](https://github.com/informatievlaanderen/organisation-registry/commit/76dde424d09c494b90e716b88494cc9aafbab4af))

## [1.241.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.241.1...v1.241.2) (2022-07-28)


### Bug Fixes

* or-1127 allow empty string as valid value ([e436829](https://github.com/informatievlaanderen/organisation-registry/commit/e4368295aa94fd0047185155c095f510802557b3))

## [1.241.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.241.0...v1.241.1) (2022-07-28)


### Bug Fixes

* or-1127 allow empty string as valid value ([94bd125](https://github.com/informatievlaanderen/organisation-registry/commit/94bd125654330c76a03f52d59d60fbcf4abf7722))

# [1.241.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.240.0...v1.241.0) (2022-07-28)


### Features

* or-1127 make validation error more readable ([21c27a4](https://github.com/informatievlaanderen/organisation-registry/commit/21c27a4002c725b194c2de6261ea5a82257e8f2d))

# [1.240.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.239.0...v1.240.0) (2022-07-27)


### Features

* or-1127 fix tests validate email ([b817a22](https://github.com/informatievlaanderen/organisation-registry/commit/b817a225279fc92abc299e1c124ed7539974df79))
* or-1127 validate email addresses ([20bdae8](https://github.com/informatievlaanderen/organisation-registry/commit/20bdae8f48583af8fdfb81e5e6f07ee11f177dad))

# [1.239.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.238.0...v1.239.0) (2022-07-26)


### Features

* or-1019 add ui element for removal of functions ([7608712](https://github.com/informatievlaanderen/organisation-registry/commit/7608712763e32ec0a1e2f1636cf63958bbbc4ff8))

# [1.238.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.237.0...v1.238.0) (2022-07-26)


### Features

* or-1019 do not remove when function is used in capacity ([7818bbe](https://github.com/informatievlaanderen/organisation-registry/commit/7818bbecb16a65de2cb01fb8fc268af2114f2406))

# [1.237.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.236.1...v1.237.0) (2022-07-26)


### Features

* or-1019 implement deletion of organisationfunctions ([00732fb](https://github.com/informatievlaanderen/organisation-registry/commit/00732fb15926b601d9da348856d2b0e537c86447))

## [1.236.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.236.0...v1.236.1) (2022-07-26)

# [1.236.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.235.0...v1.236.0) (2022-07-26)


### Features

* or-1019 cleanup duplicate validations ([1e2ba4e](https://github.com/informatievlaanderen/organisation-registry/commit/1e2ba4e168f831578fb1e5dabad1ca5bfadc1fbd))

# [1.235.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.234.0...v1.235.0) (2022-07-25)


### Features

* or-1129 add trashbin on UI ([0aa01d0](https://github.com/informatievlaanderen/organisation-registry/commit/0aa01d0a76783b41fa4ac1c57268cc0068838630))
* or-1129 refactor permissions ([757aff6](https://github.com/informatievlaanderen/organisation-registry/commit/757aff692daa27a43daabc1e3f19a606802b8a5f))
* or-1129 verwijderen van organisationformalframeworks ([e3ef047](https://github.com/informatievlaanderen/organisation-registry/commit/e3ef047b09bac121d3344ffd39b9ebae0edb2878))

# [1.234.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.233.1...v1.234.0) (2022-07-25)


### Bug Fixes

* or-1119 fix build ([505c697](https://github.com/informatievlaanderen/organisation-registry/commit/505c697342e9245e4d15caa7a1015af2ebded67d))


### Features

* or-1119 increase coverage organisationFormalFramework ([7968548](https://github.com/informatievlaanderen/organisation-registry/commit/796854856d92733cd8b108990ef654775108782a))
* or-1119 unittest AddOrganisationCapacity ([88a65f6](https://github.com/informatievlaanderen/organisation-registry/commit/88a65f6df4c0adbb28358c14cf772f01d1fe6c01))

## [1.233.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.233.0...v1.233.1) (2022-07-25)


### Bug Fixes

* or-1125 add timeout message to exception when calling magda ([108e61d](https://github.com/informatievlaanderen/organisation-registry/commit/108e61dc75889701a14bfd4324aeada6f4bff5bb))

# [1.233.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.232.1...v1.233.0) (2022-07-19)


### Features

* or-1118 add removal of bankAccounts ([d724420](https://github.com/informatievlaanderen/organisation-registry/commit/d7244208177bf47720c53d258af03b86a3d9259d))

## [1.232.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.232.0...v1.232.1) (2022-07-18)


### Bug Fixes

* or-887 correct error message ([8773981](https://github.com/informatievlaanderen/organisation-registry/commit/8773981c0fe9f1a01049f9c315d4345ce227bf0d))
* or-887 correct error message ([abe23c4](https://github.com/informatievlaanderen/organisation-registry/commit/abe23c4d61f8a8165496257010003d238ae54458))

# [1.232.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.231.1...v1.232.0) (2022-07-18)


### Features

* or-1121 or-1124 add contact edit api endpoints and tests ([33284ef](https://github.com/informatievlaanderen/organisation-registry/commit/33284ef1815dcb00a389b63cc221c4b795d6c2f3))

## [1.231.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.231.0...v1.231.1) (2022-07-18)


### Bug Fixes

* or-877 assure classification is part of type ([b9de629](https://github.com/informatievlaanderen/organisation-registry/commit/b9de62910e56895c0780479fe4e82f5858e0187b))

# [1.231.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.230.1...v1.231.0) (2022-07-18)


### Features

* or-1119 add coverage for parameters ([422d366](https://github.com/informatievlaanderen/organisation-registry/commit/422d366f836a791582714ff0a1020ece23bfe837))

## [1.230.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.230.0...v1.230.1) (2022-07-14)


### Bug Fixes

* or-1106 prevent two identical classifications on organisation ([9dc9bca](https://github.com/informatievlaanderen/organisation-registry/commit/9dc9bca28da665ae52152e2bb92e57b0a1539dfd))

# [1.230.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.229.1...v1.230.0) (2022-07-14)


### Features

* or-1119 increase coverage by adding moar parameterstests ([fa8eac5](https://github.com/informatievlaanderen/organisation-registry/commit/fa8eac5e4064a871892a7210da1a089614ca6d8c))

## [1.229.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.229.0...v1.229.1) (2022-07-14)


### Bug Fixes

* or-875 or-876 validate formatting problems correctly ([0fb93c8](https://github.com/informatievlaanderen/organisation-registry/commit/0fb93c89ae6177937f1a0279954dacdaf0c09d4b))

# [1.229.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.228.0...v1.229.0) (2022-07-13)


### Bug Fixes

* or-877 replace Fact with EnvVarIgnoreFact -> ignore test on CI for now ([c82c5c5](https://github.com/informatievlaanderen/organisation-registry/commit/c82c5c5080ba49225c0d0c93d9ab54d89b37ad70))


### Features

* or-877 create and update organisationorganisationclassifications through editapi ([cddfcca](https://github.com/informatievlaanderen/organisation-registry/commit/cddfccaf9ad7d884c8da2fa20e6170cb4293b502))

# [1.228.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.227.0...v1.228.0) (2022-07-13)


### Features

* or-879 remove use of security service ([88b3b3e](https://github.com/informatievlaanderen/organisation-registry/commit/88b3b3ea6e86b38fad19ece08572e1e81edfa5e7))

# [1.227.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.226.0...v1.227.0) (2022-07-12)


### Features

* or-1106 add tests ([3d67156](https://github.com/informatievlaanderen/organisation-registry/commit/3d671562887f0db56404c0c5ee53b92fd82f7a0f))

# [1.226.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.225.0...v1.226.0) (2022-07-11)


### Features

* or-1106 allow different classifications to overlap ([a16f948](https://github.com/informatievlaanderen/organisation-registry/commit/a16f948a0e90ac5658f89621be53a163575d75fa))

# [1.225.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.224.1...v1.225.0) (2022-07-08)


### Features

* or-875 thow invalid bic exception ([62b58ae](https://github.com/informatievlaanderen/organisation-registry/commit/62b58ae33128f375c9a70871b6819832b408b60e))

## [1.224.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.224.0...v1.224.1) (2022-07-07)


### Bug Fixes

* or-879 allow test user to add and edit ([0f18ee3](https://github.com/informatievlaanderen/organisation-registry/commit/0f18ee3225bccec944746ef727c61c99cb19def7))

# [1.224.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.223.0...v1.224.0) (2022-07-07)


### Features

* or-879 allow orafin to add and edit organisation keys ([4a6c68c](https://github.com/informatievlaanderen/organisation-registry/commit/4a6c68cce8cb50f49289b64e5543732e3d223155))

# [1.223.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.222.0...v1.223.0) (2022-07-06)


### Features

* cleanup of obsolete role: Beheerder ([955c6cf](https://github.com/informatievlaanderen/organisation-registry/commit/955c6cfc5dd5ffbd29cf29931df9a04d117d5620))
* or-875 allow client to specify whether bankacc nr is iban ([6afd8eb](https://github.com/informatievlaanderen/organisation-registry/commit/6afd8eb3a7e6696dcca15bc197e8ff79e39ac54a))
* or-875 don't allow overlapping bankaccountnrs anymore ([499f11d](https://github.com/informatievlaanderen/organisation-registry/commit/499f11d717acbbed8ae091f3ce190af2e7ba4193))
* or-875 use isIban from request msg ([7d524ca](https://github.com/informatievlaanderen/organisation-registry/commit/7d524cafae4bc6d14b321ca8d07beb0d1b752b5a))

# [1.222.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.221.1...v1.222.0) (2022-07-05)


### Features

* or-876 create and update bankaccountnumber through edit api ([9bdcb57](https://github.com/informatievlaanderen/organisation-registry/commit/9bdcb57e581b1779775ba32b557fff929615cc29))

## [1.221.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.221.0...v1.221.1) (2022-07-04)


### Bug Fixes

* or-1113 improve logging ([4fa4c67](https://github.com/informatievlaanderen/organisation-registry/commit/4fa4c675012d65877fa41024a580ea4e3c26c2f6))
* or-1113 repair some bugs in scheduled commands service ([52cde9a](https://github.com/informatievlaanderen/organisation-registry/commit/52cde9aba7bebe2cf19e124cb68b729effaa010c))

# [1.221.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.220.2...v1.221.0) (2022-07-04)


### Features

* or-1113 powerbi featureflag ([350993c](https://github.com/informatievlaanderen/organisation-registry/commit/350993cb6d5ad97ffcca1b47c95573951a4def48))

## [1.220.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.220.1...v1.220.2) (2022-07-01)


### Bug Fixes

* scheduled commands service doesn't stop when fetching of commands fails ([a88bccb](https://github.com/informatievlaanderen/organisation-registry/commit/a88bccb70254a3718732fc6899d727654439a2a5))

## [1.220.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.220.0...v1.220.1) (2022-07-01)


### Bug Fixes

* unittests with remote server ([d78cbb4](https://github.com/informatievlaanderen/organisation-registry/commit/d78cbb49dc0fd67dbd1d6ed29797d5d154b66ae6))

# [1.220.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.219.0...v1.220.0) (2022-07-01)


### Features

* or-763 allow testclient in policies ([08a827b](https://github.com/informatievlaanderen/organisation-registry/commit/08a827b3d34bcbbb9d697ed7a3445647b390b32c))
* or-763 fix link ([1e768d5](https://github.com/informatievlaanderen/organisation-registry/commit/1e768d50247729e4867d79aff7ad881055e3d261))

# [1.219.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.218.1...v1.219.0) (2022-06-30)


### Bug Fixes

* or-1109 create esFacade local instead of field in SearchController ([f4bba0e](https://github.com/informatievlaanderen/organisation-registry/commit/f4bba0e897e4a037ffbbb08d200fdc59f9f438c6))
* skip unstable test ([014ff4b](https://github.com/informatievlaanderen/organisation-registry/commit/014ff4bdde2718d74ecc5117bb794300ca08a4e0))


### Features

* or-763 apply policies for edit api; add tests ([591b155](https://github.com/informatievlaanderen/organisation-registry/commit/591b155c9fb556d8b7b892470f2d17cc59d9d8fb))
* or-763 reduce load for api integration tests ([d4369e3](https://github.com/informatievlaanderen/organisation-registry/commit/d4369e3664689acf45e2043dc8206721786ff7b5))

## [1.218.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.218.0...v1.218.1) (2022-06-30)

# [1.218.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.217.2...v1.218.0) (2022-06-30)


### Features

* or-1093 streaming search for Power BI ([4caec99](https://github.com/informatievlaanderen/organisation-registry/commit/4caec996ecca0be8e5b5854ec2fee1846684ed04))

## [1.217.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.217.1...v1.217.2) (2022-06-29)


### Bug Fixes

* or-1094 add roles to user for import terminate organisation ([44cdaa0](https://github.com/informatievlaanderen/organisation-registry/commit/44cdaa09fc3b4d79b8a71b0daeef5d95714513c3))

## [1.217.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.217.0...v1.217.1) (2022-06-29)


### Bug Fixes

* or-1094 remove policy from handler, add policy to iteration ([a6a70a8](https://github.com/informatievlaanderen/organisation-registry/commit/a6a70a81edc574d80712410c2e26cfb51e3ebe56))

# [1.217.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.216.0...v1.217.0) (2022-06-28)


### Features

* or-1094 fix label policy with unit tests ([0c660a3](https://github.com/informatievlaanderen/organisation-registry/commit/0c660a373829af02a36bc8d34a9fd1f1ea12fba2))
* or-1094 fix usings + rename methods ([001dad9](https://github.com/informatievlaanderen/organisation-registry/commit/001dad988cbd5abbede9cc7eb1f14c512b0df1d0))
* or-763 fix route ([93e52bc](https://github.com/informatievlaanderen/organisation-registry/commit/93e52bc63d66ddc5883de84e6540546c5545d38e))

# [1.216.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.215.2...v1.216.0) (2022-06-28)


### Features

* or-763 create organisation from kbonumber ([8cb46ce](https://github.com/informatievlaanderen/organisation-registry/commit/8cb46ceec3ac5a1e07bb75981f4c13541924a6b0))
* or-763 hyjack createOrgFromKbo ([d148e7c](https://github.com/informatievlaanderen/organisation-registry/commit/d148e7c0d6970faab6a8eae0bac9dbb09729199e))

## [1.215.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.215.1...v1.215.2) (2022-06-27)


### Bug Fixes

* or-1094 don't check labelpolicy when there are no labels ([253f41a](https://github.com/informatievlaanderen/organisation-registry/commit/253f41aaaccb3fa5ff3952f1a104f95c30e49fc8))

## [1.215.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.215.0...v1.215.1) (2022-06-24)


### Bug Fixes

* or-1099 use validity in search query ([f6e314d](https://github.com/informatievlaanderen/organisation-registry/commit/f6e314dbc682254b6915087c4d5c494fff863665))

# [1.215.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.214.0...v1.215.0) (2022-06-24)


### Bug Fixes

* or-1102 reload page on navigate between legacy and new ([047edb6](https://github.com/informatievlaanderen/organisation-registry/commit/047edb6e8a8b08131f9c6cbb76c0d6ea161c8c38))


### Features

* or-1102 use correct vlimpers logic for import ([dd92a8d](https://github.com/informatievlaanderen/organisation-registry/commit/dd92a8daaabdf6a0ba5a3eeae5ffb5fe49e3082c))

# [1.214.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.213.0...v1.214.0) (2022-06-23)


### Features

* or-1094 navbar + other UI stuff ([ceb00d4](https://github.com/informatievlaanderen/organisation-registry/commit/ceb00d48a3da1ecc37a77155a51730e4fbe8af6b))

# [1.213.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.212.0...v1.213.0) (2022-06-23)


### Features

* or-1094 security is correctly checked for import (ie Vlimpers) ([59e6ab7](https://github.com/informatievlaanderen/organisation-registry/commit/59e6ab7224e244669b41ce8a60f006fc2315750b))

# [1.212.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.211.0...v1.212.0) (2022-06-23)


### Features

* or-1092 correct translation for create/stop in UI ([725c27e](https://github.com/informatievlaanderen/organisation-registry/commit/725c27eb67e4d399927babc7a77a8b4767034864))
* or-1092 write combined exception for domain errors ([0a52902](https://github.com/informatievlaanderen/organisation-registry/commit/0a52902257676e695ffafe4b82c4b129d5f07572))

# [1.211.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.210.0...v1.211.0) (2022-06-22)


### Features

* or-1092 add unit tests ([21c6347](https://github.com/informatievlaanderen/organisation-registry/commit/21c6347d469249411a364aceae9ed93b6a274f6d))

# [1.210.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.209.0...v1.210.0) (2022-06-22)


### Features

* or-1092 implement frontend + command handler ([b5abd42](https://github.com/informatievlaanderen/organisation-registry/commit/b5abd42b471df0d386b333d0cea2def6859509fd))

# [1.209.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.208.3...v1.209.0) (2022-06-21)


### Features

* or-1092 import stop organisations ([a4602cf](https://github.com/informatievlaanderen/organisation-registry/commit/a4602cfe29df7971d78f94c54d8764b51e4a705b))

## [1.208.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.208.2...v1.208.3) (2022-06-21)

## [1.208.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.208.1...v1.208.2) (2022-06-20)

## [1.208.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.208.0...v1.208.1) (2022-06-20)

# [1.208.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.207.0...v1.208.0) (2022-06-20)


### Features

* or-1072 resolve small issue with labels ([f1f258f](https://github.com/informatievlaanderen/organisation-registry/commit/f1f258f663f88bd8ac4ae55a6b04babbb5624a18))

# [1.207.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.206.0...v1.207.0) (2022-06-17)


### Features

* or-1072 add labels to organisations ([b5ee639](https://github.com/informatievlaanderen/organisation-registry/commit/b5ee6397e84c84ac604392d833418c3a1a48e2da))

# [1.206.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.205.1...v1.206.0) (2022-06-17)


### Features

* or-1072 parse labels ([df2b467](https://github.com/informatievlaanderen/organisation-registry/commit/df2b4677cbc2d3775dd91e11d3a7908d305b28ea))

## [1.205.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.205.0...v1.205.1) (2022-06-17)

# [1.205.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.204.0...v1.205.0) (2022-06-14)


### Features

* or-1042 return better fault when parent ref is wrong ([bd4aab5](https://github.com/informatievlaanderen/organisation-registry/commit/bd4aab58fca01e3d03eef1dc811d24fd67dfe674))
* or-1069 avoid unknow charachters in csv files ([2dd3326](https://github.com/informatievlaanderen/organisation-registry/commit/2dd33265b599be9f8ab309e5ff6d2350ac8e2e7b))

# [1.204.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.203.0...v1.204.0) (2022-06-14)


### Bug Fixes

* or-1042 fix unittests + case sensitivity + some casting issues ([00d12e6](https://github.com/informatievlaanderen/organisation-registry/commit/00d12e6917647f27956ccaafde37999a443fb8a7))


### Features

* or-1042 import nested organisations (tree) ([1e838a3](https://github.com/informatievlaanderen/organisation-registry/commit/1e838a3c6dd84f92f8e705f3c4a986e6246d17ef))

# [1.203.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.202.0...v1.203.0) (2022-06-13)


### Features

* or-1042 finish unittest ([01a4b78](https://github.com/informatievlaanderen/organisation-registry/commit/01a4b7855da953e0a18700bfa9e309a9ed7fd313))

# [1.202.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.201.1...v1.202.0) (2022-06-13)


### Features

* or-1085 hide resultlink when not success or failure (Geslaagd of Gefaald) ([d4e8fe3](https://github.com/informatievlaanderen/organisation-registry/commit/d4e8fe351954bb60130a9dd1bab8f5d665c2ccbd))

## [1.201.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.201.0...v1.201.1) (2022-06-10)


### Bug Fixes

* or-1080 make sure that the service doesnt stop when an error occurs ([01e1d34](https://github.com/informatievlaanderen/organisation-registry/commit/01e1d34e3b3c3a260e6cfe325d88ad1d6c705ca2))

# [1.201.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.200.2...v1.201.0) (2022-06-10)


### Features

* or-1080 add unit tests ([1bc9b75](https://github.com/informatievlaanderen/organisation-registry/commit/1bc9b758a8021d7b91eb7fb4400d561229c4e19a))

## [1.200.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.200.1...v1.200.2) (2022-06-10)


### Bug Fixes

* or-1088 amend nullcheck with check on empty or whitespace ([33ef5e8](https://github.com/informatievlaanderen/organisation-registry/commit/33ef5e80ba5d0e50a4f8979fcdc3202f86a19e16))

## [1.200.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.200.0...v1.200.1) (2022-06-10)


### Bug Fixes

* or-1080 install npm with legacy support ([dbc2199](https://github.com/informatievlaanderen/organisation-registry/commit/dbc2199c46f138213ba26d48d3444b01db7b75c5))
* or-1080 resolve validation and other issues concerning the import ([436646a](https://github.com/informatievlaanderen/organisation-registry/commit/436646a4f3aa9a1735020649c8dc9c6de02cff74))

# [1.200.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.199.4...v1.200.0) (2022-06-09)


### Bug Fixes

* or-1080 fix unittests ([ef16f28](https://github.com/informatievlaanderen/organisation-registry/commit/ef16f28a166e8209795cdb91c6cec21af032b81f))


### Features

* or-1080 add importorganisationCommandHandler with tests ([929357c](https://github.com/informatievlaanderen/organisation-registry/commit/929357c8666de1f37cc78d07eea4fab2187de7de))
* or-1080 add unit tests for validators ([834b298](https://github.com/informatievlaanderen/organisation-registry/commit/834b2980bbd34df138ef1f68a222b0636373c34b))
* or-1080 import organisations from csv fixed last issues ([e52a95c](https://github.com/informatievlaanderen/organisation-registry/commit/e52a95c13fa6f208adc28c98c1fca62729d82c6c))

## [1.199.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.199.3...v1.199.4) (2022-06-08)


### Bug Fixes

* or-1078 use EF compatible syntax ([3a793eb](https://github.com/informatievlaanderen/organisation-registry/commit/3a793eb478e087ba2f0bf381552548b50fe6f03f))

## [1.199.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.199.2...v1.199.3) (2022-06-08)


### Bug Fixes

* or-1078 organisatie kan terug worden afgesloten met de stopknop ([f252118](https://github.com/informatievlaanderen/organisation-registry/commit/f2521185211253a6f8f2410aeaf2a70ba0fce50e))

## [1.199.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.199.1...v1.199.2) (2022-06-03)


### Bug Fixes

* or-1039 fix parent validation again ([4cad485](https://github.com/informatievlaanderen/organisation-registry/commit/4cad48510b38201e183c8dea2c99ed3f49e0c1e2))

## [1.199.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.199.0...v1.199.1) (2022-06-03)


### Bug Fixes

* or-1039 fix cache queries ([9dc29e9](https://github.com/informatievlaanderen/organisation-registry/commit/9dc29e95d18d4a466dd1dc0e4b2cc70b577430bb))
* or-1039 fix unit test ([0fa6533](https://github.com/informatievlaanderen/organisation-registry/commit/0fa65331e103e6eddb8abbe7a17ef3514fe56727))

# [1.199.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.198.0...v1.199.0) (2022-06-02)


### Features

* or-1076 fix empty body number ([a3f3161](https://github.com/informatievlaanderen/organisation-registry/commit/a3f3161491d78c8ba4a127530135cf46f8453eee))

# [1.198.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.197.0...v1.198.0) (2022-06-02)


### Bug Fixes

* or-1039 datevalidator: check for null or whitespace instead of nullorempty ([af89303](https://github.com/informatievlaanderen/organisation-registry/commit/af893032373c32ed9048bb796fc37eb9e2b57bb1))
* or-1039 fix testfiles: columnnames ([234357e](https://github.com/informatievlaanderen/organisation-registry/commit/234357e8b7a69e45e714870ba5124ab32733171c))
* or-1039 fix unittests ([8e6b312](https://github.com/informatievlaanderen/organisation-registry/commit/8e6b312dac6d57089b6bcb5966746cdcee087fb0))


### Features

* or-1039 validate parent values ([7347e8f](https://github.com/informatievlaanderen/organisation-registry/commit/7347e8feea7e79e36a4f5813d6709a3e204747c2))

# [1.197.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.196.0...v1.197.0) (2022-06-01)


### Features

* or-1071 refactor namespaces api ([ea23f33](https://github.com/informatievlaanderen/organisation-registry/commit/ea23f33c2ef987bcf637c832bdf98628812734aa))
* or-1071 refactor namespaces configuration.database ([31d9e79](https://github.com/informatievlaanderen/organisation-registry/commit/31d9e7952079dbe6074ce516ca0f1a775bcc211f))
* or-1071 refactor namespaces elasticsearch ([85d6e55](https://github.com/informatievlaanderen/organisation-registry/commit/85d6e55b588c83eec36641f243cff4a0cdfd92fa))
* or-1071 refactor namespaces elasticsearch.projections ([9e6d84e](https://github.com/informatievlaanderen/organisation-registry/commit/9e6d84ebd98578df869113626bd869da86a30547))
* or-1071 refactor namespaces infrastructure ([7937768](https://github.com/informatievlaanderen/organisation-registry/commit/79377682e7cac9d9dc90f921faacc86753540b8c))
* or-1071 refactor namespaces kbomutations ([b4b7956](https://github.com/informatievlaanderen/organisation-registry/commit/b4b79560f24139bbd0284b5c07e4baf367d489da))
* or-1071 refactor namespaces magda ([72238db](https://github.com/informatievlaanderen/organisation-registry/commit/72238dbe667032c4f6e95285ecd917c3eda736c1))
* or-1071 refactor namespaces projections.delegations ([21a34a6](https://github.com/informatievlaanderen/organisation-registry/commit/21a34a6fb9cd817dab4ed280d7a56aca596e1e82))
* or-1071 refactor namespaces projections.reporting ([2cc36ac](https://github.com/informatievlaanderen/organisation-registry/commit/2cc36acc74958ee665bdb34ba6d3d51feaf90709))
* or-1071 refactor namespaces rebuilder ([782d246](https://github.com/informatievlaanderen/organisation-registry/commit/782d246d97495b38ea5ff2b6953e9769ef6e44bc))
* or-1071 refactor namespaces sqlserver ([eb8498e](https://github.com/informatievlaanderen/organisation-registry/commit/eb8498e044acf81465b5a6037aa57c3b5210112b))
* or-1071 refactor namespaces tests ([4ef3749](https://github.com/informatievlaanderen/organisation-registry/commit/4ef374925fb58ac265c38f83924f36fd9a70f5e2))
* or-1071 refactor namespaces ui ([f77ac98](https://github.com/informatievlaanderen/organisation-registry/commit/f77ac98ce619f3ed690a2b58d41a19d8609c7cdb))
* or-1071 refactor namespaces vlaanderenbenotifier ([76e5168](https://github.com/informatievlaanderen/organisation-registry/commit/76e5168d09d43bf07356d68ed3063af5176e98c3))

# [1.196.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.195.0...v1.196.0) (2022-06-01)


### Features

* or-1039 validate uniqueness of references ([c3bda15](https://github.com/informatievlaanderen/organisation-registry/commit/c3bda15777730386d83a7f1ad96b06528d55f23f))

# [1.195.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.9...v1.195.0) (2022-06-01)


### Features

* or-1039 validate content ([7d9835a](https://github.com/informatievlaanderen/organisation-registry/commit/7d9835a8b5cdf71785e7c95c598979a80d090c00))
* or-1039 validate field counts + trim values ([a5db5d1](https://github.com/informatievlaanderen/organisation-registry/commit/a5db5d1c9b4bc3f157369f27e0c82dbaed38ee4a))
* or-1039 validate required fields ([e56f14a](https://github.com/informatievlaanderen/organisation-registry/commit/e56f14a0e206fb342cff62ef6f7d57fdf2556b0d))

## [1.194.9](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.8...v1.194.9) (2022-05-31)

## [1.194.8](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.7...v1.194.8) (2022-05-30)


### Bug Fixes

* or-1025 add quotes to column names in error messages ([b53020b](https://github.com/informatievlaanderen/organisation-registry/commit/b53020b1054ce3e8fdf434c92863fdfc26a55903))

## [1.194.7](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.6...v1.194.7) (2022-05-30)


### Bug Fixes

* fix unittests ([3eee5fb](https://github.com/informatievlaanderen/organisation-registry/commit/3eee5fb722d66c3e6a69460ae45a2b113bfa65cc))

## [1.194.6](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.5...v1.194.6) (2022-05-30)


### Bug Fixes

* or-1013 handle single role ([cb085f0](https://github.com/informatievlaanderen/organisation-registry/commit/cb085f0f45a86f0a740fdc88fa75a6339f5b64d1))

## [1.194.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.4...v1.194.5) (2022-05-30)

## [1.194.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.3...v1.194.4) (2022-05-30)


### Bug Fixes

* assert string.empty instead of null ([3b84b57](https://github.com/informatievlaanderen/organisation-registry/commit/3b84b57bea709b2237d7810538cee3740e935cca))

## [1.194.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.2...v1.194.3) (2022-05-27)

## [1.194.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.1...v1.194.2) (2022-05-27)

## [1.194.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.194.0...v1.194.1) (2022-05-26)

# [1.194.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.193.1...v1.194.0) (2022-05-25)


### Features

* or-1025 improve import csv header validation ([ed02e33](https://github.com/informatievlaanderen/organisation-registry/commit/ed02e3369cff13a7bc8c65f9213cc71db49cace3))

## [1.193.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.193.0...v1.193.1) (2022-05-25)

# [1.193.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.192.1...v1.193.0) (2022-05-24)


### Features

* or-1025 validate import header ([ae648a6](https://github.com/informatievlaanderen/organisation-registry/commit/ae648a64e22d273bd9386c58f31344cd8b2edcde))

## [1.192.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.192.0...v1.192.1) (2022-05-24)

# [1.192.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.191.0...v1.192.0) (2022-05-23)


### Features

* or-1045 add missing identity server ui ([b6b4c76](https://github.com/informatievlaanderen/organisation-registry/commit/b6b4c76e62a764af653834e412bdb6ec258d84ac))
* or-1045 fix identityserver chrome samesite cookies ([793e4f8](https://github.com/informatievlaanderen/organisation-registry/commit/793e4f8f22bced7779f31563912ad8d88c382ba0)), closes [/github.com/IdentityServer/IdentityServer4/issues/4165#issuecomment-599987118](https://github.com//github.com/IdentityServer/IdentityServer4/issues/4165/issues/issuecomment-599987118)

# [1.191.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.190.0...v1.191.0) (2022-05-23)


### Features

* or-1024 add extra capacity to regelgevingbeheerder ([0248bc4](https://github.com/informatievlaanderen/organisation-registry/commit/0248bc42bc65c45c2f419d79342410071374e19e))

# [1.190.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.189.1...v1.190.0) (2022-05-23)


### Features

* or-1013 add manual refresh option ([3354812](https://github.com/informatievlaanderen/organisation-registry/commit/33548123d157a8064acc7d6222f00aae5ce345da))

## [1.189.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.189.0...v1.189.1) (2022-05-20)

# [1.189.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.188.0...v1.189.0) (2022-05-20)


### Features

* or-1013 disable upload btn when no file to upload ([6795deb](https://github.com/informatievlaanderen/organisation-registry/commit/6795deb3168816d796a66d37f558bbdd47340ba5))
* or-1013 make alerts prettier ([cd0f235](https://github.com/informatievlaanderen/organisation-registry/commit/cd0f2354f9475dcb4561486bfdbc1bd59d674020))

# [1.188.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.187.3...v1.188.0) (2022-05-20)


### Features

* or-1013 alert on session expiration ([b5abbd3](https://github.com/informatievlaanderen/organisation-registry/commit/b5abbd39949bd744b2e6a95251d57166be625e62))
* or-1013 handle errors ([18c11fe](https://github.com/informatievlaanderen/organisation-registry/commit/18c11febb0eb5f9e3c92595198b870af3e7db6ae))
* or-1013 handle errors ([0a8fc17](https://github.com/informatievlaanderen/organisation-registry/commit/0a8fc1729bfaaaae85b62780b41b219a7ff70a0a))
* or-1013 provide icons ([59de42f](https://github.com/informatievlaanderen/organisation-registry/commit/59de42f0e9a3c4884c6243b702f38d5327a2b096))
* or-1013 show alert on server error ([25d73c8](https://github.com/informatievlaanderen/organisation-registry/commit/25d73c82579b70c512c8e99bf0b372be9af06c0e))


### Reverts

* Revert "feat: or-1013 handle errors" ([a5c550b](https://github.com/informatievlaanderen/organisation-registry/commit/a5c550b8519a583cf163e8eac8fe860d9e933fc4))

## [1.187.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.187.2...v1.187.3) (2022-05-20)

## [1.187.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.187.1...v1.187.2) (2022-05-20)


### Bug Fixes

* or-1013 use Dutch locale for moment.js ([e34b077](https://github.com/informatievlaanderen/organisation-registry/commit/e34b0774acb16788a2a9e4e889a022f7e2cd7c34))

## [1.187.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.187.0...v1.187.1) (2022-05-20)


### Bug Fixes

* or-1013 use Dutch status names ([7464441](https://github.com/informatievlaanderen/organisation-registry/commit/7464441a4feb4f226e2dd1a779a8f6d305b25e97))

# [1.187.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.186.0...v1.187.0) (2022-05-19)


### Features

* or-1013 allow download of uploaded file ([8ecaaf2](https://github.com/informatievlaanderen/organisation-registry/commit/8ecaaf2dc6b8ba3f6cbf5d2e072c588c10615e71))

# [1.186.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.185.1...v1.186.0) (2022-05-19)


### Bug Fixes

* or-979 fix unittests ([e5e29ef](https://github.com/informatievlaanderen/organisation-registry/commit/e5e29efbb369299ff6e8bbbf96e9cb54c7ce697b))


### Features

* or-1013 clear uploaded file; ui improvements ([2079c35](https://github.com/informatievlaanderen/organisation-registry/commit/2079c355529e235271cf3df2b6569f80c6e368b4))
* or-1013 show relative time in import status list ([62b2f95](https://github.com/informatievlaanderen/organisation-registry/commit/62b2f95136d58331b74ed045372995002aafec35))

## [1.185.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.185.0...v1.185.1) (2022-05-19)


### Bug Fixes

* or-1013 fix or api uri param name ([84939c1](https://github.com/informatievlaanderen/organisation-registry/commit/84939c1bf4e56693519a25c88e72027d7b160bd3))

# [1.185.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.184.1...v1.185.0) (2022-05-19)


### Bug Fixes

* add v2 to auth redirect ([aa117f1](https://github.com/informatievlaanderen/organisation-registry/commit/aa117f11bbc7c33c5fe5305b840fd9bafb25cadb))
* or-1013 fix ef linq query ([6a6b2b1](https://github.com/informatievlaanderen/organisation-registry/commit/6a6b2b119e82ff95cf3b301698f94947b739d4ee))
* re-enable service ([00cc3d3](https://github.com/informatievlaanderen/organisation-registry/commit/00cc3d31fbafc1103d03663b429501228e6e95ce))


### Features

* guard routes ([60a76cc](https://github.com/informatievlaanderen/organisation-registry/commit/60a76ccbb3b920c28ee1382712747408650fc1bf))
* or-1013 don't provide oidc client ([5b0b04b](https://github.com/informatievlaanderen/organisation-registry/commit/5b0b04b86f14d4b42138269eee602b6d4e38ad58))
* or-1013 make user auth work ([cdd90b5](https://github.com/informatievlaanderen/organisation-registry/commit/cdd90b58dabb322d35907871d66ecb772155b5be))
* or-1013 show user in navbar when authenticated ([abda6ce](https://github.com/informatievlaanderen/organisation-registry/commit/abda6cedd1158d0b099a822d5ba48e7459c863dc))
* redirect to unauthorized ([5dc5528](https://github.com/informatievlaanderen/organisation-registry/commit/5dc55289e4b6294e6d6820e3bdfb315c20d43177))

## [1.184.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.184.0...v1.184.1) (2022-05-19)

# [1.184.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.183.0...v1.184.0) (2022-05-18)


### Bug Fixes

* pass NPM_TOKEN to semantic release step ([053b6a9](https://github.com/informatievlaanderen/organisation-registry/commit/053b6a9a4bbef45862b83e4594bc91a38113f90c))


### Features

* or-1013 add feature gate for import api ([cd6bd8f](https://github.com/informatievlaanderen/organisation-registry/commit/cd6bd8fe07747ddb876bba93dc3a121362a3d939))
* or-1013 added apiUri to vue ([3b84e12](https://github.com/informatievlaanderen/organisation-registry/commit/3b84e125fdcf2737ac9fd1de695dfcb2b51de4c7))
* or-1013 file upload ui ([171728f](https://github.com/informatievlaanderen/organisation-registry/commit/171728f1a08b1e23d0286be35d004805804b99ea))
* or-1013 implement statuslist ([bb51538](https://github.com/informatievlaanderen/organisation-registry/commit/bb5153841ae888b3e97097478e1b1e8c5931c71c))

# [1.183.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.182.1...v1.183.0) (2022-05-16)


### Features

* or-1013 api: upload file + retreive status ([56ca991](https://github.com/informatievlaanderen/organisation-registry/commit/56ca991f293daca2f8a6424f4366a94dec756ea3))

## [1.182.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.182.0...v1.182.1) (2022-05-16)


### Bug Fixes

* make vue2 work under subfolder ([1c02c7d](https://github.com/informatievlaanderen/organisation-registry/commit/1c02c7d2f5833246f6fee6d296d4faf1d3311406))
* or-1033 remove duplicate controller method ([e941f1d](https://github.com/informatievlaanderen/organisation-registry/commit/e941f1d0a281939901e5977fa3c463e93f6e2ff3))
* or-979 replace generic CanHandle with reflection ([7d2f384](https://github.com/informatievlaanderen/organisation-registry/commit/7d2f3841899953397ae824f59d3a96cb17b645a8))

# [1.182.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.181.1...v1.182.0) (2022-05-16)


### Features

* add vue2 version of user interface with vlaanderen style ([c96c0af](https://github.com/informatievlaanderen/organisation-registry/commit/c96c0afdf2dd447d9a2a9456c3913bc2ddcd0650))

## [1.181.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.181.0...v1.181.1) (2022-05-13)

# [1.181.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.180.2...v1.181.0) (2022-05-13)


### Bug Fixes

* site build dependency ([0f00e8b](https://github.com/informatievlaanderen/organisation-registry/commit/0f00e8be688d544cbaa5f680983be2fe57c8e113))


### Features

* add vue sub-site ([acd7fd5](https://github.com/informatievlaanderen/organisation-registry/commit/acd7fd59f5b41f42043e9d379518439f424345b7))

## [1.180.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.180.1...v1.180.2) (2022-05-12)

## [1.180.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.180.0...v1.180.1) (2022-05-12)

# [1.180.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.179.2...v1.180.0) (2022-05-12)


### Features

* or-1032 migrate ElasticSearch.Projections to aws service ([038227f](https://github.com/informatievlaanderen/organisation-registry/commit/038227f2a22c1a97d1d7cb0e025b5c076f937b2d))

## [1.179.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.179.1...v1.179.2) (2022-05-12)

## [1.179.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.179.0...v1.179.1) (2022-05-12)


### Bug Fixes

* or-931 add showAll to report ([298cdcb](https://github.com/informatievlaanderen/organisation-registry/commit/298cdcb2e5d8d644321862af69f683a235b2b40d))

# [1.179.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.178.2...v1.179.0) (2022-05-12)


### Bug Fixes

* or-1016 delete action now works ([c54491a](https://github.com/informatievlaanderen/organisation-registry/commit/c54491ac5d8dd7957b423eb6acbc4429d7e07941))


### Features

* or-1016 remove organisation capacity backend ([752db16](https://github.com/informatievlaanderen/organisation-registry/commit/752db1670377e7f623867511e219e242bd1d9a7c))
* or-1016 remove organisation capacity fronted ([7314355](https://github.com/informatievlaanderen/organisation-registry/commit/73143554cd04d9cb6da4300b356aceb59c3ce322))

## [1.178.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.178.1...v1.178.2) (2022-05-11)

## [1.178.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.178.0...v1.178.1) (2022-05-11)

# [1.178.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.177.0...v1.178.0) (2022-05-10)


### Features

* or-931 remove capacities ([6834af8](https://github.com/informatievlaanderen/organisation-registry/commit/6834af88b09e7872c9655073f656271d09b1b13a))

# [1.177.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.176.1...v1.177.0) (2022-05-09)


### Bug Fixes

* or-992 correctly add user to unittests setup ([b085448](https://github.com/informatievlaanderen/organisation-registry/commit/b085448ed9141eab2bc8bf759ba36f834e320f76))


### Features

* or-1027 refactor AddOrganisationKey ([91cca65](https://github.com/informatievlaanderen/organisation-registry/commit/91cca65bd473441c4a068255d7aa49d556e4cf59))
* or-1027 refactor AddOrganisationRegulation ([306a3d1](https://github.com/informatievlaanderen/organisation-registry/commit/306a3d135c3516ac7d016cb4fb4c93eaabe6eb3b))
* or-1027 refactor UpdateOrganisationInfoLimitedToVlimpers ([0aea897](https://github.com/informatievlaanderen/organisation-registry/commit/0aea8973a237b9adeca622ffc9f67ffb93d5fb69))
* or-1027 refactor UpdateOrganisationKey ([70e7a44](https://github.com/informatievlaanderen/organisation-registry/commit/70e7a4470a84f6d29dfdeda3f37ce59ff9898ad7))
* or-1027 refactor UpdateOrganisationNotLimitedToVlimpersCommandHandler ([c6af5b3](https://github.com/informatievlaanderen/organisation-registry/commit/c6af5b31407c2e650bf103c8bc561335c8154adb))
* or-1027 review comments ([d84f242](https://github.com/informatievlaanderen/organisation-registry/commit/d84f242735f771114ca292e55dc6084ed4a19734))
* or-992 createorganisation converted to envelopecommand ([ae8ae73](https://github.com/informatievlaanderen/organisation-registry/commit/ae8ae735e69892a6fdd08b19fddae72e67e15fae))
* or-992 refactor commands/users with envelope ([0d1292b](https://github.com/informatievlaanderen/organisation-registry/commit/0d1292b8a41ba92f99dbbd6fcd6fbbae87696586))
* or-992 refactor users UpdateOrganisation ([52a29bd](https://github.com/informatievlaanderen/organisation-registry/commit/52a29bd64b85ca6da7fb050b004573954d0b3b68))

## [1.176.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.176.0...v1.176.1) (2022-05-04)


### Bug Fixes

* or-894 invert condition for key removal ([340f08c](https://github.com/informatievlaanderen/organisation-registry/commit/340f08cd185107737ba893e6501a6a200a57332d))

# [1.176.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.175.1...v1.176.0) (2022-05-03)


### Features

* or-894 implement elastic search projections ([7054e0d](https://github.com/informatievlaanderen/organisation-registry/commit/7054e0de335f119a6b9c3afbfd7bf4ea86fac652))

## [1.175.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.175.0...v1.175.1) (2022-05-03)


### Bug Fixes

* bump buildpipeline and use build solution again ([14f610e](https://github.com/informatievlaanderen/organisation-registry/commit/14f610eaa09fea66773182d94587f18235459d64))
* upgrade build pipeline ([008e074](https://github.com/informatievlaanderen/organisation-registry/commit/008e0747653da47af53393478b6f0db7db2d5dd4))

# [1.175.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.174.0...v1.175.0) (2022-05-02)


### Features

* or-894 remove organisationkeys hostedservice ([021c3a0](https://github.com/informatievlaanderen/organisation-registry/commit/021c3a0e3a887e393a5aeffd96961491e29558fc))

# [1.174.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.173.0...v1.174.0) (2022-05-02)


### Features

* or-894 allow removal of keytypes in frontend ([0c8e2ce](https://github.com/informatievlaanderen/organisation-registry/commit/0c8e2ce5ee26e4a52223e718808b4888c225b07e))
* or-894 prevent duplicate events ([b922a36](https://github.com/informatievlaanderen/organisation-registry/commit/b922a364ef5f2de8590d058cbcf991639712bddf))

# [1.173.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.172.1...v1.173.0) (2022-05-02)


### Features

* or-894 allow removal of keytype in API ([58d7694](https://github.com/informatievlaanderen/organisation-registry/commit/58d7694b9dfa613e204a320c2aa0be2ea29a73fe))
* or-894 remove open search warnings ([387b1e8](https://github.com/informatievlaanderen/organisation-registry/commit/387b1e8d5b55b1e47990cbdc798e751f7849b673))

## [1.172.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.172.0...v1.172.1) (2022-04-29)


### Bug Fixes

* or-983 remove double slash in analytics ([1715233](https://github.com/informatievlaanderen/organisation-registry/commit/17152335d557eda2da8b462361ed0962e911fed5))

# [1.172.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.171.1...v1.172.0) (2022-04-29)


### Bug Fixes

* or-948 solve regression with sorting and paging ([8c4f28b](https://github.com/informatievlaanderen/organisation-registry/commit/8c4f28b99e3f837275e265d5ca0aff26f0407018))


### Features

* or-983 send page changes to analytics ([c0c27c2](https://github.com/informatievlaanderen/organisation-registry/commit/c0c27c2b761e8db078b373ea2ba381d226c7aa75))

## [1.171.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.171.0...v1.171.1) (2022-04-28)

# [1.171.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.170.0...v1.171.0) (2022-04-28)


### Bug Fixes

* or-974 make mandatory fields not nullable ([2938fb9](https://github.com/informatievlaanderen/organisation-registry/commit/2938fb90886429a5ed2c7083cec282d57d1b55be))


### Features

* add matomo tracking ([1fd5aaa](https://github.com/informatievlaanderen/organisation-registry/commit/1fd5aaa934d6b42429b4f4898dc9d05c3542c521))

# [1.170.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.169.0...v1.170.0) (2022-04-28)


### Bug Fixes

* or-944 fix broken login ([ad167c4](https://github.com/informatievlaanderen/organisation-registry/commit/ad167c42b4eb128fdf1e609e791d3012192a271e))


### Features

* or-947 enable box sorting ([05c7f8c](https://github.com/informatievlaanderen/organisation-registry/commit/05c7f8c74ded99de296dc949d7d51af7247a4a3d))

# [1.169.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.168.2...v1.169.0) (2022-04-27)


### Features

* or-944 empty arrays and order of fields correct for search api ([5fa7e52](https://github.com/informatievlaanderen/organisation-registry/commit/5fa7e5208424942519d697df0644dceaf521ac75))

## [1.168.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.168.1...v1.168.2) (2022-04-27)


### Bug Fixes

* or-428 navigatie verspringt niet meer per 1 ([2eb81ce](https://github.com/informatievlaanderen/organisation-registry/commit/2eb81ceb9b8f818fe45bf3b3a48f5c7ba18f8365))

## [1.168.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.168.0...v1.168.1) (2022-04-27)


### Bug Fixes

* or-963 added NuGet.config ([068a90a](https://github.com/informatievlaanderen/organisation-registry/commit/068a90a9014d0299a0a58d4ffe65ebcf29479a64))

# [1.168.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.167.0...v1.168.0) (2022-04-26)


### Bug Fixes

* fix of the fix ([c9e1287](https://github.com/informatievlaanderen/organisation-registry/commit/c9e12875e1c758ae8352328b04bafec57c903ee5))
* rebuilder with injected sequrity tree list ([539a954](https://github.com/informatievlaanderen/organisation-registry/commit/539a954ad8dd96b3df8fffff7b9f101160e0aa07))
* structurize fix of the fix ([3d2aab0](https://github.com/informatievlaanderen/organisation-registry/commit/3d2aab04906da49fb7754f07fd1755385a00860b))


### Features

* or-890 added unit tests ([b7a2206](https://github.com/informatievlaanderen/organisation-registry/commit/b7a2206822fcdf187788192b6903c7bf62342cb2))
* or-890 backend regelgeving ([65ba5fa](https://github.com/informatievlaanderen/organisation-registry/commit/65ba5faec27528dc9087447ba046588b2c9911d4))
* or-890 regulation policy ui + fixes ([6cbc08c](https://github.com/informatievlaanderen/organisation-registry/commit/6cbc08c217d13092b791c6debf0f0d65b1bd1548))
* or-890 review comments -> isEditable + policy checking ([ccebf06](https://github.com/informatievlaanderen/organisation-registry/commit/ccebf06ff0af1a7660ae51d867496a55a7f1b7d3))
* or-890 small refactoring ([e9c9058](https://github.com/informatievlaanderen/organisation-registry/commit/e9c9058b4ce64924c350b3ef24183e0740cf0d06))

# [1.167.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.166.1...v1.167.0) (2022-04-25)


### Bug Fixes

* or-974 review comments ([c32382f](https://github.com/informatievlaanderen/organisation-registry/commit/c32382f1d036aac6d8dae6efa8f0d1230c13c8b7))


### Features

* or-974 most remaining references to filtering.Filter -> filter ([f762f5e](https://github.com/informatievlaanderen/organisation-registry/commit/f762f5e5db2c7da5b6e70116f8c89f2faad1f4a7))
* or-974 refactoring 20220422 /1 ([1e55bf1](https://github.com/informatievlaanderen/organisation-registry/commit/1e55bf1fdf8e9d46bc318c549b30220a56b1b304))
* or-974 refactoring 20220422 /2 ([6f07e23](https://github.com/informatievlaanderen/organisation-registry/commit/6f07e23631617642b60c161498d33a559ccb318b))

## [1.166.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.166.0...v1.166.1) (2022-04-22)

# [1.166.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.165.0...v1.166.0) (2022-04-21)


### Bug Fixes

* or-955 rename CapacityType -> CapacityTypeId + fix order of parameters ([6a4474e](https://github.com/informatievlaanderen/organisation-registry/commit/6a4474ecca6ffee79796212e6689395be13b7201))


### Features

* or-955 hoedanigheid contactpersoon db ([9258bee](https://github.com/informatievlaanderen/organisation-registry/commit/9258bee4a703cab6c6c1e9e1720e4a2fc8972173))
* or-955 query capacities ([00c9859](https://github.com/informatievlaanderen/organisation-registry/commit/00c98590f35ad89ae988b2770f0b5b87e5e7cc25))
* or-955 ui + settings ([9dafb4c](https://github.com/informatievlaanderen/organisation-registry/commit/9dafb4c16d1ad69854079f6f66344908a940a1f0))
* or-955 updatehandler + unittests ([7b2a8c7](https://github.com/informatievlaanderen/organisation-registry/commit/7b2a8c7b9da4c43038ccd8d52f3ef25daf49fd7d))

# [1.165.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.164.0...v1.165.0) (2022-04-21)


### Features

* findrequiredasync ([98feaff](https://github.com/informatievlaanderen/organisation-registry/commit/98feafff7f200bf9b768199b979a31de64be5ab3))
* refactoring ([cc3c34e](https://github.com/informatievlaanderen/organisation-registry/commit/cc3c34eb637067bf9884ccd4c568eb562e7be6f0))
* refactoring nullability async await etc ([34d67c1](https://github.com/informatievlaanderen/organisation-registry/commit/34d67c1f34d0bdd97553776166e9b52e80b0caf1))

# [1.164.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.163.0...v1.164.0) (2022-04-20)


### Features

* or-954 classificatie kandidaat deugdelijk bestuur voor regelgevingdbbeheerder ([bb1a53b](https://github.com/informatievlaanderen/organisation-registry/commit/bb1a53b38337ee375bfb50732bf4f9ccecb9aa36))

# [1.163.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.162.0...v1.163.0) (2022-04-20)


### Features

* revert autogenerated file ([337c2bd](https://github.com/informatievlaanderen/organisation-registry/commit/337c2bd29d0db4d1c2c9441aff97e201bbf41b63))

# [1.162.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.161.0...v1.162.0) (2022-04-20)


### Features

* or-953 extend formalframeworkpolicy for regelgevingdbbeheerder ([346190f](https://github.com/informatievlaanderen/organisation-registry/commit/346190f4e58fb9835ad1070690d7ce2c21802d36))

# [1.161.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.160.1...v1.161.0) (2022-04-15)


### Bug Fixes

* or-945 update paket ([ce188db](https://github.com/informatievlaanderen/organisation-registry/commit/ce188dba73e30e2e593dd5089ec0d2f565e5500a))


### Features

* added todo comment ([8021dff](https://github.com/informatievlaanderen/organisation-registry/commit/8021dff58656d435c994144ec78b4a6879b82b8c))
* cleanup json stuff ([f5a5fd8](https://github.com/informatievlaanderen/organisation-registry/commit/f5a5fd8206936bd04364b45bf240a2612f74d6e3))
* configurationlistquery analogue to eventlistquery ([a6cb507](https://github.com/informatievlaanderen/organisation-registry/commit/a6cb50790ce6608d60d8bdd61633d26b1af3676e))
* exclude OpenSearch project form R# inspection ([8bc5421](https://github.com/informatievlaanderen/organisation-registry/commit/8bc5421b5867ebc50b7d46c69e9dc061859e6f8e))
* excluded AgentschapZorgEnGezondheidFtpDump from inspection ([6e9e037](https://github.com/informatievlaanderen/organisation-registry/commit/6e9e037a5ac59d0947a9b5350a89f71640a9c6cb))
* fixed async await ([6005802](https://github.com/informatievlaanderen/organisation-registry/commit/6005802b37e4d1dcedb541593292a135667b58aa))
* nullable fixes for Organisation AR ([2cbb561](https://github.com/informatievlaanderen/organisation-registry/commit/2cbb561bd3a4285e76f07a6acc92ea4f36926123))
* nullable fixes for OrganisationCommandHandlers ([c8f731e](https://github.com/informatievlaanderen/organisation-registry/commit/c8f731ecaebead040c50566aea6726a9104d99eb))
* okwithlocation -> okwithlocationheader ([ad47125](https://github.com/informatievlaanderen/organisation-registry/commit/ad471255e739442f42a6f25d161f8fa8ee8fad32))
* return create -> createWithLocationHeader ([092b458](https://github.com/informatievlaanderen/organisation-registry/commit/092b4588d7aaa5493d9953111def2bfdf9949a70))
* some more nullability cleanup ([462c252](https://github.com/informatievlaanderen/organisation-registry/commit/462c25216f80e6b5dff1bbe128640ec1beb04132))

## [1.160.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.160.0...v1.160.1) (2022-04-14)


### Bug Fixes

* or-889 use proper name for regelgevingbeheerder ([ae00c79](https://github.com/informatievlaanderen/organisation-registry/commit/ae00c79c12d02dcb6f8e376a718ab60f7ddb70c5))

# [1.160.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.159.0...v1.160.0) (2022-04-14)


### Features

* or-889 allow regelgevingbeheerder to login ([f67f19a](https://github.com/informatievlaanderen/organisation-registry/commit/f67f19ae3f818262c4000584210c75f605991635))

# [1.159.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.158.0...v1.159.0) (2022-04-13)


### Features

* cleanup ([fc893b2](https://github.com/informatievlaanderen/organisation-registry/commit/fc893b2c313b941ba93f59311c4337cac93be2bf))

# [1.158.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.157.0...v1.158.0) (2022-04-12)


### Features

* or-907 ui fixed for role changes ([0bf5752](https://github.com/informatievlaanderen/organisation-registry/commit/0bf575263e0c5df95dea29bd937b75b913055828))

# [1.157.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.156.0...v1.157.0) (2022-04-12)


### Features

* or-933 decentraalbeheerder instead of invoerder/beheerder ([2674dd3](https://github.com/informatievlaanderen/organisation-registry/commit/2674dd3b2ed7bee22759ad6bbdbc498a009ba582))

# [1.156.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.155.0...v1.156.0) (2022-04-12)


### Features

* or-936 don't overwrite ismainlocation on kbosync ([9b96e6b](https://github.com/informatievlaanderen/organisation-registry/commit/9b96e6b49b208f33de7d008dd901a1317486e1ea))
* or-936 unittest for ismainlocation not overwritten by kbosync ([542eecb](https://github.com/informatievlaanderen/organisation-registry/commit/542eecb567fe690962f4504898d060688f0ebae0))

# [1.155.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.154.0...v1.155.0) (2022-04-07)


### Features

* or-895 cleanup ([a5e23d0](https://github.com/informatievlaanderen/organisation-registry/commit/a5e23d00fa66bbb7dec61b8841c7355350cc5d3c))
* or-895 kbolocation can be set as mainlocation ([5214513](https://github.com/informatievlaanderen/organisation-registry/commit/5214513c86bdda4fc3876c0fc9d105c8f0bfa0bb))

# [1.154.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.153.0...v1.154.0) (2022-04-07)


### Bug Fixes

* or-921 remove lock to allow multiple hosted services to run ([9dcc8f0](https://github.com/informatievlaanderen/organisation-registry/commit/9dcc8f070e37a6b341a63edf06727ddb95391860))


### Features

* or-921 log start of sync using Information ([a5a7e5c](https://github.com/informatievlaanderen/organisation-registry/commit/a5a7e5c2563ec16907aaf001bf432d704f52b829))
* or-921 rename folder for HostedServices ([fbb3002](https://github.com/informatievlaanderen/organisation-registry/commit/fbb3002fce3996350ab88f052f1a0fa4a2af1d76))

# [1.153.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.152.1...v1.153.0) (2022-04-06)


### Bug Fixes

* or-921 use hosted service to sync kbo ([3d2cfeb](https://github.com/informatievlaanderen/organisation-registry/commit/3d2cfebd6d8ada19c21ee551c2a987ef6172f7c6))


### Features

* or-921 add wiremock config for RegistreerInschrijving ([04b7e16](https://github.com/informatievlaanderen/organisation-registry/commit/04b7e16ba81b2f5968d004a52a2fbb6b59220846))
* or-921 fix randomInts in ranges ([07a5420](https://github.com/informatievlaanderen/organisation-registry/commit/07a5420c6081e7011ee56cd71197156c2f71cba2))
* or-921 increase delay for scheduled commands ([887b5ee](https://github.com/informatievlaanderen/organisation-registry/commit/887b5ee09fea0fd7aa8701a2745b5648e3aaa50e))
* or-921 make hosted services configurable ([0f3f216](https://github.com/informatievlaanderen/organisation-registry/commit/0f3f2166ee5c207486fd1d7744370335c05d86e2))
* or-921 mock GeefOnderneming with wiremock ([667c3b6](https://github.com/informatievlaanderen/organisation-registry/commit/667c3b66a9db0f9d010165ea11881e8d6720d097))
* or-921 upgrade wiremock ([a3c5ffb](https://github.com/informatievlaanderen/organisation-registry/commit/a3c5ffb545d6236d0d8a9a907e431a2f86666c43))

## [1.152.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.152.0...v1.152.1) (2022-04-04)


### Bug Fixes

* make property get-only ([323b597](https://github.com/informatievlaanderen/organisation-registry/commit/323b597f26576a3cdc2fc8567559217766e90e63))
* or-908 trust server in integration tests ([fa2a40c](https://github.com/informatievlaanderen/organisation-registry/commit/fa2a40ccff3bb209c2640056860bb45b13aea756))
* or-930 fix mail notifs by not throwing randomly ([68194de](https://github.com/informatievlaanderen/organisation-registry/commit/68194de6bf97df81244726cef39f708c3fe91252))

# [1.152.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.151.1...v1.152.0) (2022-03-31)


### Features

* or-884 default sort by ovoNumber ([9a0e2d5](https://github.com/informatievlaanderen/organisation-registry/commit/9a0e2d5a5b4faf98573871208b2c0bec4a01aa53))

## [1.151.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.151.0...v1.151.1) (2022-03-29)


### Bug Fixes

* or-909 terminate personCapacities according to the right id ([0b087b6](https://github.com/informatievlaanderen/organisation-registry/commit/0b087b6762d5fe5b1bb7635d20677fd8cb5828fb))

# [1.151.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.150.0...v1.151.0) (2022-03-29)


### Bug Fixes

* or-852 make nullable for legacy events ([675b0fa](https://github.com/informatievlaanderen/organisation-registry/commit/675b0fa26efb41ec64cd417ee6872b310a6fed2a))
* or-909 make ES mass update work in tests ([3073f2c](https://github.com/informatievlaanderen/organisation-registry/commit/3073f2c7cde148c8de3d052262199b45d20f540f))
* or-909 renames & refactors ([5c78ea1](https://github.com/informatievlaanderen/organisation-registry/commit/5c78ea1fee809646533ad1c5264df6caa6eab4c7))


### Features

* or-909 delete indices after test run ([bc77d86](https://github.com/informatievlaanderen/organisation-registry/commit/bc77d86e3b44bf00ba38a1b6f5906e703f96dde5))
* or-910 fix appsettings ([fa552e4](https://github.com/informatievlaanderen/organisation-registry/commit/fa552e4b2093127c22e35b8335483105506bf85d))

# [1.150.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.149.1...v1.150.0) (2022-03-25)


### Features

* or-910 es tests on ci ([d076279](https://github.com/informatievlaanderen/organisation-registry/commit/d076279aaa225b53ae7e6363594432e0a4f0c1c6))

## [1.149.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.149.0...v1.149.1) (2022-03-24)


### Bug Fixes

* or-852 eventhandlers ([c037dcd](https://github.com/informatievlaanderen/organisation-registry/commit/c037dcd555e7e7fb142f7926d8e46aa2bde7d808))

# [1.149.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.148.0...v1.149.0) (2022-03-24)


### Features

* or-852 refactoring ([ff9b3d0](https://github.com/informatievlaanderen/organisation-registry/commit/ff9b3d070e54497123cbd71ad076fce54f1a8d96))

# [1.148.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.147.0...v1.148.0) (2022-03-24)


### Features

* or-852 refactor of config parameters ([441e6b6](https://github.com/informatievlaanderen/organisation-registry/commit/441e6b653842398ddec4674fb6c94c403a4ec3e0))
* or-852 terminate vlimperskey on termination of organisation ([b02b188](https://github.com/informatievlaanderen/organisation-registry/commit/b02b188760a06a9358b865c65fbcd337091744fd))

# [1.147.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.146.2...v1.147.0) (2022-03-24)


### Features

* or-698 only expose rendered description as description ([57fc580](https://github.com/informatievlaanderen/organisation-registry/commit/57fc580854750e1dcd0b7b2750a2b568a6de62af))

## [1.146.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.146.1...v1.146.2) (2022-03-22)


### Bug Fixes

* or_899 prevent mixing vlimpers and non-vlimpers on update ([6beb1d0](https://github.com/informatievlaanderen/organisation-registry/commit/6beb1d0290c802320cccaab3df5fe73a07326814))

## [1.146.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.146.0...v1.146.1) (2022-03-22)


### Bug Fixes

* or-751 use workRulesUrl instead of url ([a01d774](https://github.com/informatievlaanderen/organisation-registry/commit/a01d774ec7d5947ac5ac9f105a3466ff9d482743))

# [1.146.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.145.0...v1.146.0) (2022-03-18)


### Bug Fixes

* remove scheduler from production gh action ([4b98f44](https://github.com/informatievlaanderen/organisation-registry/commit/4b98f44c541a08222e079cfafe60bf01c0ec3237))


### Features

* or-751 add workrules pdf to regulations ([106ef7c](https://github.com/informatievlaanderen/organisation-registry/commit/106ef7cdbad5f0a390ea8b1c71509427eebdd635))
* or-751 proper validation ([b608995](https://github.com/informatievlaanderen/organisation-registry/commit/b60899511ec2cf529bdefd16296167ae14dd3abb))
* or-751 unittests ([11b0bed](https://github.com/informatievlaanderen/organisation-registry/commit/11b0bed3f7e0da3b61a3a953ddede1dd6a3774db))

# [1.145.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.144.0...v1.145.0) (2022-03-16)


### Features

* or-787 fixed elasticsearch tests (almost) ([80b3d23](https://github.com/informatievlaanderen/organisation-registry/commit/80b3d237148b1868c15b4076d12db0c91331871a))
* or-787 fixed final es test ([7e7a690](https://github.com/informatievlaanderen/organisation-registry/commit/7e7a690cd5aa0d5d963eef044b806573e0e731ec))
* or-787 improve EnvVarIgnoreFact ([2ee1532](https://github.com/informatievlaanderen/organisation-registry/commit/2ee15324137d663525d71d52ea1778aba906734b))
* or-787 resolve review comments ([82406e9](https://github.com/informatievlaanderen/organisation-registry/commit/82406e9834136209c7e00c8a1b46356101b3a84d))

# [1.144.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.143.0...v1.144.0) (2022-03-11)


### Features

* or-497 report 'vademecum vlaamse overheid' removed ([ead083e](https://github.com/informatievlaanderen/organisation-registry/commit/ead083e3751aae064bd82fb48259217e18196cbb))

# [1.143.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.142.0...v1.143.0) (2022-03-09)


### Bug Fixes

* or-765 don't use ImmutableArray while we're still building the roles ([f9ef143](https://github.com/informatievlaanderen/organisation-registry/commit/f9ef1430fdbe8c98334c8117b8d45f0cb0ddbf61))
* or-765 make developers setting explicitly nullable ([8d6384d](https://github.com/informatievlaanderen/organisation-registry/commit/8d6384df3fa995d1424587f6318876bbcec84cbf))


### Features

* invalidate cache on organisation tree update ([c643498](https://github.com/informatievlaanderen/organisation-registry/commit/c643498991b89719128e12278d44b0d3b0022992))
* or-765 cache user org information ([6528429](https://github.com/informatievlaanderen/organisation-registry/commit/6528429113497ba575b440832e164df7b83c232d))
* or-765 use ImmutableArray ([7205b0f](https://github.com/informatievlaanderen/organisation-registry/commit/7205b0f84972fc613387dd096b30ceb18711e06f))
* reset user's ui security cache on create daughter ([0c62af6](https://github.com/informatievlaanderen/organisation-registry/commit/0c62af63499de808c1fc6d7537f9444269a29dcc))

# [1.142.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.141.0...v1.142.0) (2022-03-09)


### Features

* or-507 add managed by field in search api ([1657aa6](https://github.com/informatievlaanderen/organisation-registry/commit/1657aa66224bda190aa67b7346ba9a2acaba1fc0))

# [1.141.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.140.3...v1.141.0) (2022-03-08)


### Features

* or-719 enable logging of x-forwarded-for ([691658a](https://github.com/informatievlaanderen/organisation-registry/commit/691658ae53f0e3b91a9292cc4f7da2215e1438ef))
* or-759 added osc and opensearch.net projects ([ea81231](https://github.com/informatievlaanderen/organisation-registry/commit/ea81231b8580d56b33ff470b2c95baa30ed1b5f0))
* or-759 changed all elasticsearch reference to opensearch references ([71f92e3](https://github.com/informatievlaanderen/organisation-registry/commit/71f92e3836d11f19b68efb489deca22e063a74b4))
* or-759 cleanup references ([093d469](https://github.com/informatievlaanderen/organisation-registry/commit/093d469057ddc7f3be4ab708d066b095a8a19d5e))

## [1.140.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.140.2...v1.140.3) (2022-03-07)


### Bug Fixes

* or-764 release from vlimpers in AR state ([1e5f90a](https://github.com/informatievlaanderen/organisation-registry/commit/1e5f90a547a21d8f0afa95cb354385a145a93011))

## [1.140.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.140.1...v1.140.2) (2022-03-03)


### Bug Fixes

* or-678 use formal frwk specific guard ([9f25a7d](https://github.com/informatievlaanderen/organisation-registry/commit/9f25a7d929a8f0b0184d2bb517504cbfa469b989))

## [1.140.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.140.0...v1.140.1) (2022-03-03)


### Bug Fixes

* or-678 add vlimpers explicitly to role guards ([d52d9d7](https://github.com/informatievlaanderen/organisation-registry/commit/d52d9d771d95a8a7d1440661636d59aa664bde7f))
* remove scheduler from deployment scripts ([7d641ba](https://github.com/informatievlaanderen/organisation-registry/commit/7d641ba9a8da0558e837137e10c298aac5171366))

# [1.140.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.139.0...v1.140.0) (2022-03-02)


### Features

* or-735 allow vlimpers to act on terminated vlimpers organisations ([4500134](https://github.com/informatievlaanderen/organisation-registry/commit/450013453ec665adc5da64dd6a37c236911a6ced))
* or-735 unify client-side authorization ([214e6d4](https://github.com/informatievlaanderen/organisation-registry/commit/214e6d41158fb32577b27f3be019f9816fb78be2))

# [1.139.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.138.0...v1.139.0) (2022-03-02)


### Bug Fixes

* or-723 allow tag list to be disabled ([790c836](https://github.com/informatievlaanderen/organisation-registry/commit/790c8361e8f5ffea343e99de34332a77445a0da8))
* or-723 remove listener correctly, remove disabled ([9e60f66](https://github.com/informatievlaanderen/organisation-registry/commit/9e60f66369c000e0b8b336fa65c6e34599d58b40))


### Features

* or-723 rename and change uri for 'limited to vlimpers' ([a15c05a](https://github.com/informatievlaanderen/organisation-registry/commit/a15c05ac2b5dc64238dfa8afb9e88c541bb7b462))
* or-723 split organisation info update into separate cmds ([7128b08](https://github.com/informatievlaanderen/organisation-registry/commit/7128b08b51c29f1b85c2952069cd2d62b0f66e10))

# [1.138.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.137.0...v1.138.0) (2022-03-02)


### Bug Fixes

* or-678 vlimpersbeheerder should not get beheerder role ([eaf7113](https://github.com/informatievlaanderen/organisation-registry/commit/eaf71137a2ef1d937c9b0b9ca29479b3a84dbb77))


### Features

* or-678 add identityserver login for orgaanbeheerder ([4cde5ca](https://github.com/informatievlaanderen/organisation-registry/commit/4cde5ca07b515325d3f9d93c8f70da1be92cbb1b))
* or-678 use more realistic ovo for vlimpers ([0a2cc32](https://github.com/informatievlaanderen/organisation-registry/commit/0a2cc32d9ee801c572fb84dcb3a64a69da8905cd))
* or-740 migration to fix nullable isActive column ([17c1519](https://github.com/informatievlaanderen/organisation-registry/commit/17c151989813bcace6cd36918e9264cf82d5bf84))

# [1.137.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.136.0...v1.137.0) (2022-02-28)


### Features

* or-739 correcte moeders worden getoond in rapporten ([13c9cfe](https://github.com/informatievlaanderen/organisation-registry/commit/13c9cfe0b7f565f1ecc82d82000f550e173743d0))
* or-739 refac: grote file opgesplitst ([c78e01e](https://github.com/informatievlaanderen/organisation-registry/commit/c78e01e834e78a7762c14ae001cd5f60b94eef68))

# [1.136.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.135.0...v1.136.0) (2022-02-24)


### Bug Fixes

* or-725 disallow add label btn when no rights ([95d0b80](https://github.com/informatievlaanderen/organisation-registry/commit/95d0b807b37bfedcaee9f6c7a8568652e595f979))


### Features

* or-726 always enable add key for beheerders ([0de5c9f](https://github.com/informatievlaanderen/organisation-registry/commit/0de5c9ffde59a98ee8301abb7b593e3840cb1c6d))
* or-726 change key policy for beheerders ([b0ce99a](https://github.com/informatievlaanderen/organisation-registry/commit/b0ce99a679dca249375a435e584a0873101ff097))

# [1.135.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.134.1...v1.135.0) (2022-02-23)


### Bug Fixes

* or-725 beheerders can still edit non-vlimpers labels ([1552971](https://github.com/informatievlaanderen/organisation-registry/commit/155297191f983d2019686021187dab27b3e30aab))


### Features

* or-725 exclude vlimpers labels for beheerders ([7ce0185](https://github.com/informatievlaanderen/organisation-registry/commit/7ce018507fbf1ebcfbe0737c6350619428adea6c))
* or-725 make GetSecurityInformation async ([e193497](https://github.com/informatievlaanderen/organisation-registry/commit/e1934972fecd9d62dfa4a103ac9f95b98eaf18f0))

## [1.134.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.134.0...v1.134.1) (2022-02-23)


### Bug Fixes

* or-740 fixed OrganisationCapacity projection ([7906acc](https://github.com/informatievlaanderen/organisation-registry/commit/7906acce2ba8fff62153c310d4612eb78d52deb2))

# [1.134.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.133.0...v1.134.0) (2022-02-22)


### Bug Fixes

* fixed a whole range of issues by replacing dayhaspassed event with a commandscheduler service ([46e3726](https://github.com/informatievlaanderen/organisation-registry/commit/46e3726f78e211b479dd0626df10b2e8cd238fde))


### Features

* or-711 cleanup of some loose ends ([78cf8af](https://github.com/informatievlaanderen/organisation-registry/commit/78cf8af7a0686ae1ba82d028894350686ea0b262))
* or-711 extra testcases + bugfixes ([daab2f3](https://github.com/informatievlaanderen/organisation-registry/commit/daab2f3f8958d3d2c5e5095ad549b59685a4e410))
* or-711 modified sqlservereventreader to ignore dayhaspassed events ([91bec5f](https://github.com/informatievlaanderen/organisation-registry/commit/91bec5f8d47098e9273c3770d413875395391bc2))
* or-711 null forgiving operators removed ([1194648](https://github.com/informatievlaanderen/organisation-registry/commit/11946486c6fe0f48519816f1005e5f1292470406))
* or-711 rename some tests ([9a127b6](https://github.com/informatievlaanderen/organisation-registry/commit/9a127b641a70e7664414ff34aa085569701b37ed))
* or-711 review comments ([8b20fcf](https://github.com/informatievlaanderen/organisation-registry/commit/8b20fcf25941d529a52a761090f11cf13cc2d635))

# [1.133.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.132.0...v1.133.0) (2022-02-17)


### Features

* or-729 use keyPolicy only list editable label types ([bd0cb7d](https://github.com/informatievlaanderen/organisation-registry/commit/bd0cb7d92e66d4cbb1296aec6828c39b4de4e9e4))

# [1.132.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.131.0...v1.132.0) (2022-02-17)


### Features

* or-728 introduce memory cache for underVlimpersMgmt ([5f1b3ce](https://github.com/informatievlaanderen/organisation-registry/commit/5f1b3ce3b54c0faa364780a411fe4aa40dcb2113))
* or-728 use labelPolicy only list editable label types ([03c78d6](https://github.com/informatievlaanderen/organisation-registry/commit/03c78d65bb52ce8b32270fb70a79c251969eb137))
* or-728 use labelPolicy to set isEditable ([22fb809](https://github.com/informatievlaanderen/organisation-registry/commit/22fb8090caecee27702beacd814e79731129f244))

# [1.131.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.130.1...v1.131.0) (2022-02-14)


### Bug Fixes

* or-722 allow vlimpersbeheerders to terminate orgs ([c630076](https://github.com/informatievlaanderen/organisation-registry/commit/c6300765c659f07394b0f2f7fe9e0953e1768857))
* or-724 use vlimpers policy on daughter creation ([dfe1b92](https://github.com/informatievlaanderen/organisation-registry/commit/dfe1b9235346ebd845dec1f0daa0807d8515366f))
* or-728 apply label policy ([3c3bd26](https://github.com/informatievlaanderen/organisation-registry/commit/3c3bd26272e14670e912ef0ab3041aea68272c29))
* or-729 apply key policy ([e1b5aed](https://github.com/informatievlaanderen/organisation-registry/commit/e1b5aed794bbe87d66bb7d3ea50cf54bea0cec3a))
* use correct method ([e25af95](https://github.com/informatievlaanderen/organisation-registry/commit/e25af95debd1502385657194cbd223440f1f3b03))
* use different policy when adding top-level org ([19a5f93](https://github.com/informatievlaanderen/organisation-registry/commit/19a5f935b462bf33f75f10b93b6c5544899a304d))


### Features

* only allow beheerders to update limited info ([3a6c36e](https://github.com/informatievlaanderen/organisation-registry/commit/3a6c36e2edd5314936880291cb20fc351a0f182d))
* use new policy for organisation info ([0e50ac7](https://github.com/informatievlaanderen/organisation-registry/commit/0e50ac76e93cfc60dc2ea0035e5e8a8407cbef19))

## [1.130.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.130.0...v1.130.1) (2022-02-10)


### Bug Fixes

* or-704 make naming consistent, fix edit btn ([879e133](https://github.com/informatievlaanderen/organisation-registry/commit/879e1337ebed21b44fe1f0cc8e90308d4143656b))
* or-717 subscribe to org changed for title ([dc9fc3b](https://github.com/informatievlaanderen/organisation-registry/commit/dc9fc3bb3aa00a43024f8710aff9d00f5839aad3))

# [1.130.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.129.0...v1.130.0) (2022-02-10)


### Bug Fixes

* make auth section nullable and handle it ([097930f](https://github.com/informatievlaanderen/organisation-registry/commit/097930fe10b36a0f1b79e29ce80a7bfedcb6cff1))


### Features

* apply formal framework policy to updates and gets ([aa0fba3](https://github.com/informatievlaanderen/organisation-registry/commit/aa0fba3c787f6481d3435e454e41c383f268c8c0))
* introduce authorization configuration & restructure ([3878084](https://github.com/informatievlaanderen/organisation-registry/commit/38780843bf95b7895372dca8505603599b84ffb6))

# [1.129.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.128.0...v1.129.0) (2022-02-09)


### Features

* or-663 fixed áll unsubscribes (prove me wrong ;-) ) ([6d58789](https://github.com/informatievlaanderen/organisation-registry/commit/6d58789a89d519c498363583021092a9c7ee74ec))

# [1.128.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.127.0...v1.128.0) (2022-02-08)


### Bug Fixes

* partial revert of too early committed code ([ed9f2cc](https://github.com/informatievlaanderen/organisation-registry/commit/ed9f2cce1f86344cad5945bc833b40db3e17d246))
* subscribe and unsubscribe ([958222f](https://github.com/informatievlaanderen/organisation-registry/commit/958222fb5351f7aef5c9a19da0de680074f6df76))


### Features

* remove unnecessary security checks ([97fd69f](https://github.com/informatievlaanderen/organisation-registry/commit/97fd69f6f667ebec8fc164ccd44223404c967a9a))
* rework authorization ([2c672ff](https://github.com/informatievlaanderen/organisation-registry/commit/2c672ffd541d521c8edf92a5658694a96bb1e7bc))
* rework authorization for parents in ui ([7deffd3](https://github.com/informatievlaanderen/organisation-registry/commit/7deffd302b8c1c1e094459e9d43c5e13e6b1584a))
* rework authorization in frontend ([773574b](https://github.com/informatievlaanderen/organisation-registry/commit/773574b443050a4b27881a269e3a92e8b8e394d9))

# [1.127.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.126.0...v1.127.0) (2022-02-07)


### Features

* or-711 implemented pokemon exceptionhandling in inProcessBus ([8f4526a](https://github.com/informatievlaanderen/organisation-registry/commit/8f4526ae3d372aadd3734b868f2e587fbd63f621))

# [1.126.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.125.0...v1.126.0) (2022-02-03)


### Features

* or-291 modification report 'organisaties per toepassingsgebied' (extended csv download) ([b6a34af](https://github.com/informatievlaanderen/organisation-registry/commit/b6a34af52fe54e9b5c3f4b0670ba87077774184c))

# [1.125.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.124.0...v1.125.0) (2022-02-01)


### Features

* counter resets, added meter ([2cab113](https://github.com/informatievlaanderen/organisation-registry/commit/2cab113c3e6eeb8da891f63baa2541685f61f6bb))

# [1.124.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.123.1...v1.124.0) (2022-02-01)


### Features

* or-710 reduce logging ([d76ae9f](https://github.com/informatievlaanderen/organisation-registry/commit/d76ae9f54e8d5b370cfc6e71b2601477448cff30))

## [1.123.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.123.0...v1.123.1) (2022-02-01)


### Bug Fixes

* chain and unsubscribe subscriptions ([44dca68](https://github.com/informatievlaanderen/organisation-registry/commit/44dca689340223a4b1afc0013d4ce23161d5f3e9))
* check vlimpers access in guard ([5efbd7d](https://github.com/informatievlaanderen/organisation-registry/commit/5efbd7df4550aff4c183d7d70e93289a87576630))

# [1.123.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.122.0...v1.123.0) (2022-01-31)


### Features

* add identity server ([9e6e963](https://github.com/informatievlaanderen/organisation-registry/commit/9e6e96311ee8cabc95e5f4a68e3955afda69d973))
* add identity server to compose file ([939a0a1](https://github.com/informatievlaanderen/organisation-registry/commit/939a0a14ed421c541b62d12c5b2d23b2443ae137))
* move oidc settings to appsettings.development.json ([fd28d46](https://github.com/informatievlaanderen/organisation-registry/commit/fd28d46da25ce10bda1882c1f5efdf79911d57b6))

# [1.122.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.121.1...v1.122.0) (2022-01-27)


### Features

* or-706 query to map organisations and niscodes ([3e9a300](https://github.com/informatievlaanderen/organisation-registry/commit/3e9a300e6bced9d05baf3b26c4680cd131f56e77))

## [1.121.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.121.0...v1.121.1) (2022-01-27)


### Bug Fixes

* or-707 es now uses only 1 connection ([64bb7e0](https://github.com/informatievlaanderen/organisation-registry/commit/64bb7e0673bb7a993fca5b45d6cbaf10b2ce27ef))

# [1.121.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.120.1...v1.121.0) (2022-01-25)


### Features

* move to opensearch ([03c392f](https://github.com/informatievlaanderen/organisation-registry/commit/03c392f18151751fc4ac02d97c89d63191c909ea))

## [1.120.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.120.0...v1.120.1) (2022-01-24)


### Bug Fixes

* or-663 unsubscribe from all subscriptions on destroy, hoping that this resolves the issue ([85ff28f](https://github.com/informatievlaanderen/organisation-registry/commit/85ff28fc0b84955f8aff0d9878ee4780b8027b5f))

# [1.120.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.119.0...v1.120.0) (2022-01-21)


### Features

* or-699 origanisatie zoeken op ovo-code ([7970a33](https://github.com/informatievlaanderen/organisation-registry/commit/7970a331d57d3711a967557b2938474d6534270e))
* refactoring of the remaining exceptions ([783c453](https://github.com/informatievlaanderen/organisation-registry/commit/783c453f25ace050d242d2aed39a003c1e0e0618))

# [1.119.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.118.0...v1.119.0) (2022-01-21)


### Features

* refactoring exceptions - body ([b394aa5](https://github.com/informatievlaanderen/organisation-registry/commit/b394aa50e138a7b71e7bf45f3f951dc93bced8a0))

# [1.118.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.117.1...v1.118.0) (2022-01-20)


### Features

* revisited refactoring of exceptions for organisations ([27a6ec6](https://github.com/informatievlaanderen/organisation-registry/commit/27a6ec6d896f5e6c1d6187f0cb8c83c3917a21a5))

## [1.117.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.117.0...v1.117.1) (2022-01-20)

# [1.117.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.116.0...v1.117.0) (2022-01-20)


### Features

* don't allow vlimpers and non-vlimpers in a parental relationship ([b92325b](https://github.com/informatievlaanderen/organisation-registry/commit/b92325bc5e12cefcb0c07cd939fbc52f67ef678b))

# [1.116.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.115.0...v1.116.0) (2022-01-20)


### Features

* 685 bij koppelen parent entiteit ook ovo-code tonen ([b0adc54](https://github.com/informatievlaanderen/organisation-registry/commit/b0adc54fde0deea500b191bc62baa167f4483964))

# [1.115.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.114.0...v1.115.0) (2022-01-20)


### Features

* 695 add version to list of events ([6943b1d](https://github.com/informatievlaanderen/organisation-registry/commit/6943b1d30df92a99f76bec19711e4d10a46f5564))

# [1.114.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.113.0...v1.114.0) (2022-01-19)


### Features

* properly unsubcribe from observable ([0976862](https://github.com/informatievlaanderen/organisation-registry/commit/0976862430954f6684466f6cfd3bace7820284af))

# [1.113.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.112.3...v1.113.0) (2022-01-19)


### Bug Fixes

* check vlimpers auth when adding org as parent ([32aab9e](https://github.com/informatievlaanderen/organisation-registry/commit/32aab9eefd464083657d38edef3789ffcfce90f9))


### Features

* filter events on aggregateid ([7da572d](https://github.com/informatievlaanderen/organisation-registry/commit/7da572d2eb917299dbcda682f7adb979262525ee))

## [1.112.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.112.2...v1.112.3) (2022-01-19)


### Bug Fixes

* only limit formal (short) name labels for non-vlimpers users ([c7f7538](https://github.com/informatievlaanderen/organisation-registry/commit/c7f7538aec602ae78230d87d0590a677faa39777))

## [1.112.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.112.1...v1.112.2) (2022-01-19)


### Bug Fixes

* **ui:** organisationRegistryBeheerders are not limited by Vlimpers ([a4a4a64](https://github.com/informatievlaanderen/organisation-registry/commit/a4a4a64ef4706f746d47b8e33a7e61429d9ae44c))

## [1.112.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.112.0...v1.112.1) (2022-01-18)


### Bug Fixes

* try different jira key ([9fdba01](https://github.com/informatievlaanderen/organisation-registry/commit/9fdba0149fbfcd15428ba84572036683d5001351))

# [1.112.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.111.2...v1.112.0) (2022-01-17)


### Bug Fixes

* parse article from string ([877b759](https://github.com/informatievlaanderen/organisation-registry/commit/877b7593d86cffa833cd5f771468c1fc2b7425c6))
* remove unused package ([bc15eab](https://github.com/informatievlaanderen/organisation-registry/commit/bc15eab23247a86d2b62f1fcbce9e3ead490aeb8))


### Features

* allow organisation to be placed under vlimpers management ([625f64c](https://github.com/informatievlaanderen/organisation-registry/commit/625f64c679cd455b060e94b4fd03dd20364f9017))
* apply OrganisationxxxUpdated events ([a90370f](https://github.com/informatievlaanderen/organisation-registry/commit/a90370fc8e11eefdce65464e0eafd10119012226))
* don't show edit btns when limited by Vlimpers ([7ff220b](https://github.com/informatievlaanderen/organisation-registry/commit/7ff220b5ce61139c5412915b577b1252681a474b))
* introduce UpdateOrganisationInfoNotLimitedByVlimpers ([ef40ffa](https://github.com/informatievlaanderen/organisation-registry/commit/ef40ffa5944b7c276abdb31e2fd6d1d17c1faf79))
* only vlimpersbeheerders can manage certain key and label types ([d426870](https://github.com/informatievlaanderen/organisation-registry/commit/d426870567883af99864cf76ebdc27affce0bfcb))
* place daughters under vlimpers management ([56c5454](https://github.com/informatievlaanderen/organisation-registry/commit/56c5454adcaabacd3ed33cc9865db0180e224072))
* show vlimpersBeheerder claim in ui ([cb623d8](https://github.com/informatievlaanderen/organisation-registry/commit/cb623d83ac962bc3b197ff78d9f3c17df6aacb8a))
* split OrganisationInfoUpdated ([61116ca](https://github.com/informatievlaanderen/organisation-registry/commit/61116ca037868663b5b63961995716afd8971b9f))
* split up VlaanderenBeNotifier ([933c49f](https://github.com/informatievlaanderen/organisation-registry/commit/933c49ff9130e49d7628e4c06dbc189e94380485))
* throw if unauthorized for vlimpers ([bc26cb8](https://github.com/informatievlaanderen/organisation-registry/commit/bc26cb8ea8caa6adc5744e26e43475fce89f9333))

## [1.111.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.111.1...v1.111.2) (2022-01-03)


### Bug Fixes

* allow orafin role to edit orafin keys ([5a20b7f](https://github.com/informatievlaanderen/organisation-registry/commit/5a20b7fc760c985c09f11ef14173216320091ffc))

## [1.111.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.111.0...v1.111.1) (2021-12-31)


### Bug Fixes

* keep td but hide pencil ([79da028](https://github.com/informatievlaanderen/organisation-registry/commit/79da0282ac11d1faeb81ed1c02034293f060b527))

# [1.111.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.110.1...v1.111.0) (2021-12-30)


### Features

* don't show edit btn when user can't use key type ([f2934f8](https://github.com/informatievlaanderen/organisation-registry/commit/f2934f8c56e5c81f0785c844a56623dbf0db6e96))

## [1.110.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.110.0...v1.110.1) (2021-12-29)


### Bug Fixes

* prevent user from updating orafin key ([4c972d6](https://github.com/informatievlaanderen/organisation-registry/commit/4c972d6874adbda431df36f8d4a2e8a4e82e21c4))
* use IUser for CanUseKeyType ([b05b306](https://github.com/informatievlaanderen/organisation-registry/commit/b05b3061f483264fea2e4231018efb2b629d08aa))

# [1.110.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.109.1...v1.110.0) (2021-12-29)


### Features

* limit usage of orafin key type to orafin ([ea65640](https://github.com/informatievlaanderen/organisation-registry/commit/ea65640ee7b6363e7239b98a1b6cd62c836c0330))
* only return allowed key types ([b462edc](https://github.com/informatievlaanderen/organisation-registry/commit/b462edc1a605595630fe77fb12c6c906a11b040a))

## [1.109.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.109.0...v1.109.1) (2021-12-06)


### Bug Fixes

* keep uri field consistent between create/update ([103d637](https://github.com/informatievlaanderen/organisation-registry/commit/103d637517ce2e7a7b9dd79ce40d17325f188797))
* remove unnecessary cols ([744e350](https://github.com/informatievlaanderen/organisation-registry/commit/744e350d0a0c2e7936e2a541a5aa3bdcce3e2561))
* translations ([4bea0a4](https://github.com/informatievlaanderen/organisation-registry/commit/4bea0a4b809ef908867d54e636b6da44a803a014))
* update name on org regulation updated ([eb6fb3c](https://github.com/informatievlaanderen/organisation-registry/commit/eb6fb3c4ad1c59ddfa65cd9330ffc2d145ec8ce3))

# [1.109.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.108.0...v1.109.0) (2021-11-26)


### Bug Fixes

* update validity on body seat updated ([e05d8f3](https://github.com/informatievlaanderen/organisation-registry/commit/e05d8f398c52f299b98436cd75601ff7d5128adc))


### Features

* only admins can manage regulations ([f5a9602](https://github.com/informatievlaanderen/organisation-registry/commit/f5a960247a25047c5e0aa9b08bd02222cdae0c7c))

# [1.108.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.107.0...v1.108.0) (2021-11-19)


### Features

* add managing regulation sub themas, use in org regulations ([f84e295](https://github.com/informatievlaanderen/organisation-registry/commit/f84e2954a520195cd594d7bafaa591815dc54344))
* add name; rename props ([7253324](https://github.com/informatievlaanderen/organisation-registry/commit/72533248e5137512ed65cd486a7bb4a0b282d09f))
* allow updating regulations ([04fef49](https://github.com/informatievlaanderen/organisation-registry/commit/04fef49ea1650a1fb0a5a285bb2062e484623114))
* ask confirmation to show md example ([e7177a2](https://github.com/informatievlaanderen/organisation-registry/commit/e7177a27635ac310d6626f2560ebaef932a93c4b))
* don't convert description to keep newlines ([6400281](https://github.com/informatievlaanderen/organisation-registry/commit/640028172c71f9cfab8ab3d9dfd3d71bc4186af6))
* handle OrganisationRegulationAdded in ES projections ([7335ad1](https://github.com/informatievlaanderen/organisation-registry/commit/7335ad14b2420104774a3c06fa485e524fb68470))
* rename 'regelgevingen' ([45fa5f0](https://github.com/informatievlaanderen/organisation-registry/commit/45fa5f07daceec7db39e974c12175e8e226b9acf))
* rename regulation type to regulation theme ([ff24a3e](https://github.com/informatievlaanderen/organisation-registry/commit/ff24a3e68b8a6643436c6929936957b4ea918d79))
* render markdown preview for description ([c558c18](https://github.com/informatievlaanderen/organisation-registry/commit/c558c18ad55880f8e61701594fadd09efda5c409))
* save rendered html to db ([86c8798](https://github.com/informatievlaanderen/organisation-registry/commit/86c879899213de18822d2147c68d6950cc75ca87))

# [1.107.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.106.0...v1.107.0) (2021-11-03)


### Features

* support providing key type ([524b27b](https://github.com/informatievlaanderen/organisation-registry/commit/524b27bb08e5ea4193b9bec3796b9cd6648a84d0))


### Reverts

* Revert "feat: no longer use base64 for certs" ([d836728](https://github.com/informatievlaanderen/organisation-registry/commit/d8367281b2af8c862c275f7ed300712cb9972b32))

# [1.106.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.105.0...v1.106.0) (2021-11-02)


### Features

* no longer use base64 for certs ([a1aef23](https://github.com/informatievlaanderen/organisation-registry/commit/a1aef23a3b475213a7cbb0461a7b97535afd3f4a))

# [1.105.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.104.0...v1.105.0) (2021-10-25)


### Features

* use elastic bus for individual rebuild runner ([defd7c5](https://github.com/informatievlaanderen/organisation-registry/commit/defd7c544a3b856f3379ffe558950a0a90b9c8fb))

# [1.104.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.103.5...v1.104.0) (2021-10-20)


### Features

* allow jwt timeout to be increased through config ([728d642](https://github.com/informatievlaanderen/organisation-registry/commit/728d642f34f289cf260ae5483905038b06b33241))

## [1.103.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.103.4...v1.103.5) (2021-10-15)


### Bug Fixes

* remove remaining datacontract attrs ([c429f25](https://github.com/informatievlaanderen/organisation-registry/commit/c429f25ef6793991f120dbb6bba37634fa73764c))

## [1.103.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.103.3...v1.103.4) (2021-10-15)


### Bug Fixes

* use correct date ([2d68bc6](https://github.com/informatievlaanderen/organisation-registry/commit/2d68bc6ae451593a5ee8f621a1f22c9022393edb))

## [1.103.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.103.2...v1.103.3) (2021-10-14)


### Bug Fixes

* make sure to detect prd ([4ad48d2](https://github.com/informatievlaanderen/organisation-registry/commit/4ad48d21d6ad69b3bbd90b36905d83e8e3760e29))

## [1.103.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.103.1...v1.103.2) (2021-10-14)


### Bug Fixes

* listen to relevant events for body organisation ([80a26d3](https://github.com/informatievlaanderen/organisation-registry/commit/80a26d3f43f4a46e15abd34620fea3b18d4782cf))
* use correct schema when rebuilding ([2e797bf](https://github.com/informatievlaanderen/organisation-registry/commit/2e797bf32bfe179c01982866c43732f966bff8aa))


### Reverts

* Revert "fix: clear and assign body organisations" ([f176074](https://github.com/informatievlaanderen/organisation-registry/commit/f1760747eaa7512942d9ad190373fc05a1473da1))

## [1.103.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.103.0...v1.103.1) (2021-10-12)


### Bug Fixes

* clear and assign body organisations ([bd74c2b](https://github.com/informatievlaanderen/organisation-registry/commit/bd74c2b37f50bbea994b3dffbb8b0cfc3abb7940))

# [1.103.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.102.0...v1.103.0) (2021-10-11)


### Features

* add user info to body notification mails ([7e10917](https://github.com/informatievlaanderen/organisation-registry/commit/7e10917025de901287b821ec4ee7718a67b89e34))

# [1.102.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.101.0...v1.102.0) (2021-10-10)


### Bug Fixes

* remove datacontract ([a65df7f](https://github.com/informatievlaanderen/organisation-registry/commit/a65df7f9993714455bffe0b9b5ccc04ab3eeea5c))


### Features

* add first draft of search docs ([6a293fc](https://github.com/informatievlaanderen/organisation-registry/commit/6a293fc9546c1957c5436006f8aa2d59bb245c8b))

# [1.101.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.100.0...v1.101.0) (2021-10-07)


### Bug Fixes

* remove datacontracts attribute ([fd0f1fe](https://github.com/informatievlaanderen/organisation-registry/commit/fd0f1fe32d91d5290d8e09e65781d1f3cf263612))


### Features

* improve swagger docs ([f629997](https://github.com/informatievlaanderen/organisation-registry/commit/f629997e220f4006df04fa5c166542b3da284068))
* make edit api require authorization ([8726659](https://github.com/informatievlaanderen/organisation-registry/commit/872665915bc672fc40cacd05c3d4b0a2966f44a3))
* upgrade build pipeline ([19add00](https://github.com/informatievlaanderen/organisation-registry/commit/19add0005a229deefc7f7581f7cb3ff22dfdbc26))

# [1.100.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.99.0...v1.100.0) (2021-10-05)


### Features

* make swagger docs work again ([78028a3](https://github.com/informatievlaanderen/organisation-registry/commit/78028a391acf26bbb69dbd655fa9cda90b496c69))

# [1.99.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.98.0...v1.99.0) (2021-10-04)


### Features

* allow machine-to-machine auth ([e21c859](https://github.com/informatievlaanderen/organisation-registry/commit/e21c859d97543f5893ea9c36fbfa7e64909f82de))

# [1.98.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.97.2...v1.98.0) (2021-10-04)


### Features

* check if user is allowed to edit key type ([60ddb70](https://github.com/informatievlaanderen/organisation-registry/commit/60ddb7024c09e89da71532df79da368a1e0e9cdf))
* introduce edit api for organisation keys ([4f6d234](https://github.com/informatievlaanderen/organisation-registry/commit/4f6d234fea6da6b579668533d21aeedb54c5762f))

## [1.97.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.97.1...v1.97.2) (2021-09-27)


### Bug Fixes

* temp disable pushing rebuilder to ecr ([015dd69](https://github.com/informatievlaanderen/organisation-registry/commit/015dd69a717202a785c77dacad80ffd0d9e56afc))

## [1.97.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.97.0...v1.97.1) (2021-09-27)


### Bug Fixes

* use bulk index for large nr of docs ([58fa750](https://github.com/informatievlaanderen/organisation-registry/commit/58fa7501cbb948c7650dd1ec8eb83a0789eaba50))

# [1.97.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.96.2...v1.97.0) (2021-09-23)


### Features

* push rebuilder to staging ecr ([383b03f](https://github.com/informatievlaanderen/organisation-registry/commit/383b03f54de8989f6f9af18ab903d5dbc831c131))

## [1.96.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.96.1...v1.96.2) (2021-09-23)


### Bug Fixes

* pass connection string ([9ca6202](https://github.com/informatievlaanderen/organisation-registry/commit/9ca620272689ad6acd11161a7f1a93c3e9600b9f))

## [1.96.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.96.0...v1.96.1) (2021-09-23)


### Bug Fixes

* ensure schema ([65e2610](https://github.com/informatievlaanderen/organisation-registry/commit/65e26104b2c90d2b968a0c815127b08efbea61ca))

# [1.96.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.95.3...v1.96.0) (2021-09-23)


### Bug Fixes

* ensure migrations history moved before migrating ([0c5b12c](https://github.com/informatievlaanderen/organisation-registry/commit/0c5b12c9f47504dee402c20f0d05d462d2551885))
* invocation of verify ([b977951](https://github.com/informatievlaanderen/organisation-registry/commit/b977951110a9f9235784f69196062f0e76032c47))


### Features

* add rebuilder project ([bcb9891](https://github.com/informatievlaanderen/organisation-registry/commit/bcb9891df9bc82f41300227f9db00889a4082d59))


### Reverts

* Revert "fix: revert moving to separate schemas for now" ([713a26e](https://github.com/informatievlaanderen/organisation-registry/commit/713a26ee4d5f28bf4d91e9ea2a7586bc2f5ad9c4))

## [1.95.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.95.2...v1.95.3) (2021-09-22)


### Bug Fixes

* choose schema for migrations ([a34365c](https://github.com/informatievlaanderen/organisation-registry/commit/a34365c287b375535dc12af7b5e83e989f91b707))
* revert moving to separate schemas for now ([53d233d](https://github.com/informatievlaanderen/organisation-registry/commit/53d233d1e94a5ab3105ae3c0eac76c94980f5070))

## [1.95.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.95.1...v1.95.2) (2021-09-22)


### Bug Fixes

* only output specific output ([1051780](https://github.com/informatievlaanderen/organisation-registry/commit/1051780856351fc57e1a4ffa2cb3c4b21614abca))

## [1.95.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.95.0...v1.95.1) (2021-09-22)


### Bug Fixes

* test with static string ([94940da](https://github.com/informatievlaanderen/organisation-registry/commit/94940dab0d77e20f4f2265359c85806697053580))

# [1.95.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.13...v1.95.0) (2021-09-22)


### Bug Fixes

* explicitly pass optional arguments in expression ([11805d7](https://github.com/informatievlaanderen/organisation-registry/commit/11805d7916b0c2f995430093a2a382d347ff9523))
* invocation of verify ([f69faf1](https://github.com/informatievlaanderen/organisation-registry/commit/f69faf105c65511b603c72b0e34fc0e797f2a2da))
* try toJson needs ([132e54a](https://github.com/informatievlaanderen/organisation-registry/commit/132e54a9e5c431c5d79d2d934f3c179cf4f4b1be))
* use correct date to compare with ([1ef9c85](https://github.com/informatievlaanderen/organisation-registry/commit/1ef9c850552e928986687cf66cee9a9a7096acbb))


### Features

* move tables into more specific schemas ([f06757f](https://github.com/informatievlaanderen/organisation-registry/commit/f06757f2685d86776af2f9cefbe5f7e101a19646))

## [1.94.13](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.12...v1.94.13) (2021-09-22)


### Bug Fixes

* debug passing outputs ([b90d8a4](https://github.com/informatievlaanderen/organisation-registry/commit/b90d8a4af1ec19839ac6623f8552d0dbcb1e553a))

## [1.94.12](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.11...v1.94.12) (2021-09-22)


### Bug Fixes

* try passing info between jobs ([bb78411](https://github.com/informatievlaanderen/organisation-registry/commit/bb78411400a5bfdd6a08aa631ea34087c75be777))

## [1.94.11](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.10...v1.94.11) (2021-09-21)


### Bug Fixes

* bad substitution ([cbbb69b](https://github.com/informatievlaanderen/organisation-registry/commit/cbbb69bb391afc5c5de990d37353c94acbfd9e0f))
* bad substitution ([168b99a](https://github.com/informatievlaanderen/organisation-registry/commit/168b99a88f25259acac77401ef6e4df7c379993e))
* repo name ([fa48c25](https://github.com/informatievlaanderen/organisation-registry/commit/fa48c252534ff89557a3079baeed1f32f55ddef7))
* try latest-release ([b9445c1](https://github.com/informatievlaanderen/organisation-registry/commit/b9445c1434b128ba35edc1c3a3cb28988993f121))

## [1.94.10](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.9...v1.94.10) (2021-09-21)


### Bug Fixes

* try dependent workflow & debug workflow_run ([e268bf5](https://github.com/informatievlaanderen/organisation-registry/commit/e268bf50073612ec0940f9da8015bf3f6c00ef19))

## [1.94.9](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.8...v1.94.9) (2021-09-21)


### Bug Fixes

* try workflow_run ([e0925ec](https://github.com/informatievlaanderen/organisation-registry/commit/e0925ec9e097c56aeca596ee8dc57c4219ac0bb6))

## [1.94.8](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.7...v1.94.8) (2021-09-20)


### Bug Fixes

* use correct name ([243c147](https://github.com/informatievlaanderen/organisation-registry/commit/243c147611f325218b787419664d7fa47d802847))

## [1.94.7](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.6...v1.94.7) (2021-09-20)


### Bug Fixes

* set output ([05501af](https://github.com/informatievlaanderen/organisation-registry/commit/05501afe4a5a55caade4336378736cd5340874e9))

## [1.94.6](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.5...v1.94.6) (2021-09-20)


### Bug Fixes

* use bash ([516755e](https://github.com/informatievlaanderen/organisation-registry/commit/516755e64110b4af28e46847d751008826a44402))

## [1.94.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.4...v1.94.5) (2021-09-20)


### Bug Fixes

* pass env vars explicitly ([1f65519](https://github.com/informatievlaanderen/organisation-registry/commit/1f65519b927aaac26cad4130b4716dd70de31a80))

## [1.94.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.3...v1.94.4) (2021-09-20)


### Bug Fixes

* use different syntax for GITHUB_REF ([43339a3](https://github.com/informatievlaanderen/organisation-registry/commit/43339a39a06f581c71d20827908ca8e1b8726970))

## [1.94.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.2...v1.94.3) (2021-09-17)


### Bug Fixes

* use gezondheidenzorg ([04e44aa](https://github.com/informatievlaanderen/organisation-registry/commit/04e44aa7983456617f8ab94b7dfc8c004d212801))

## [1.94.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.1...v1.94.2) (2021-09-08)


### Bug Fixes

* use personal access token ([19e3dfc](https://github.com/informatievlaanderen/organisation-registry/commit/19e3dfcd1642453f83d48529cc05e491f96047f2))

## [1.94.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.94.0...v1.94.1) (2021-09-08)

# [1.94.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.93.0...v1.94.0) (2021-09-08)


### Bug Fixes

* use correct name for gezondheidenzorg ([f8cfca2](https://github.com/informatievlaanderen/organisation-registry/commit/f8cfca2e18df791c85bf8fc5e8c0b98e09880f04))


### Features

* add github action to deploy to staging ([01fe5bc](https://github.com/informatievlaanderen/organisation-registry/commit/01fe5bc66b28fb3729b6c0aae105fe4778d26209))

# [1.93.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.92.0...v1.93.0) (2021-09-07)


### Features

* show user a warning if on dev/staging ([ee70bed](https://github.com/informatievlaanderen/organisation-registry/commit/ee70bedf6fb4aca5638439deea6f61e1971618cb))

# [1.92.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.91.1...v1.92.0) (2021-09-07)


### Features

* parents are no longer terminated ([c9da676](https://github.com/informatievlaanderen/organisation-registry/commit/c9da676cddca92bd6f2afce776abf3d6861bcbda))

## [1.91.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.91.0...v1.91.1) (2021-08-30)


### Bug Fixes

* make operational validity optional in es doc ([524aa92](https://github.com/informatievlaanderen/organisation-registry/commit/524aa922f4bc7a98a575c76b34f8ba62d148ec0b))

# [1.91.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.90.0...v1.91.0) (2021-08-17)


### Features

* send mail when balanced participation changes ([8f52b2d](https://github.com/informatievlaanderen/organisation-registry/commit/8f52b2d49dfe44382ce06607ba69b487f513ff24))

# [1.90.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.89.0...v1.90.0) (2021-08-17)


### Features

* end operational validity on organisation termination ([061eea8](https://github.com/informatievlaanderen/organisation-registry/commit/061eea82bd1c4768f38f24ade0c8196a084a6c10))

# [1.89.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.88.0...v1.89.0) (2021-08-17)


### Bug Fixes

* make sure organisations are distinct ([eded4c9](https://github.com/informatievlaanderen/organisation-registry/commit/eded4c94af810851c5d261f0f755e7193240117a))


### Features

* add article to organisation ([135f36c](https://github.com/informatievlaanderen/organisation-registry/commit/135f36c12f9e0203cc8d7db1756698a5b0196125))
* add formal validity and operational validity ([e658911](https://github.com/informatievlaanderen/organisation-registry/commit/e6589115bc688ec9f451815c46d9d201ac93d05a))
* rename validity to formal validity (ui only) ([38b6c1c](https://github.com/informatievlaanderen/organisation-registry/commit/38b6c1c4723881416683bb64d73593825017590a))

# [1.88.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.87.3...v1.88.0) (2021-08-11)


### Bug Fixes

* allow AutomatedTasks to change orgs even when terminated ([960c31b](https://github.com/informatievlaanderen/organisation-registry/commit/960c31ba600714a40f8755bad8ca1471d9a3664e))
* pass user i/o relying on ambient context ([733e5fe](https://github.com/informatievlaanderen/organisation-registry/commit/733e5fe96bd493cb4a27f614cb19d5e68122eea1))


### Features

* allow passing user explicitly to store ([5100e3f](https://github.com/informatievlaanderen/organisation-registry/commit/5100e3fb0eca3a7de23cd5dae3dd743f11aa3a98))
* require User to be passed to Session on commit ([a1b87e0](https://github.com/informatievlaanderen/organisation-registry/commit/a1b87e0c8778dec08efc9cf8f4d42e2be987d4f1))
* track IsActive in OrganisationCapacityListItemView ([df09b0f](https://github.com/informatievlaanderen/organisation-registry/commit/df09b0fae97a1f515ebb406fda2db57a38ee6d0a))

## [1.87.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.87.2...v1.87.3) (2021-07-26)


### Bug Fixes

* rename feature toggle ([1f90fd8](https://github.com/informatievlaanderen/organisation-registry/commit/1f90fd8daec6d2b082649f2d66d9d0fb436c66d7))
* typo ([705d508](https://github.com/informatievlaanderen/organisation-registry/commit/705d5085c290b2031bf53e7746eedd47f7b684bd))

## [1.87.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.87.1...v1.87.2) (2021-07-23)


### Bug Fixes

* use more findasync io single to lookup in local ([6b86e29](https://github.com/informatievlaanderen/organisation-registry/commit/6b86e29bd534b4d9f6854f259705c35dc4a15e66))

## [1.87.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.87.0...v1.87.1) (2021-07-23)


### Bug Fixes

* use findasync io single to lookup in local ([80037c3](https://github.com/informatievlaanderen/organisation-registry/commit/80037c359aa4cad8a3d762ea3009fdc5ea794134))

# [1.87.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.86.1...v1.87.0) (2021-07-22)


### Bug Fixes

* typo ([4f3fdf5](https://github.com/informatievlaanderen/organisation-registry/commit/4f3fdf546a76892ce59399581295992788db4670))


### Features

* add feature flag for regulations ([53d8809](https://github.com/informatievlaanderen/organisation-registry/commit/53d88093149089cd5258d0f906ee3e4a0ff0294a))

## [1.86.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.86.0...v1.86.1) (2021-07-22)


### Bug Fixes

* use findasync io single to lookup in local ([f7154bb](https://github.com/informatievlaanderen/organisation-registry/commit/f7154bb07ad3d2e9f63e79b5c1780494483f44e7))

# [1.86.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.85.2...v1.86.0) (2021-07-02)


### Features

* add regulation and regulation types ([8e686a6](https://github.com/informatievlaanderen/organisation-registry/commit/8e686a67e601c7ae5be8a06bf041f17729b00a92))

## [1.85.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.85.1...v1.85.2) (2021-06-08)


### Bug Fixes

* check existing organisationperbody ([3d9f0d1](https://github.com/informatievlaanderen/organisation-registry/commit/3d9f0d10d8e9a5c1919646f68e783f453e8969c5))

## [1.85.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.85.0...v1.85.1) (2021-06-08)


### Bug Fixes

* don't log incorrect number of batches ([d397134](https://github.com/informatievlaanderen/organisation-registry/commit/d397134625b5a1aba59862d07bb0beb9f493d063))
* handle BodySeatUpdated ([ba7a2be](https://github.com/informatievlaanderen/organisation-registry/commit/ba7a2be0f1d7b23f94fd5c3b06afa5f4b904e293))
* update cache on BodySeatUpdated ([e281700](https://github.com/informatievlaanderen/organisation-registry/commit/e281700906734161130d712c4ed20a7f96e8c99c))

# [1.85.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.84.1...v1.85.0) (2021-06-04)


### Features

* don't log updates to the projection state ([f2dc4b5](https://github.com/informatievlaanderen/organisation-registry/commit/f2dc4b59b4f3b981e6a272ec913fa10543862e4d))
* separate document creation from changes ([412eef9](https://github.com/informatievlaanderen/organisation-registry/commit/412eef9c1f91ff0a56cb62b6d8193a822d78566a))

## [1.84.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.84.0...v1.84.1) (2021-06-03)


### Bug Fixes

* use person id i/o body id for person doc ([4dd32e3](https://github.com/informatievlaanderen/organisation-registry/commit/4dd32e3918be050ccb8d771c298abf9e76e4ca93))

# [1.84.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.83.0...v1.84.0) (2021-06-03)


### Bug Fixes

* move to 5.0.6 ([1746140](https://github.com/informatievlaanderen/organisation-registry/commit/17461402b2a663338d41a5641f60f52e8729a808))
* register missing problem details helper ([540ee30](https://github.com/informatievlaanderen/organisation-registry/commit/540ee30a10045ac4e308213e05922263f864fe95))
* update seat cache for body mandates ([cbef748](https://github.com/informatievlaanderen/organisation-registry/commit/cbef748dcfe6be097924bd6253fd0a0226a80872))


### Features

* add body seat type name to body report ([e68f48e](https://github.com/informatievlaanderen/organisation-registry/commit/e68f48e03180cbe5859b00d8e57bf5351ae0944d))
* extract scroll to separate method ([ddd9efd](https://github.com/informatievlaanderen/organisation-registry/commit/ddd9efd968cf1d6baed5bc79c01f00b13bdb4cfe))

# [1.83.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.82.0...v1.83.0) (2021-05-27)


### Features

* add seat type name to delegations ([530564b](https://github.com/informatievlaanderen/organisation-registry/commit/530564b232a94bdc33a165b5135048356a341174))

# [1.82.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.81.4...v1.82.0) (2021-05-27)


### Features

* log event number with exception ([16074f2](https://github.com/informatievlaanderen/organisation-registry/commit/16074f298642196c2b9ffc64d4bb0e0290c147fb))

## [1.81.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.81.3...v1.81.4) (2021-05-27)


### Bug Fixes

* only update projection state after applying mass change ([6c8b3d6](https://github.com/informatievlaanderen/organisation-registry/commit/6c8b3d64567f373442bc384e2bd5e6d49004642f))

## [1.81.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.81.2...v1.81.3) (2021-05-27)


### Bug Fixes

* throw from inside async closure ([6c06643](https://github.com/informatievlaanderen/organisation-registry/commit/6c06643afd6ba805c387a6d29cae91b1a1a279ac))

## [1.81.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.81.1...v1.81.2) (2021-05-27)


### Bug Fixes

* use correct handler for ProjectionFullName ([7ebba2f](https://github.com/informatievlaanderen/organisation-registry/commit/7ebba2fddf96ee1806aeec9ce9af39a66e94a14f))

## [1.81.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.81.0...v1.81.1) (2021-05-26)


### Bug Fixes

* update projection state in batch ([24c4ba6](https://github.com/informatievlaanderen/organisation-registry/commit/24c4ba63acf2e78cf5d8efc13340e6cc09b65ab3))

# [1.81.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.80.0...v1.81.0) (2021-05-26)


### Features

* add kbo raw controller for debugging purposes ([8bc3c81](https://github.com/informatievlaanderen/organisation-registry/commit/8bc3c8102e7b9436cb55611ea3da086d027e03a7))
* update projection state immediately after flushing to ES ([77e57c4](https://github.com/informatievlaanderen/organisation-registry/commit/77e57c4e4a565c846932418229e4447c2d314d69))

# [1.80.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.79.1...v1.80.0) (2021-05-26)


### Features

* unify runners to use slow approach to rebuilding ([0287f23](https://github.com/informatievlaanderen/organisation-registry/commit/0287f230e439c7383c02ea8a0c373282a6fd0a0a))

## [1.79.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.79.0...v1.79.1) (2021-05-20)


### Bug Fixes

* use db for config ([789aa62](https://github.com/informatievlaanderen/organisation-registry/commit/789aa62ae75a547b4030925f824e4ab95c8e732b))

# [1.79.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.78.0...v1.79.0) (2021-05-20)


### Bug Fixes

* don't prepare index in ctor ([86c273e](https://github.com/informatievlaanderen/organisation-registry/commit/86c273ee42b2eb97a0c29aebe376757d9ad1d3d8))


### Features

* use async overloads wherever possible ([f3a1620](https://github.com/informatievlaanderen/organisation-registry/commit/f3a1620f3cbf1d3992ba609ec1e8fd1361252a9b))
* use batching for es people and orgs handlers ([632a357](https://github.com/informatievlaanderen/organisation-registry/commit/632a357671d35d55d4025cfa127fcd1fdf1f7375))

# [1.78.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.77.0...v1.78.0) (2021-05-10)


### Bug Fixes

* add default metrics to test ([0ccd434](https://github.com/informatievlaanderen/organisation-registry/commit/0ccd434ddde42d662603c6779f4d273161b9ea0f))
* remove unnecessary index refreshes ([96274ef](https://github.com/informatievlaanderen/organisation-registry/commit/96274ef201a8202d2d04d74e8cd418e8c622890f))


### Features

* introduce simple metrics ([967b3cd](https://github.com/informatievlaanderen/organisation-registry/commit/967b3cd3d5f66de9fb85846c70923763f6ac552b))

# [1.77.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.76.0...v1.77.0) (2021-05-10)


### Features

* introduce batching for ES projections ([c2ac169](https://github.com/informatievlaanderen/organisation-registry/commit/c2ac16979931d5cd9a47d9f337aefd8c77198dd6))
* update es version in local docker env ([e7f0054](https://github.com/informatievlaanderen/organisation-registry/commit/e7f0054f9307383620546147c106300579e7421b))

# [1.76.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.75.0...v1.76.0) (2021-05-05)


### Features

* temporarily refresh indices ([2084fbf](https://github.com/informatievlaanderen/organisation-registry/commit/2084fbfeb84bd04912756f29a213b1f9496d296e))

# [1.75.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.74.0...v1.75.0) (2021-05-03)


### Bug Fixes

* use correct cache ([30b155f](https://github.com/informatievlaanderen/organisation-registry/commit/30b155f6293c354896b9b280f9609c8c1e7204da))


### Features

* don't use memory caches for ES ([669c464](https://github.com/informatievlaanderen/organisation-registry/commit/669c464eeed3097941adb5f27f4651ddfcbc1747))

# [1.74.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.73.2...v1.74.0) (2021-04-28)


### Features

* add seat type name to body mandate view ([bd902e8](https://github.com/informatievlaanderen/organisation-registry/commit/bd902e80dba86c8ed3053db243e58393f34df49e))

## [1.73.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.73.1...v1.73.2) (2021-04-26)


### Bug Fixes

* use correct capitalization ([13d76dd](https://github.com/informatievlaanderen/organisation-registry/commit/13d76dd8f4dcbbcbf9dc2cdb9a85482c2a2586c4))

## [1.73.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.73.0...v1.73.1) (2021-04-26)


### Bug Fixes

* allow sorting participation summary ([a6c09a8](https://github.com/informatievlaanderen/organisation-registry/commit/a6c09a8df1594deaa191abacde448c8bdf1e1976))

# [1.73.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.72.0...v1.73.0) (2021-04-21)


### Features

* add sensible defaults for staging/prd logging ([895413d](https://github.com/informatievlaanderen/organisation-registry/commit/895413d810c30d0219da74737379d06cb411717b))

# [1.72.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.71.3...v1.72.0) (2021-04-21)


### Features

* reduce async network io for memory caches ([c00b1f3](https://github.com/informatievlaanderen/organisation-registry/commit/c00b1f3eae7d378e2d2f87a9c32c835bf5c160a7))

## [1.71.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.71.2...v1.71.3) (2021-04-20)


### Bug Fixes

* update existing item in cache io trying to add again ([298b9bb](https://github.com/informatievlaanderen/organisation-registry/commit/298b9bbdfd792f288b16f3e605741bacc84ff679))

## [1.71.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.71.1...v1.71.2) (2021-04-20)


### Bug Fixes

* copy paste error ([00c76b3](https://github.com/informatievlaanderen/organisation-registry/commit/00c76b39585129c4b502411fce21f58bfd4267de))

## [1.71.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.71.0...v1.71.1) (2021-04-20)


### Bug Fixes

* copy paste error ([130b2c8](https://github.com/informatievlaanderen/organisation-registry/commit/130b2c8517a2bbf34b370f71e25d239bb2eb113d))

# [1.71.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.70.1...v1.71.0) (2021-04-19)


### Bug Fixes

* add missing param ([897f8ff](https://github.com/informatievlaanderen/organisation-registry/commit/897f8ffb02b70e3a9e55c9e585128d606f518585))


### Features

* set user on command ([0e0d222](https://github.com/informatievlaanderen/organisation-registry/commit/0e0d222e86543d0faa702d764ce1a988652954bb))

## [1.70.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.70.0...v1.70.1) (2021-04-16)


### Bug Fixes

* only return first location ([4935eaa](https://github.com/informatievlaanderen/organisation-registry/commit/4935eaaaedf35a774e8c5fa2f1df5225d3377fa4))

# [1.70.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.69.0...v1.70.0) (2021-04-15)


### Bug Fixes

* don't re-throw so other runners can still run ([6b11e6a](https://github.com/informatievlaanderen/organisation-registry/commit/6b11e6aff45187e55f50c1ceafca64740119b21a))


### Features

* run individual runner first and until current projection number ([a6a9d16](https://github.com/informatievlaanderen/organisation-registry/commit/a6a9d162846aa43a9e4b673dbfc81752bd200cfe))

# [1.69.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.68.1...v1.69.0) (2021-04-14)


### Features

* add FromVersion ([89ef91c](https://github.com/informatievlaanderen/organisation-registry/commit/89ef91c226358d0ec4c27a1f54a9514ff65b5e19))
* add individual rebuild runner for ES ([5c497f9](https://github.com/informatievlaanderen/organisation-registry/commit/5c497f9c827c44da60d36db3216de1ad088065d7))
* add method to get all events for an id ([bd8a6da](https://github.com/informatievlaanderen/organisation-registry/commit/bd8a6da612b2b6988ce5e7240556d296f996fff2))
* add OrganisationsToRebuild and move to ES schema ([61051bc](https://github.com/informatievlaanderen/organisation-registry/commit/61051bcc20d5c9b41cfabf974a297506daa46779))
* add production settings for serilog ([4c00b9e](https://github.com/informatievlaanderen/organisation-registry/commit/4c00b9e912f3c7939de3f3b5af654bd23a49c22e))

## [1.68.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.68.0...v1.68.1) (2021-04-13)


### Reverts

* Revert "feat: print env variables for serilog debug" ([efd1fd4](https://github.com/informatievlaanderen/organisation-registry/commit/efd1fd4b45371f2fbbfd6399f3cf1c2d526f4579))

# [1.68.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.67.1...v1.68.0) (2021-04-13)


### Features

* print env variables for serilog debug ([105644d](https://github.com/informatievlaanderen/organisation-registry/commit/105644d2ed9b56e609cf0ffd61140819321e509c))

## [1.67.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.67.0...v1.67.1) (2021-04-13)


### Bug Fixes

* correctly handle async exceptions ([5394957](https://github.com/informatievlaanderen/organisation-registry/commit/539495710679a13213faba7a0d3069e1aa37779a))
* override ToString ([193374a](https://github.com/informatievlaanderen/organisation-registry/commit/193374a1be87c25889de7fa17010293eaf95e5dd))

# [1.67.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.66.0...v1.67.0) (2021-04-09)


### Bug Fixes

* use kbo property instead of outdated key ([9586389](https://github.com/informatievlaanderen/organisation-registry/commit/9586389d0530a2d48e7cae70065eecfddffcae35))


### Features

* expand readme with bcp commands ([fe9e706](https://github.com/informatievlaanderen/organisation-registry/commit/fe9e706ee107d5c48d0c068f8c241055ad711a4f))

# [1.66.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.65.0...v1.66.0) (2021-04-08)


### Bug Fixes

* use currently valid properties ([3f5cb93](https://github.com/informatievlaanderen/organisation-registry/commit/3f5cb93a13e7064d6f2f3f10150bfbdea432ba4d))


### Features

* expand readme ([92a6f94](https://github.com/informatievlaanderen/organisation-registry/commit/92a6f9432bb68ee4de14269338177ae8b4ec2a20))

# [1.65.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.64.0...v1.65.0) (2021-04-06)


### Features

* add security service for use in projections ([b382228](https://github.com/informatievlaanderen/organisation-registry/commit/b38222861512023026070c0a609c0748ab596e98))

# [1.64.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.63.1...v1.64.0) (2021-03-09)


### Bug Fixes

* apply correct events ([074995e](https://github.com/informatievlaanderen/organisation-registry/commit/074995e8141fae804311495e709281b43aecd337))
* don't clear kbo fields if not forced ([365561f](https://github.com/informatievlaanderen/organisation-registry/commit/365561fb71837b8ffefe93723bd9cf313cff6247))
* only fetch items to terminate ([fde93b6](https://github.com/informatievlaanderen/organisation-registry/commit/fde93b64c08c4bb801ae672de8cc9b9758e944cf))
* only update updated contacts ([42aac40](https://github.com/informatievlaanderen/organisation-registry/commit/42aac407f239de81d5a908e047192b75732eb6d1))
* typo ([f0901ec](https://github.com/informatievlaanderen/organisation-registry/commit/f0901ec39885459300f0dcdb75f336507e09d822))
* unsubscribe OnDestroy ([ae35b88](https://github.com/informatievlaanderen/organisation-registry/commit/ae35b882d3e801b9e7f28885ce4624f93445a58e))
* use correct Id for organisation parents ([5d17cd4](https://github.com/informatievlaanderen/organisation-registry/commit/5d17cd4a432aa9991cd4819a415d7d41791ad27f))
* use store for isEditable ([6fbae05](https://github.com/informatievlaanderen/organisation-registry/commit/6fbae0599506d10e620c6811a0d14d1e6d6298c9))


### Features

* add IsTerminated to OrgDetailItemView ([477bc0d](https://github.com/informatievlaanderen/organisation-registry/commit/477bc0d333d6175d17083d95dffe35288c6daac9))
* add kbo specific terminations, handle in AR ([cfe261c](https://github.com/informatievlaanderen/organisation-registry/commit/cfe261c0888ee63f609aa156c163cedfbe9b6736))
* add role restriction and date to terminate ctrl method ([da804a8](https://github.com/informatievlaanderen/organisation-registry/commit/da804a8423176b703bcec835d393886505cf0787))
* add simple ui to terminate organisation ([706610a](https://github.com/informatievlaanderen/organisation-registry/commit/706610abe66cfbfc49b242258826474ef7fac1e8))
* allow force termination of kbo coupling ([943cc66](https://github.com/informatievlaanderen/organisation-registry/commit/943cc666112ca260fe33d0539c6343c9dc192b5a))
* allow OrganisationRegistryBeheerders to update organisations, even if terminated ([9e28567](https://github.com/informatievlaanderen/organisation-registry/commit/9e28567fee9f6c9200f46ddef7173a05aa2426cd))
* calculate fields to terminate ([49e2a46](https://github.com/informatievlaanderen/organisation-registry/commit/49e2a46dd1d335bd4207476ef835067b261413d9))
* clear current parent/building/... if necessary ([f31444d](https://github.com/informatievlaanderen/organisation-registry/commit/f31444d5f4e0e46120518652ee9de575147061d5))
* don't show edit buttons when org is terminated ([c37f73d](https://github.com/informatievlaanderen/organisation-registry/commit/c37f73d9ab7c8a1497ac7c0f93a14ff3eeeb4441))
* extract state into dedicated class ([cb8dcfb](https://github.com/informatievlaanderen/organisation-registry/commit/cb8dcfba3e86f87a22d62179d13b53cfb78e9b07))
* handle OrganisationTerminated in ElasticSearch projections ([797ad8c](https://github.com/informatievlaanderen/organisation-registry/commit/797ad8c190ad624362deaa49bf7edcd9c2765ff0))
* inject user into commands ([8587608](https://github.com/informatievlaanderen/organisation-registry/commit/8587608c038cb9fc2bf568fca7cb4a245af904f0))
* introduce IOrganisationField, IValidityBuilder interfaces ([104cb31](https://github.com/informatievlaanderen/organisation-registry/commit/104cb3142ef9ca41c01cb87a28c7ee1333e71850))
* optimize memory caches ([35b5e5b](https://github.com/informatievlaanderen/organisation-registry/commit/35b5e5bf4a19cac1cc2515e550d2521a417f2463))
* remove active/future main building/location logic ([f1d3a9d](https://github.com/informatievlaanderen/organisation-registry/commit/f1d3a9dd0294a57fae650fb2bb2f5e65227b6cc9))
* tell user if org is terminated according to kbo ([5ac05b9](https://github.com/informatievlaanderen/organisation-registry/commit/5ac05b90106bbbc0e655a403285bb22409fc1860))
* update capacities on OrganisationTerminated ([a939922](https://github.com/informatievlaanderen/organisation-registry/commit/a939922fed87bd2fce787bc08e3b8c2f2ec8ff5d))
* update jwt in integration tests ([4c72a6f](https://github.com/informatievlaanderen/organisation-registry/commit/4c72a6f4134dc3008e02ca2553d024d0c814129a))
* update org's validTo on OrganisationTerminated ([bc2db78](https://github.com/informatievlaanderen/organisation-registry/commit/bc2db788833fd2ef614edda4ae0c3bf3503f60c4))
* wip on terminating organisation ([915279f](https://github.com/informatievlaanderen/organisation-registry/commit/915279f274915ed003ba430479ad72917dbb7659))

## [1.63.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.63.0...v1.63.1) (2021-02-02)


### Bug Fixes

* move to 5.0.2 ([36a1d78](https://github.com/informatievlaanderen/organisation-registry/commit/36a1d785576dc19348e2fd0ce91ce6575eb27d10))

# [1.63.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.62.0...v1.63.0) (2020-12-24)


### Bug Fixes

* change how curl outputs to std and error ([95b8939](https://github.com/informatievlaanderen/organisation-registry/commit/95b8939e1a646f3eed2fa913f4bcc6f00c77daa3))


### Features

* reuse existing context instead of recreating ([e2b625f](https://github.com/informatievlaanderen/organisation-registry/commit/e2b625f1764345c536f3e2bbe7195926f0a66c69))

# [1.62.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.61.0...v1.62.0) (2020-12-23)


### Bug Fixes

* move to 5.0.1 ([cdcd237](https://github.com/informatievlaanderen/organisation-registry/commit/cdcd237ccaef3ed4e56dd23c3e342fac0b542960))


### Features

* use 2-way authentication for kbo ftps communication ([7d45ea6](https://github.com/informatievlaanderen/organisation-registry/commit/7d45ea6810b1c189a815c5d39f96996c583b23ac))

# [1.61.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.60.2...v1.61.0) (2020-12-16)


### Features

* hardcode scheme ([c8d2bcf](https://github.com/informatievlaanderen/organisation-registry/commit/c8d2bcf672256839fc0addf0cc57138a325d0319))

## [1.60.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.60.1...v1.60.2) (2020-11-18)


### Bug Fixes

* remove set-env usage in gh-actions ([bc4cc8d](https://github.com/informatievlaanderen/organisation-registry/commit/bc4cc8d98ba56e73c26460fe046d901b84c8625d))

## [1.60.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.60.0...v1.60.1) (2020-11-06)


### Bug Fixes

* logging ([bb0a808](https://github.com/informatievlaanderen/organisation-registry/commit/bb0a8083a743fcf02f649338228913fc934e0fb4))
* logging ([0e9574f](https://github.com/informatievlaanderen/organisation-registry/commit/0e9574f6252a1451539787a253a295602a2bb747))
* logging ([75b2587](https://github.com/informatievlaanderen/organisation-registry/commit/75b2587d0ece096ba1831350ddc15f69c72e932b))
* logging ([29f9e0f](https://github.com/informatievlaanderen/organisation-registry/commit/29f9e0f4ae590fadc3e4f22cdcf7127111125485))
* logging ([686bfef](https://github.com/informatievlaanderen/organisation-registry/commit/686bfefb8c3203ec4dca1bb5406518e073cc590f))
* logging ([5976557](https://github.com/informatievlaanderen/organisation-registry/commit/5976557c58c3f2e9ae78bd367ef871c54fe36e75))
* logging ([aa0a237](https://github.com/informatievlaanderen/organisation-registry/commit/aa0a2378cd58841225ff0e26ff2f0dd2e367d97e))
* logging ([e822f5c](https://github.com/informatievlaanderen/organisation-registry/commit/e822f5cda12dac02c0a0e173825c94854dcf18a9))
* logging ([4933081](https://github.com/informatievlaanderen/organisation-registry/commit/4933081da83481f83d6362f9ecce13055ee4e301))

# [1.60.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.59.0...v1.60.0) (2020-11-06)


### Features

* add example for user & pass settings in appsettings.json ([c1cb95c](https://github.com/informatievlaanderen/organisation-registry/commit/c1cb95c8276e220da011d101fa6b69fb6382537c))
* split up elastic connstring into read and write ([802f6a6](https://github.com/informatievlaanderen/organisation-registry/commit/802f6a65aaa866fc08f2fc8a596e3477926f6d8a))
* split up elastic user & pass into read and write ([e09b8e7](https://github.com/informatievlaanderen/organisation-registry/commit/e09b8e7f74ccda2ccc4186633a07a3f4c85ea795))

# [1.59.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.58.0...v1.59.0) (2020-11-02)


### Features

* expose x-search-metadata header ([ef068c6](https://github.com/informatievlaanderen/organisation-registry/commit/ef068c6910c16de44b8cecbb2f8a530a2c0f5896))

# [1.58.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.57.2...v1.58.0) (2020-10-30)


### Features

* add developer to people with rights for kbo termination ([0265c0e](https://github.com/informatievlaanderen/organisation-registry/commit/0265c0ec04b8576369132514fcc2fe859b70fbca))
* add explanation to functionality in kbo mgmt page ([fe0068b](https://github.com/informatievlaanderen/organisation-registry/commit/fe0068be6069603cd23a9d68028b6bc9994bcabe))
* add explanation to functionality in terminated orgs page ([1506cb3](https://github.com/informatievlaanderen/organisation-registry/commit/1506cb32462666222345f2cf11776cb0ca3da393))
* improve text by adding articles before KBO ([12cbd2e](https://github.com/informatievlaanderen/organisation-registry/commit/12cbd2eedce4d8b95ce249b92bb390ac01244604))
* rename title of kbo mgmt page ([3fa488f](https://github.com/informatievlaanderen/organisation-registry/commit/3fa488f173b6861cc4e634c487104c46f1dfa120))
* reword CannotCancelCouplingWithOrganisationCreatedFromKbo msg ([1a24d94](https://github.com/informatievlaanderen/organisation-registry/commit/1a24d942d80d0adda65575fd78ef5d8f703f694b))
* reword explanation in terminated orgs page ([77fefa1](https://github.com/informatievlaanderen/organisation-registry/commit/77fefa15c6824619909e7c4b068730122bf1d93e))

## [1.57.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.57.1...v1.57.2) (2020-10-21)


### Bug Fixes

* provide default value for newly required columns ([5068a9d](https://github.com/informatievlaanderen/organisation-registry/commit/5068a9df67a2b53b952f25fd9080f8f4fc5329ef))

## [1.57.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.57.0...v1.57.1) (2020-10-20)


### Bug Fixes

* use surname claim instead of now empty name claim ([82d7df2](https://github.com/informatievlaanderen/organisation-registry/commit/82d7df27a5e58a2e5efbf7cdf276f9b4ae7f3d88))

# [1.57.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.56.0...v1.57.0) (2020-10-20)


### Bug Fixes

* add missing organisationGuard arguments ([e02147b](https://github.com/informatievlaanderen/organisation-registry/commit/e02147be21c859eb347ea6fb53197e86d5293266))
* correct couple to kbo uri ([14c00fc](https://github.com/informatievlaanderen/organisation-registry/commit/14c00fcc421e223f5e8b647d6266e52eb15b677a))


### Features

* add alerts and clearer status info ([aac292a](https://github.com/informatievlaanderen/organisation-registry/commit/aac292ac7f4987a674851a93897f3b77a1831e0c))
* add backend for syncing kbo termination ([7acd7b3](https://github.com/informatievlaanderen/organisation-registry/commit/7acd7b3c64a7b88d46eac3b33b958e2f9e0790d7))
* add comments to the kbo controller methods ([bfa8111](https://github.com/informatievlaanderen/organisation-registry/commit/bfa81117a3b8e0f38acb350d2020a3f24b58264d))
* add ui to sync kbo termination ([87e1338](https://github.com/informatievlaanderen/organisation-registry/commit/87e13385863ae7df0be8a2e552d9e01f1284e745))
* allow cancelling of org created by kbo, after recoupling with kbo ([c77e7e8](https://github.com/informatievlaanderen/organisation-registry/commit/c77e7e8b4c0590da7769aa560b56fd6542c0db7a))
* allow syncing of end date of kbo coupling ([12abfbb](https://github.com/informatievlaanderen/organisation-registry/commit/12abfbbb03edc391324d4f30307163f9fcb8a060))
* change title ([828caae](https://github.com/informatievlaanderen/organisation-registry/commit/828caae5c8998bb48b3b9e319ed5af1c6db3ee97))
* clear kbo related data when syncing termination ([8f301b9](https://github.com/informatievlaanderen/organisation-registry/commit/8f301b9ab4331fd0d12315b4282a665da9c6ffa9))
* disable sync buttons when appropriate ([41dbd1b](https://github.com/informatievlaanderen/organisation-registry/commit/41dbd1bdaf6df83a1e8d0e1e6fa7145db8f0c51e))
* don't allow coupling with inactive kbo number ([c9fccf0](https://github.com/informatievlaanderen/organisation-registry/commit/c9fccf0f475fccb0fb4881c98dd55150622d13f3))
* don't manually fetch termination date, trust sync to set it ([8e36b4f](https://github.com/informatievlaanderen/organisation-registry/commit/8e36b4f047e7c35d3835060975e5e98d9e0e09d7))
* fetch organisation termination via magda ftp ([3f76671](https://github.com/informatievlaanderen/organisation-registry/commit/3f76671ccf15322b0216b6584833fcca2c7c2c22))
* improve overview title ([453e59f](https://github.com/informatievlaanderen/organisation-registry/commit/453e59f39b86559525ef28273e348fbb65d2db2f))
* improve title ([e098d77](https://github.com/informatievlaanderen/organisation-registry/commit/e098d77adf3a3af8576bb2c25b8ecd7e5e7c5ade))
* introduce separate event for manual syncing with kbo ([388e4f2](https://github.com/informatievlaanderen/organisation-registry/commit/388e4f252de072e7bb9ae9b934d5a4da79d90f1d))
* move kbo actions to dedicated controller ([9b71996](https://github.com/informatievlaanderen/organisation-registry/commit/9b719963f362cd2037862c8eff7ed865cab10ba2))
* only give org registry maintainer access to kbo sync/cancel features ([0fff7cd](https://github.com/informatievlaanderen/organisation-registry/commit/0fff7cd8ae8a6f0f00cac2657c3b4004cecc3944))
* prevent cancelling kbo coupling when organisation created from kbo ([843aaef](https://github.com/informatievlaanderen/organisation-registry/commit/843aaef0f75aefbdec5091991e717b36c23831c8))
* protect sync in ui from unauthorized access ([cdaeb58](https://github.com/informatievlaanderen/organisation-registry/commit/cdaeb588001ccabbac18b57d9c56fe90c3c0335b))
* reload the org after syncing ([e80ee8b](https://github.com/informatievlaanderen/organisation-registry/commit/e80ee8bc03c6ae6c102d2ee3dd56426eb2dd2ed9))
* remove item on termination instead of changing status ([3c42b7a](https://github.com/informatievlaanderen/organisation-registry/commit/3c42b7a0a1b594e000c0534e230a7085f11c2e15))
* rename 'sync' to 'manage' ([3208da0](https://github.com/informatievlaanderen/organisation-registry/commit/3208da0fd062307183b2b4463fc0ebc6ff9b5134))
* rename OrganisationCouplingWithKboTerminated ([fce1748](https://github.com/informatievlaanderen/organisation-registry/commit/fce174894263dc1d16351c0c129a865b600f3886))
* reorganise and add visual flair ([9a25e06](https://github.com/informatievlaanderen/organisation-registry/commit/9a25e062be00496d446d0316adeae3fa153a7b22))

# [1.56.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.55.0...v1.56.0) (2020-09-23)


### Bug Fixes

* move to 3.1.8 ([e626c60](https://github.com/informatievlaanderen/organisation-registry/commit/e626c60745d48a79c31fba360a8cf5b67cb2c214))


### Features

* put cancelling of kbo coupling behind toggle ([9b28c27](https://github.com/informatievlaanderen/organisation-registry/commit/9b28c2745b5ccaa749e7a2394ed813b8f2451eed))

# [1.55.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.54.0...v1.55.0) (2020-09-16)


### Features

* implement pkce flow ([f07a1e5](https://github.com/informatievlaanderen/organisation-registry/commit/f07a1e545010473e85b410778d3692ed8f756c48))
* remove verifier on signout ([c77446b](https://github.com/informatievlaanderen/organisation-registry/commit/c77446bc6c28e80b51f48c74cc14a09db367206c))

# [1.54.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.53.0...v1.54.0) (2020-09-15)


### Features

* allow the cancelling of a KBO coupling ([386e84f](https://github.com/informatievlaanderen/organisation-registry/commit/386e84f1ec575997b1efad6c4085047e0b374687))
* do not show archived name in LabelListItemView ([db2bb67](https://github.com/informatievlaanderen/organisation-registry/commit/db2bb6707fc0b8382daf6601ac623a9fb6f4eb56))
* improved info messages ([40f18de](https://github.com/informatievlaanderen/organisation-registry/commit/40f18de0fab39c4c60cf4d129849c47589ee9502))
* rename properties to clarify ([dd50e01](https://github.com/informatievlaanderen/organisation-registry/commit/dd50e01408bb93ecbb3f1adad471aee17bdcb92d))
* use consistent capitalization on 'KBO' ([b7b05e7](https://github.com/informatievlaanderen/organisation-registry/commit/b7b05e7c2681a48798e3db4b15214f792324074e))

# [1.53.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.52.2...v1.53.0) (2020-09-09)


### Features

* retry new kbo sync items first ([11bccb9](https://github.com/informatievlaanderen/organisation-registry/commit/11bccb912a123d438298f26ca5674dc20fa6a542))

## [1.52.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.52.1...v1.52.2) (2020-09-07)


### Bug Fixes

* only include organs actively linked to mep ([29a295e](https://github.com/informatievlaanderen/organisation-registry/commit/29a295e62854aa1b267fd4c24be7b4edc467bf82))

## [1.52.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.52.0...v1.52.1) (2020-08-31)


### Bug Fixes

* fix disposed object and make async ([182f491](https://github.com/informatievlaanderen/organisation-registry/commit/182f491d435163cf9ea33afe548ccbe2858a18b9))

# [1.52.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.51.0...v1.52.0) (2020-08-27)


### Features

* add sync from kbo to scheduler ([3ddcd36](https://github.com/informatievlaanderen/organisation-registry/commit/3ddcd36b4bb128bccca5329d7a6e4a411542f6e6))

# [1.51.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.50.0...v1.51.0) (2020-08-26)


### Features

* log unsuccessful magda responses ([5a966dd](https://github.com/informatievlaanderen/organisation-registry/commit/5a966ddac8a0e8a33ca5301b4555fe044c04dbd5))

# [1.50.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.49.0...v1.50.0) (2020-08-26)


### Features

* add resp minister and policy domain to participation summary ([3f37b90](https://github.com/informatievlaanderen/organisation-registry/commit/3f37b90cd9de182234ac0e60c5f6585d869adea8))
* recalculate percentages ([335658c](https://github.com/informatievlaanderen/organisation-registry/commit/335658cff6e36d4c96355e85e5b2cc39aad1bddd))

# [1.49.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.48.0...v1.49.0) (2020-08-24)


### Features

* only show bodies for mep in participation summary ([5f293e4](https://github.com/informatievlaanderen/organisation-registry/commit/5f293e43e098b26d2a49ce5596fb75ff55d8e07d))

# [1.48.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.47.0...v1.48.0) (2020-08-18)


### Features

* add application to reregister orgs with magda ([a971164](https://github.com/informatievlaanderen/organisation-registry/commit/a971164522d5ccd5912b17e226bd7d73aab58730))

# [1.47.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.46.0...v1.47.0) (2020-08-17)


### Features

* register inscription when calling kbo ([cda72ae](https://github.com/informatievlaanderen/organisation-registry/commit/cda72aeda90ff5cf7e6b12b982b07a880e2e6c3f))

# [1.46.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.45.0...v1.46.0) (2020-08-17)


### Features

* add error logging to CurlFtpsClient ([dc697ce](https://github.com/informatievlaanderen/organisation-registry/commit/dc697ce87003f1646addb935108203a1f8d7915c))
* enable tls encryption for kbo mutations ftp ([32ea60e](https://github.com/informatievlaanderen/organisation-registry/commit/32ea60e82e2713e7670a545f4ff1c774feb48491))
* use curl for ftps communications ([6be774a](https://github.com/informatievlaanderen/organisation-registry/commit/6be774abeccbae68824fbee6fb099bae350acb0f))
* use curl on PATH by default ([75ee787](https://github.com/informatievlaanderen/organisation-registry/commit/75ee7875d02eacb23ac5c00aad1bd5b3b8e6d6b0))

# [1.45.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.44.6...v1.45.0) (2020-07-20)


### Features

* enable tls encryption for kbo mutations ftp ([eb555dd](https://github.com/informatievlaanderen/organisation-registry/commit/eb555dd78ec359448be5a65c705b75dba621bbfd))

## [1.44.6](https://github.com/informatievlaanderen/organisation-registry/compare/v1.44.5...v1.44.6) (2020-07-19)


### Bug Fixes

* move to 3.1.6 ([0d3d129](https://github.com/informatievlaanderen/organisation-registry/commit/0d3d129bb7f242b6d9823c354def52e7dedc8fd1))

## [1.44.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.44.4...v1.44.5) (2020-07-07)

## [1.44.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.44.3...v1.44.4) (2020-06-25)


### Bug Fixes

* only include seats that are entitled to vote ([2f7bb1c](https://github.com/informatievlaanderen/organisation-registry/commit/2f7bb1c560d4b9ce518f7d44286a283d813cf19c))
* start calculating percentages from at least one ([0e4b3da](https://github.com/informatievlaanderen/organisation-registry/commit/0e4b3daa343980b133c92d7119515b3b1b0c636c))
* use separate totals when calculating separate percentages ([9399744](https://github.com/informatievlaanderen/organisation-registry/commit/9399744edc65c35cceea675458bac798d8c32539))

## [1.44.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.44.2...v1.44.3) (2020-06-25)


### Bug Fixes

* handle SeatTypeUpdated for mep ([469a4c9](https://github.com/informatievlaanderen/organisation-registry/commit/469a4c9bc65b77822db5790b01b26e39dc05d93b))
* only show active assignments ([fc13c0a](https://github.com/informatievlaanderen/organisation-registry/commit/fc13c0ab618f892210ebf5f68acce37405b23a18))

## [1.44.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.44.1...v1.44.2) (2020-06-19)


### Bug Fixes

* move to 3.1.5 ([5f3b8ba](https://github.com/informatievlaanderen/organisation-registry/commit/5f3b8ba7a24fb7952d37f6b4581f815267d2e49c))

## [1.44.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.44.0...v1.44.1) (2020-05-29)


### Bug Fixes

* update dependencies GRAR-752 ([7cdf314](https://github.com/informatievlaanderen/organisation-registry/commit/7cdf314e45bd0114d82461e953e6a072dfee2f7f))

# [1.44.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.43.5...v1.44.0) (2020-05-29)


### Bug Fixes

* remove typo in back to reports link ([a752990](https://github.com/informatievlaanderen/organisation-registry/commit/a7529902b70a61aa8d997a7be94d069bd0a0b306))


### Features

* add isEffective as column to seat type ([6b7ba9e](https://github.com/informatievlaanderen/organisation-registry/commit/6b7ba9e7d6f18fc8e64a24d056be83c66851e1b6))
* add participation summary report ([9f5b5a8](https://github.com/informatievlaanderen/organisation-registry/commit/9f5b5a889776815c1a7ff51b4a6ab9b7c25f1b08))
* allow updating seat type effectiveness from ui ([ed17370](https://github.com/informatievlaanderen/organisation-registry/commit/ed17370163482c510825f1c91dc2e44eff35c6b4))
* allow user to unset obligatory mep compliance ([70ba5a8](https://github.com/informatievlaanderen/organisation-registry/commit/70ba5a858673fe286e16616eab98f65d13340a43))
* calculate body participation grouped by isEffective ([9b768fb](https://github.com/informatievlaanderen/organisation-registry/commit/9b768fb49b49677840607369fffad0b65cbcb48a))
* calculate ff body participation grouped by isEffective ([ed4540a](https://github.com/informatievlaanderen/organisation-registry/commit/ed4540a66837478876773f4672f67f5c30646949))
* calculate male and female compliance server side ([37e13de](https://github.com/informatievlaanderen/organisation-registry/commit/37e13deede5987cf1ac07de9f1f411aaa588bba6))
* calculate totals based on body participations ([3ddd610](https://github.com/informatievlaanderen/organisation-registry/commit/3ddd6109645366282ca9b67e79d301d76ce4779d))
* introduce isEffective field to seat type ([3f4ddac](https://github.com/informatievlaanderen/organisation-registry/commit/3f4ddac89842ad58d1fbdb528ac6c3dc39120ade))
* make IsBalancedParticipationObligatory nullable ([3146967](https://github.com/informatievlaanderen/organisation-registry/commit/3146967e7a0dcc8f8b98473c57c6ae9335539065))
* make participation default to false when updating with null ([25fc8ed](https://github.com/informatievlaanderen/organisation-registry/commit/25fc8edd5e557aab9fa5f5b5d4282cfef1b1afc2))
* optimize participation summary report ([2c87df4](https://github.com/informatievlaanderen/organisation-registry/commit/2c87df49e9d3b6cd07635b66b42ec3d5d3ae386d))
* pass down mep compliance with body participations ([79f1c3b](https://github.com/informatievlaanderen/organisation-registry/commit/79f1c3b7641cd72815de1525e796390d38915967))
* remove colors from participation totals ([dccaf47](https://github.com/informatievlaanderen/organisation-registry/commit/dccaf47680a9670861c394d0356b345412f026f0))
* remove separate percentages from participation summary ([a58b31b](https://github.com/informatievlaanderen/organisation-registry/commit/a58b31b82e3e7e0ff04ad6e8145076710fd0ba41))
* show isEffective in seat type list ([d58ba76](https://github.com/informatievlaanderen/organisation-registry/commit/d58ba7681fe8abcaf4581e1c798c222fdf055326))
* show warning when total participation is nonCompliant ([7f83b33](https://github.com/informatievlaanderen/organisation-registry/commit/7f83b3308817327875f8fd39ee01d69f7f8eba14))


### Reverts

* Revert "chore: add dotnet ef to local tools" ([8670907](https://github.com/informatievlaanderen/organisation-registry/commit/8670907e6130c1d261e507e1ca60dbb4a3fc6ca7))

## [1.43.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.43.4...v1.43.5) (2020-05-25)


### Bug Fixes

* deal with npm packages ([0c7c3e6](https://github.com/informatievlaanderen/organisation-registry/commit/0c7c3e6e8872a338442fef139771ab5d9155db30))
* revert npm packages upgrade ([7457e73](https://github.com/informatievlaanderen/organisation-registry/commit/7457e73cc31b7f4a75350e0c69990f144d8729af))

## [1.43.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.43.3...v1.43.4) (2020-05-20)


### Bug Fixes

* push to aws ([e17bd5f](https://github.com/informatievlaanderen/organisation-registry/commit/e17bd5fec1367ab369d73c071e0669b6c183086c))

## [1.43.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.43.2...v1.43.3) (2020-05-20)


### Bug Fixes

* move to 3.1.4 ([3e4f33e](https://github.com/informatievlaanderen/organisation-registry/commit/3e4f33e57aaf3ffa8d1deed34479126d4749b7b1))

## [1.43.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.43.1...v1.43.2) (2020-05-20)


### Bug Fixes

* add window prop for aiv uri ([f5c390e](https://github.com/informatievlaanderen/organisation-registry/commit/f5c390e2a2f16cfc40cde1077af784e8313953a6))

## [1.43.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.43.0...v1.43.1) (2020-05-20)


### Bug Fixes

* force build ([8f9915f](https://github.com/informatievlaanderen/organisation-registry/commit/8f9915fbe30786feed24d44a930d59293cbe009c))

# [1.43.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.42.0...v1.43.0) (2020-05-20)


### Features

* create index with settings from config ([61e001c](https://github.com/informatievlaanderen/organisation-registry/commit/61e001c2a66c1cd623e2118158fc44d58dd821ef))
* upgrade es in docker compose ([24a632c](https://github.com/informatievlaanderen/organisation-registry/commit/24a632c8b4627f3923c5e68493d17340beac6cee))

# [1.42.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.41.2...v1.42.0) (2020-05-18)


### Features

* add ssXXX format to handle dates like 2019-12-24T16:01:22+05:45 ([edd3344](https://github.com/informatievlaanderen/organisation-registry/commit/edd3344f74151df235367acd0f3ee98fe9e47573))
* upgrade to ES 7 ([ecaaeb4](https://github.com/informatievlaanderen/organisation-registry/commit/ecaaeb45ff1a5cacedb71a6f79f7c52202ab9052))
* upgrade to NEST 7.6.1 ([3d66e95](https://github.com/informatievlaanderen/organisation-registry/commit/3d66e95ca39c72302950b95af13b03df958562b8))

## [1.41.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.41.1...v1.41.2) (2020-04-30)


### Bug Fixes

* empty bin and obj folders ([511eae8](https://github.com/informatievlaanderen/organisation-registry/commit/511eae8313769b86fead6c9abd3df70ab2940b14))

## [1.41.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.41.0...v1.41.1) (2020-04-29)


### Bug Fixes

* remove municipality copy pasted docs ([e3fb18a](https://github.com/informatievlaanderen/organisation-registry/commit/e3fb18ac9df872936b35632367088358ec69c250))

# [1.41.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.40.0...v1.41.0) (2020-04-29)


### Bug Fixes

* build website with npm run build ([89f2240](https://github.com/informatievlaanderen/organisation-registry/commit/89f2240e9cd27b5002e18646d9bd6f6effe44b42))
* don't generate manually supplied guid ([9967baa](https://github.com/informatievlaanderen/organisation-registry/commit/9967baabf452b97c8becd8f8336dad483d46ad70))
* don't generate manually supplied guid ([5ed071f](https://github.com/informatievlaanderen/organisation-registry/commit/5ed071fd744423db22d65145598ac1219fd277b8))
* dont delete node modules ([7a935d9](https://github.com/informatievlaanderen/organisation-registry/commit/7a935d9bf2c99ee1fce7c0d23fd1bf14d090c437))
* ef no longer evaluates linq queries client side ([6db2264](https://github.com/informatievlaanderen/organisation-registry/commit/6db226404647e8a440e9a1799282ec1888492fdd))
* inline query to make ef support it ([117a098](https://github.com/informatievlaanderen/organisation-registry/commit/117a0985c6a1069178a2e66b9d491bde9852be49))
* make more fields nullable ([7e046f2](https://github.com/informatievlaanderen/organisation-registry/commit/7e046f2960fcb50a36e12f2223602b150de36102))
* make query inmemory to bypass current efcore limitations ([7a2bb38](https://github.com/informatievlaanderen/organisation-registry/commit/7a2bb388984ebb0c94c2136c79a4f9af6fa2b6a2))
* make source nullable ([dd8f8e5](https://github.com/informatievlaanderen/organisation-registry/commit/dd8f8e56e10c593f7e9cd10b2760dfadaf33176d))
* move to gh actions ([ea8dbf6](https://github.com/informatievlaanderen/organisation-registry/commit/ea8dbf67312426169a0a84ad4436c82b3f6a0516))
* paket.lock out of date ([2a6957e](https://github.com/informatievlaanderen/organisation-registry/commit/2a6957e0b234bac4c98f9817d7614df4a4c8ba81))
* pass build number correctly ([8b7f00f](https://github.com/informatievlaanderen/organisation-registry/commit/8b7f00f47882f0adff38ff0ec5838201a1ad6060))
* prevent wrong generation of column name by making FK more explicit ([b457eb0](https://github.com/informatievlaanderen/organisation-registry/commit/b457eb0e5b36a28701ff25a6d3dd7dd96731f798))
* prevent wrong generation of column name by making FK more explicit ([84b216d](https://github.com/informatievlaanderen/organisation-registry/commit/84b216dae0867135ce04c1a80a853c64a283e1dd))
* remove ambiguity for ef linq statements ([d03f373](https://github.com/informatievlaanderen/organisation-registry/commit/d03f3731417be167e861869e8f30440de675c0a3))
* remove npm test ([2ec20f3](https://github.com/informatievlaanderen/organisation-registry/commit/2ec20f320ba58c6483fdf90e8eeb3438f769065f))
* remove npm version which builds the site ([15a7da0](https://github.com/informatievlaanderen/organisation-registry/commit/15a7da0ec524ffd2b18871d62ef6872ed7d73b06))
* temp patch semantic ([f050267](https://github.com/informatievlaanderen/organisation-registry/commit/f050267cb6c4b62dbdc803baeb7545776501f74e))
* use correct name property ([cb09cf5](https://github.com/informatievlaanderen/organisation-registry/commit/cb09cf584f6517cc61005742b021a3ecb8b63418))


### Features

* allow enabling/disabling of lock via config ([75222b5](https://github.com/informatievlaanderen/organisation-registry/commit/75222b5e5f25c4233a5eecfabedeabb4feb26dd2))
* commit paket.lock ([058936f](https://github.com/informatievlaanderen/organisation-registry/commit/058936f6df8dbd5b62b624366348c742f499f3fd))
* fix build script ([f2904b6](https://github.com/informatievlaanderen/organisation-registry/commit/f2904b637f519babbcf477c991f34ca692e3955b))
* make commands and events async ([59e9f99](https://github.com/informatievlaanderen/organisation-registry/commit/59e9f99b2ff53117af069719c5f20eac18cae6be))
* make db-nullable fields dotnet-nullable ([175af2e](https://github.com/informatievlaanderen/organisation-registry/commit/175af2e8070bc7192674e035cb21ebe01e31e7eb))
* make db-nullable fields dotnet-nullable ([6e621bb](https://github.com/informatievlaanderen/organisation-registry/commit/6e621bb680d7f004afc80a82e333e1dbec05fa87))
* make processing reactions async ([278ddc2](https://github.com/informatievlaanderen/organisation-registry/commit/278ddc2267fd9085156c312a67941cb2397014d7))
* replace distributedmutex with pkg (WIP) ([d50afda](https://github.com/informatievlaanderen/organisation-registry/commit/d50afda24900924492c5fc22ee056203a5fb98f0))
* update packages to fix problemdetails exception ([204051f](https://github.com/informatievlaanderen/organisation-registry/commit/204051f15d8a6167f7eb31651fef0d1a70ddd438))
* upgrade aspnetcore packages ([7e65f8d](https://github.com/informatievlaanderen/organisation-registry/commit/7e65f8db32415f5a2ddb9af786540f2cf1a501ba))
* upgrade basisregisters packages ([86f4080](https://github.com/informatievlaanderen/organisation-registry/commit/86f40806590e6e979c20f14f73575cdb062f5efa))
* upgrade brotli package ([50da1c4](https://github.com/informatievlaanderen/organisation-registry/commit/50da1c42f85518dcf13b9ff6fef625e26eeac239))
* upgrade build.pipeline to 4.0.5 ([df962a5](https://github.com/informatievlaanderen/organisation-registry/commit/df962a5afed551513ffa571e426e9007634c0180))
* upgrade code analysis package ([ca9d6d2](https://github.com/informatievlaanderen/organisation-registry/commit/ca9d6d2ee4dd947f9dcf1c53db0125d47a1ebeb0))
* upgrade crypto package ([d124ef9](https://github.com/informatievlaanderen/organisation-registry/commit/d124ef9559548150fc6f9dd9609baaa9f6e134b0))
* upgrade csvhelper package ([fff559c](https://github.com/informatievlaanderen/organisation-registry/commit/fff559ca1400b33800380277cde1b97916b65b1b))
* upgrade dockerfile runtime to 3.1.2 ([b09fd7c](https://github.com/informatievlaanderen/organisation-registry/commit/b09fd7c58e64d926d09ef79b67f07272e272bce9))
* upgrade epplus package ([b9f97a5](https://github.com/informatievlaanderen/organisation-registry/commit/b9f97a5825fbfe13eeba1535bb8615887b37669a))
* upgrade fluentassertions package ([610dfa9](https://github.com/informatievlaanderen/organisation-registry/commit/610dfa903b5e8d4f3c8e39dbe76330702a6736f8))
* upgrade fluentftp package ([ea194e3](https://github.com/informatievlaanderen/organisation-registry/commit/ea194e34cdae089cb67f631bc6b15597d3fecbc9))
* upgrade healthchecks package ([4a86a21](https://github.com/informatievlaanderen/organisation-registry/commit/4a86a21ed6fae23f12b2109bd41afd51e18bc2b4))
* upgrade identitymodel packages ([728f5bc](https://github.com/informatievlaanderen/organisation-registry/commit/728f5bc456a50b56d6d9a6afb3b4b4c84ff8cbbc))
* upgrade iisintegration package ([3decebb](https://github.com/informatievlaanderen/organisation-registry/commit/3decebbdf3e3f8917a2fe045d8f443480b067f92))
* upgrade jwt bearer package ([d4fd4ca](https://github.com/informatievlaanderen/organisation-registry/commit/d4fd4ca95be543d15b70ba11f851d7e73006620b))
* upgrade main identitymodel package ([e096e7a](https://github.com/informatievlaanderen/organisation-registry/commit/e096e7a44cad0d40cac0e619be0589648aaee486))
* upgrade packages and projects to net3.1 ([d557dd6](https://github.com/informatievlaanderen/organisation-registry/commit/d557dd6d67918250498770e40e59cfb0e77a6d7f))
* upgrade sdk version ([10f18f1](https://github.com/informatievlaanderen/organisation-registry/commit/10f18f187c624454c389d2ac5d772be1a88008b2))
* upgrade serilog ES package ([858bca6](https://github.com/informatievlaanderen/organisation-registry/commit/858bca60feb5603062fd5be4ce043bfdc06d72f3))
* upgrade servicemodel packages ([5975597](https://github.com/informatievlaanderen/organisation-registry/commit/59755974885e46ef0fbb48285693fc827aa6fea5))
* upgrade testhost and ef packages ([e1155ab](https://github.com/informatievlaanderen/organisation-registry/commit/e1155ab408e4186daa2d762fd2007347d26c1799))
* use IContextFactory in memory cache ([df6a871](https://github.com/informatievlaanderen/organisation-registry/commit/df6a8714ed8920e6eb5219cb8734cd459c6b872c))


### Reverts

* Revert "feat: upgrade brotli package" ([96e91da](https://github.com/informatievlaanderen/organisation-registry/commit/96e91da64eba584eb97cb36abd158c85ab94c33c))
* Revert "feat: upgrade serilog ES package" ([53749e0](https://github.com/informatievlaanderen/organisation-registry/commit/53749e0a464a7a1344f7509ae3d54f08b9a8ab48))

# [1.41.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.40.0...v1.41.0) (2020-04-29)


### Bug Fixes

* build website with npm run build ([89f2240](https://github.com/informatievlaanderen/organisation-registry/commit/89f2240e9cd27b5002e18646d9bd6f6effe44b42))
* don't generate manually supplied guid ([9967baa](https://github.com/informatievlaanderen/organisation-registry/commit/9967baabf452b97c8becd8f8336dad483d46ad70))
* don't generate manually supplied guid ([5ed071f](https://github.com/informatievlaanderen/organisation-registry/commit/5ed071fd744423db22d65145598ac1219fd277b8))
* ef no longer evaluates linq queries client side ([6db2264](https://github.com/informatievlaanderen/organisation-registry/commit/6db226404647e8a440e9a1799282ec1888492fdd))
* inline query to make ef support it ([117a098](https://github.com/informatievlaanderen/organisation-registry/commit/117a0985c6a1069178a2e66b9d491bde9852be49))
* make more fields nullable ([7e046f2](https://github.com/informatievlaanderen/organisation-registry/commit/7e046f2960fcb50a36e12f2223602b150de36102))
* make query inmemory to bypass current efcore limitations ([7a2bb38](https://github.com/informatievlaanderen/organisation-registry/commit/7a2bb388984ebb0c94c2136c79a4f9af6fa2b6a2))
* make source nullable ([dd8f8e5](https://github.com/informatievlaanderen/organisation-registry/commit/dd8f8e56e10c593f7e9cd10b2760dfadaf33176d))
* move to gh actions ([ea8dbf6](https://github.com/informatievlaanderen/organisation-registry/commit/ea8dbf67312426169a0a84ad4436c82b3f6a0516))
* paket.lock out of date ([2a6957e](https://github.com/informatievlaanderen/organisation-registry/commit/2a6957e0b234bac4c98f9817d7614df4a4c8ba81))
* pass build number correctly ([8b7f00f](https://github.com/informatievlaanderen/organisation-registry/commit/8b7f00f47882f0adff38ff0ec5838201a1ad6060))
* prevent wrong generation of column name by making FK more explicit ([b457eb0](https://github.com/informatievlaanderen/organisation-registry/commit/b457eb0e5b36a28701ff25a6d3dd7dd96731f798))
* prevent wrong generation of column name by making FK more explicit ([84b216d](https://github.com/informatievlaanderen/organisation-registry/commit/84b216dae0867135ce04c1a80a853c64a283e1dd))
* remove ambiguity for ef linq statements ([d03f373](https://github.com/informatievlaanderen/organisation-registry/commit/d03f3731417be167e861869e8f30440de675c0a3))
* remove npm test ([2ec20f3](https://github.com/informatievlaanderen/organisation-registry/commit/2ec20f320ba58c6483fdf90e8eeb3438f769065f))
* remove npm version which builds the site ([15a7da0](https://github.com/informatievlaanderen/organisation-registry/commit/15a7da0ec524ffd2b18871d62ef6872ed7d73b06))
* use correct name property ([cb09cf5](https://github.com/informatievlaanderen/organisation-registry/commit/cb09cf584f6517cc61005742b021a3ecb8b63418))


### Features

* allow enabling/disabling of lock via config ([75222b5](https://github.com/informatievlaanderen/organisation-registry/commit/75222b5e5f25c4233a5eecfabedeabb4feb26dd2))
* commit paket.lock ([058936f](https://github.com/informatievlaanderen/organisation-registry/commit/058936f6df8dbd5b62b624366348c742f499f3fd))
* fix build script ([f2904b6](https://github.com/informatievlaanderen/organisation-registry/commit/f2904b637f519babbcf477c991f34ca692e3955b))
* make commands and events async ([59e9f99](https://github.com/informatievlaanderen/organisation-registry/commit/59e9f99b2ff53117af069719c5f20eac18cae6be))
* make db-nullable fields dotnet-nullable ([175af2e](https://github.com/informatievlaanderen/organisation-registry/commit/175af2e8070bc7192674e035cb21ebe01e31e7eb))
* make db-nullable fields dotnet-nullable ([6e621bb](https://github.com/informatievlaanderen/organisation-registry/commit/6e621bb680d7f004afc80a82e333e1dbec05fa87))
* make processing reactions async ([278ddc2](https://github.com/informatievlaanderen/organisation-registry/commit/278ddc2267fd9085156c312a67941cb2397014d7))
* replace distributedmutex with pkg (WIP) ([d50afda](https://github.com/informatievlaanderen/organisation-registry/commit/d50afda24900924492c5fc22ee056203a5fb98f0))
* update packages to fix problemdetails exception ([204051f](https://github.com/informatievlaanderen/organisation-registry/commit/204051f15d8a6167f7eb31651fef0d1a70ddd438))
* upgrade aspnetcore packages ([7e65f8d](https://github.com/informatievlaanderen/organisation-registry/commit/7e65f8db32415f5a2ddb9af786540f2cf1a501ba))
* upgrade basisregisters packages ([86f4080](https://github.com/informatievlaanderen/organisation-registry/commit/86f40806590e6e979c20f14f73575cdb062f5efa))
* upgrade brotli package ([50da1c4](https://github.com/informatievlaanderen/organisation-registry/commit/50da1c42f85518dcf13b9ff6fef625e26eeac239))
* upgrade build.pipeline to 4.0.5 ([df962a5](https://github.com/informatievlaanderen/organisation-registry/commit/df962a5afed551513ffa571e426e9007634c0180))
* upgrade code analysis package ([ca9d6d2](https://github.com/informatievlaanderen/organisation-registry/commit/ca9d6d2ee4dd947f9dcf1c53db0125d47a1ebeb0))
* upgrade crypto package ([d124ef9](https://github.com/informatievlaanderen/organisation-registry/commit/d124ef9559548150fc6f9dd9609baaa9f6e134b0))
* upgrade csvhelper package ([fff559c](https://github.com/informatievlaanderen/organisation-registry/commit/fff559ca1400b33800380277cde1b97916b65b1b))
* upgrade dockerfile runtime to 3.1.2 ([b09fd7c](https://github.com/informatievlaanderen/organisation-registry/commit/b09fd7c58e64d926d09ef79b67f07272e272bce9))
* upgrade epplus package ([b9f97a5](https://github.com/informatievlaanderen/organisation-registry/commit/b9f97a5825fbfe13eeba1535bb8615887b37669a))
* upgrade fluentassertions package ([610dfa9](https://github.com/informatievlaanderen/organisation-registry/commit/610dfa903b5e8d4f3c8e39dbe76330702a6736f8))
* upgrade fluentftp package ([ea194e3](https://github.com/informatievlaanderen/organisation-registry/commit/ea194e34cdae089cb67f631bc6b15597d3fecbc9))
* upgrade healthchecks package ([4a86a21](https://github.com/informatievlaanderen/organisation-registry/commit/4a86a21ed6fae23f12b2109bd41afd51e18bc2b4))
* upgrade identitymodel packages ([728f5bc](https://github.com/informatievlaanderen/organisation-registry/commit/728f5bc456a50b56d6d9a6afb3b4b4c84ff8cbbc))
* upgrade iisintegration package ([3decebb](https://github.com/informatievlaanderen/organisation-registry/commit/3decebbdf3e3f8917a2fe045d8f443480b067f92))
* upgrade jwt bearer package ([d4fd4ca](https://github.com/informatievlaanderen/organisation-registry/commit/d4fd4ca95be543d15b70ba11f851d7e73006620b))
* upgrade main identitymodel package ([e096e7a](https://github.com/informatievlaanderen/organisation-registry/commit/e096e7a44cad0d40cac0e619be0589648aaee486))
* upgrade packages and projects to net3.1 ([d557dd6](https://github.com/informatievlaanderen/organisation-registry/commit/d557dd6d67918250498770e40e59cfb0e77a6d7f))
* upgrade sdk version ([10f18f1](https://github.com/informatievlaanderen/organisation-registry/commit/10f18f187c624454c389d2ac5d772be1a88008b2))
* upgrade serilog ES package ([858bca6](https://github.com/informatievlaanderen/organisation-registry/commit/858bca60feb5603062fd5be4ce043bfdc06d72f3))
* upgrade servicemodel packages ([5975597](https://github.com/informatievlaanderen/organisation-registry/commit/59755974885e46ef0fbb48285693fc827aa6fea5))
* upgrade testhost and ef packages ([e1155ab](https://github.com/informatievlaanderen/organisation-registry/commit/e1155ab408e4186daa2d762fd2007347d26c1799))
* use IContextFactory in memory cache ([df6a871](https://github.com/informatievlaanderen/organisation-registry/commit/df6a8714ed8920e6eb5219cb8734cd459c6b872c))


### Reverts

* Revert "feat: upgrade brotli package" ([96e91da](https://github.com/informatievlaanderen/organisation-registry/commit/96e91da64eba584eb97cb36abd158c85ab94c33c))
* Revert "feat: upgrade serilog ES package" ([53749e0](https://github.com/informatievlaanderen/organisation-registry/commit/53749e0a464a7a1344f7509ae3d54f08b9a8ab48))

# [1.40.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.39.0...v1.40.0) (2020-04-15)


### Features

* clear sync info on success ([5ae2cae](https://github.com/informatievlaanderen/organisation-registry/commit/5ae2caeadbf3a07453db380bd8632a7c1f1fc04b))
* log ftp events ([0ea23bb](https://github.com/informatievlaanderen/organisation-registry/commit/0ea23bb05067600b19890e45fc0b0ba88b0d633f))

# [1.39.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.38.0...v1.39.0) (2020-04-10)


### Features

* log exception when kbo call fails ([68ddcb1](https://github.com/informatievlaanderen/organisation-registry/commit/68ddcb1b8be976ad6fc1a122b2d82268ce214b5b))

# [1.38.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.37.0...v1.38.0) (2020-04-10)


### Features

* provide better exception for already coupled orgs ([5a746f2](https://github.com/informatievlaanderen/organisation-registry/commit/5a746f2945ed0ba47637b8749c63bae7c413520b))

# [1.37.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.36.1...v1.37.0) (2020-04-07)


### Features

* log external ip when running kbo mutations ([9cd083e](https://github.com/informatievlaanderen/organisation-registry/commit/9cd083e571cecbeb40d53edbb91837035aba62de))
* set better defaults for logging ([80ea5ac](https://github.com/informatievlaanderen/organisation-registry/commit/80ea5ac591a12e6fc4d887422d1b8afa375b89a1))

## [1.36.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.36.0...v1.36.1) (2020-04-06)


### Bug Fixes

* copy kbo mutations dockerfile in csproj ([152d27b](https://github.com/informatievlaanderen/organisation-registry/commit/152d27b5ee57a2756a8550332d6aa28836c7fd61))

# [1.36.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.35.0...v1.36.0) (2020-04-06)


### Features

* add docker and init file ([55a6233](https://github.com/informatievlaanderen/organisation-registry/commit/55a623395c5c9f2bcf834d035d045cfc81b20b1d))

# [1.35.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.34.0...v1.35.0) (2020-04-03)


### Features

* update packages according to npm audit ([ec6dd0a](https://github.com/informatievlaanderen/organisation-registry/commit/ec6dd0a1fc9f29ddc47b48c7a0a0e6897fc44593))

# [1.34.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.33.1...v1.34.0) (2020-04-02)


### Features

* commit updated package-lock after revert ([d6957ed](https://github.com/informatievlaanderen/organisation-registry/commit/d6957ed616b253dd0051c4addc8156a19c64f560))
* lock versions with shrinkwrap ([7a57672](https://github.com/informatievlaanderen/organisation-registry/commit/7a576724ccd926cef80d927cfa69b58ce3a6c9d8))

## [1.33.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.33.0...v1.33.1) (2020-04-01)


### Bug Fixes

* don't trim spaces when deserializing events ([6b875f0](https://github.com/informatievlaanderen/organisation-registry/commit/6b875f0fed845f5883b817b228d3d1e931d66b2f))

# [1.33.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.32.0...v1.33.0) (2020-04-01)


### Bug Fixes

* use form to include disabled fields ([880d905](https://github.com/informatievlaanderen/organisation-registry/commit/880d90599bdb00cd2f268cd2115adad7f83d1295))


### Features

* update uris to acm changes of 2020-03-12 ([f896dd1](https://github.com/informatievlaanderen/organisation-registry/commit/f896dd1cd0ba8f54f56414c725ecb898229d36ec))

# [1.32.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.31.0...v1.32.0) (2020-03-27)


### Features

* show previous org name in label list after coupling with kbo ([15a8d8f](https://github.com/informatievlaanderen/organisation-registry/commit/15a8d8f7caeb6b8addf9984544f516eb903b92b1))

# [1.31.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.30.1...v1.31.0) (2020-03-25)


### Features

* refactor and add organisation tests ([d38a92d](https://github.com/informatievlaanderen/organisation-registry/commit/d38a92d5f45442c9461d361b1615bc1483388c62))

## [1.30.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.30.0...v1.30.1) (2020-03-24)


### Bug Fixes

* prevent from coupling to more than one organisation ([8353d68](https://github.com/informatievlaanderen/organisation-registry/commit/8353d68e7b0b4147bea9a148c348755f9b703fbd))

# [1.30.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.29.0...v1.30.0) (2020-03-24)


### Features

* make magda exceptions more visible ([c695e74](https://github.com/informatievlaanderen/organisation-registry/commit/c695e745ff789bd8f8795bcb1c3def29d02c9116))
* show kbo error message in exceptionz ([f150267](https://github.com/informatievlaanderen/organisation-registry/commit/f150267a6c847222f6fab9d5f20a9f15a57b3271))
* take non-sepa nr when iban and accountnr are null ([a980d33](https://github.com/informatievlaanderen/organisation-registry/commit/a980d33e993add1869f4c28f7ce8563295a001b7))

# [1.29.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.28.0...v1.29.0) (2020-03-23)


### Features

* make es tests dependant on env var ([e3a4140](https://github.com/informatievlaanderen/organisation-registry/commit/e3a41405c3a3e2901b0545bee9656727b8c6924e))
* re-add es tests ([963fd6d](https://github.com/informatievlaanderen/organisation-registry/commit/963fd6d00ac94a6a74d90320df38aafb932f5851))

# [1.28.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.27.0...v1.28.0) (2020-03-23)


### Bug Fixes

* handle legal form being removed after update ([5a9c80f](https://github.com/informatievlaanderen/organisation-registry/commit/5a9c80f2e551701a0c8819c74738e56e590ae2fd))


### Features

* don't publish info has changed when (short)name didn't change ([6c84103](https://github.com/informatievlaanderen/organisation-registry/commit/6c8410364b09ff8450df20665ebbe57dd1d81bf6))
* use account number if no iban was provided ([e21e3b9](https://github.com/informatievlaanderen/organisation-registry/commit/e21e3b9de1583e2bb81665ef5616dfd3d18f2bbc))

# [1.27.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.26.0...v1.27.0) (2020-03-20)


### Bug Fixes

* use owned instance ([730eabb](https://github.com/informatievlaanderen/organisation-registry/commit/730eabbb0ba0b876144adeb80922cc3c2cc704b2))


### Features

* add logging ([b9aaa94](https://github.com/informatievlaanderen/organisation-registry/commit/b9aaa9483f7773470738ae55d007ca462e52628a))

# [1.26.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.25.0...v1.26.0) (2020-03-20)


### Features

* add kbo sync marker event ([db10994](https://github.com/informatievlaanderen/organisation-registry/commit/db10994ff17703836f51f07f11a321a379964fc2))
* add migration to separate status from info ([8e8b2fd](https://github.com/informatievlaanderen/organisation-registry/commit/8e8b2fde716d53c48980796ac72d0601e8ca8519))
* clarify kbo sync item properties ([5bb839f](https://github.com/informatievlaanderen/organisation-registry/commit/5bb839f2fbecf1d3d2be83de1dc32d22dc2854ae))
* put limit on kbo sync ([8697d5e](https://github.com/informatievlaanderen/organisation-registry/commit/8697d5ea834e41de6d3c3626925e2471dab4b761))

# [1.25.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.24.0...v1.25.0) (2020-03-19)


### Features

* use mutex for kbo mutations fetcher ([2a4d4d0](https://github.com/informatievlaanderen/organisation-registry/commit/2a4d4d07a4211b996be21321bbe25ff2683fe505))

# [1.24.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.23.0...v1.24.0) (2020-03-18)


### Bug Fixes

* copy kbo mutations to production ([440c183](https://github.com/informatievlaanderen/organisation-registry/commit/440c183c44a6bab03fbf5ff965841ec20ba2b538))
* force build ([07760bb](https://github.com/informatievlaanderen/organisation-registry/commit/07760bb833d48a3e1f83b3b52166790c88f02f27))
* make async ([ffb26f7](https://github.com/informatievlaanderen/organisation-registry/commit/ffb26f7a9f8461bd194c385b8d06acd20e0d94ec))


### Features

* include kbo mutations in build script ([1e7609a](https://github.com/informatievlaanderen/organisation-registry/commit/1e7609a5ad8ed0e145f3a30b0bf3d22e17f79cd4))
* use IHttpClientFactory for magda calls ([d67cada](https://github.com/informatievlaanderen/organisation-registry/commit/d67cadab53cdee35f8656de7e8c14952ae4dfbb0))

# [1.23.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.22.2...v1.23.0) (2020-03-18)


### Bug Fixes

* change build to new user ([fd05169](https://github.com/informatievlaanderen/organisation-registry/commit/fd051690d6cfe23bdf53cd3ad775e2604caa83fb))
* decrease whitespace in menu when bank accounts not visible ([cc261d2](https://github.com/informatievlaanderen/organisation-registry/commit/cc261d235b819ee1eb3fa71798d6f047abbc0c88))
* use context factory ([a7288da](https://github.com/informatievlaanderen/organisation-registry/commit/a7288da2f8014e1046ad37ae2c99b4746b5d32a4))


### Features

* complete domain logic for update from kbo ([9d4d16d](https://github.com/informatievlaanderen/organisation-registry/commit/9d4d16da91011e641ee67577ac354ea3239d73fd))
* handle kbo removed events ([fb7a18f](https://github.com/informatievlaanderen/organisation-registry/commit/fb7a18fb0ff414a0d78eb672d255126eab6aac7b))
* make sure bank accounts are also fetched from magda ([cb8bc86](https://github.com/informatievlaanderen/organisation-registry/commit/cb8bc864f37448924c4b5a36a7e72caa34757c6d))
* only show couple button when allowed to edit ([bacb9cb](https://github.com/informatievlaanderen/organisation-registry/commit/bacb9cbdcd268b804ae27a08561da3d18ab50dfb))
* prevent accidental commit of personal data ([5860b41](https://github.com/informatievlaanderen/organisation-registry/commit/5860b410992a5a6d84648ad71624b3f4b4db8534))
* show external ip in developer config endpoint ([06a03b0](https://github.com/informatievlaanderen/organisation-registry/commit/06a03b0313b743daff8b0079c6987b41a629f84f))
* trim names coming from kbo ([b097a76](https://github.com/informatievlaanderen/organisation-registry/commit/b097a76a04db030a0e81290395e5b5db3cea042d))
* use factory to create ftp client ([be30bcf](https://github.com/informatievlaanderen/organisation-registry/commit/be30bcf35e9bf84e4b362430e679ffcc0a71af6b))

## [1.22.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.22.1...v1.22.2) (2020-03-16)


### Bug Fixes

* disable editing kbo locations ([c64103b](https://github.com/informatievlaanderen/organisation-registry/commit/c64103b64705c80d328d4b5da02023022e5e46fb))

## [1.22.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.22.0...v1.22.1) (2020-03-13)


### Bug Fixes

* force build ([8f7db8d](https://github.com/informatievlaanderen/organisation-registry/commit/8f7db8d814e13e9cbc26df4fc527e48340b3dcbf))

# [1.22.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.21.0...v1.22.0) (2020-03-13)


### Features

* make kbo data readonly ([64ffeb1](https://github.com/informatievlaanderen/organisation-registry/commit/64ffeb158bf523e017bc3fd2b72846b2bbc10e9a))

# [1.21.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.20.0...v1.21.0) (2020-03-12)


### Features

* allow lack of legal form ([e0df61a](https://github.com/informatievlaanderen/organisation-registry/commit/e0df61a128a0d262eaba1d8d72e1a0cd4ebbea80))
* make magda responses testable ([c2d1c1e](https://github.com/informatievlaanderen/organisation-registry/commit/c2d1c1e20367f12cbbde4e526eb90cd05cc7eba2))

# [1.20.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.19.0...v1.20.0) (2020-03-11)


### Features

* apply postel's law to magda data ([fe0d29c](https://github.com/informatievlaanderen/organisation-registry/commit/fe0d29c2ef1edc8add8a02fb4755d4725c4f26aa))

# [1.19.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.18.0...v1.19.0) (2020-03-10)


### Features

* throw if no kbo org found ([e62cdf8](https://github.com/informatievlaanderen/organisation-registry/commit/e62cdf8f3203fa664102b219f1de958d973f378a))
* use GetAwaiter ([83ca019](https://github.com/informatievlaanderen/organisation-registry/commit/83ca0198829865decc49c2ae6daa95774fceff5a))

# [1.18.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.17.0...v1.18.0) (2020-03-10)


### Bug Fixes

* remove invalid ref ([4a46ed6](https://github.com/informatievlaanderen/organisation-registry/commit/4a46ed62ca218fb738726d9720d97cc6012be45b))


### Features

* show kbo nr on info page ([0b6c526](https://github.com/informatievlaanderen/organisation-registry/commit/0b6c526d3c0aa8ac9495f5101f8b3c29d62a09c2))
* split kbo from non-kbo data in aggregate ([129e05b](https://github.com/informatievlaanderen/organisation-registry/commit/129e05be95ca4b42ae9a0c9c82e238c8f58cb8ed))

# [1.17.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.16.0...v1.17.0) (2020-03-10)


### Features

* add kbo number as prop on ES projections ([e913fdb](https://github.com/informatievlaanderen/organisation-registry/commit/e913fdba23a6cc46133977d95af5ebeb9bb3aede))
* don't add key for kbo ([bbfad04](https://github.com/informatievlaanderen/organisation-registry/commit/bbfad04a286494628d891f95ffd461bc3621f0ab))
* use kbo number prop on org ([fdf0b5b](https://github.com/informatievlaanderen/organisation-registry/commit/fdf0b5b92336dea4ab0005b3bf1448f84f12f542))

# [1.16.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.15.0...v1.16.0) (2020-03-05)


### Features

* use new kbo field for uniqueness ([e8f79c8](https://github.com/informatievlaanderen/organisation-registry/commit/e8f79c8e80909d556a946f54f748a893fed3d6d4))

# [1.15.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.14.7...v1.15.0) (2020-03-05)


### Bug Fixes

* match response models to actual response ([93a5654](https://github.com/informatievlaanderen/organisation-registry/commit/93a56545b0eeb1e493d738a31c674d07464b2a37))
* more rework from previous repo ([9e09e4a](https://github.com/informatievlaanderen/organisation-registry/commit/9e09e4a238678fd8e6939031f9c895fc20237594))
* rework coupling to kbo after copying from prev repo ([2cf4e17](https://github.com/informatievlaanderen/organisation-registry/commit/2cf4e17dd2e509a8f85fcef144ccc2b5c86f002d))
* update tests after code migration ([5dc5b59](https://github.com/informatievlaanderen/organisation-registry/commit/5dc5b59a6fb3114fc26d2ab11e577896f1a513fe))


### Features

* apply OrganisationCoupledWithKbo ([4fbc135](https://github.com/informatievlaanderen/organisation-registry/commit/4fbc1351c054f4bdb9099e8dde678a46fce7b9b7))
* don't redirect uris when requested not to ([9b53bee](https://github.com/informatievlaanderen/organisation-registry/commit/9b53bee2004ad808d8321b37190b9b3e7a958a6b))
* migrate kbo sync code from agiv repo ([56f30de](https://github.com/informatievlaanderen/organisation-registry/commit/56f30de77503bf102ccec2f8256ebe956ea16570))
* only get one legal form from kbo ([901b08a](https://github.com/informatievlaanderen/organisation-registry/commit/901b08a638072761516de3b2a038fe2e8173e33c))

## [1.14.7](https://github.com/informatievlaanderen/organisation-registry/compare/v1.14.6...v1.14.7) (2020-03-03)


### Bug Fixes

* update dockerid detection ([720d495](https://github.com/informatievlaanderen/organisation-registry/commit/720d4952fe0cf116ac0e3cae64b8fa1b6da5199e))

## [1.14.6](https://github.com/informatievlaanderen/organisation-registry/compare/v1.14.5...v1.14.6) (2020-02-25)


### Bug Fixes

* add support for format filters ([c938440](https://github.com/informatievlaanderen/organisation-registry/commit/c938440e0a127d1dbc1b72377a6b970426518b3a))
* rename request param to match with client ([56a09a6](https://github.com/informatievlaanderen/organisation-registry/commit/56a09a607baaee91fa61632b1df5b8b9a78a3dfc))

## [1.14.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.14.4...v1.14.5) (2020-02-24)


### Bug Fixes

* add missing location fields ([c6edffb](https://github.com/informatievlaanderen/organisation-registry/commit/c6edffbca0e28617336344625fbdeb1385d30bb0))

## [1.14.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.14.3...v1.14.4) (2020-02-22)


### Bug Fixes

* provide logging factory ([866a8fa](https://github.com/informatievlaanderen/organisation-registry/commit/866a8fab709ceaaa06f18c17f8e8bc316a4d22fe))

## [1.14.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.14.2...v1.14.3) (2020-02-20)


### Bug Fixes

* add missing classifications fields ([165a86e](https://github.com/informatievlaanderen/organisation-registry/commit/165a86eff4b1db636d28bb5754294874fa080c12))

## [1.14.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.14.1...v1.14.2) (2020-02-19)


### Bug Fixes

* add IsEditable placeholder ([eefd13f](https://github.com/informatievlaanderen/organisation-registry/commit/eefd13fa19ac75cf013ba0e463f3535dffdab896))

## [1.14.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.14.0...v1.14.1) (2020-02-18)


### Bug Fixes

* add missing label fields ([1fb617e](https://github.com/informatievlaanderen/organisation-registry/commit/1fb617e3cde38b824a7be9d0ca752ba67fbec445))

# [1.14.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.13.0...v1.14.0) (2020-02-18)


### Bug Fixes

* add missing bank account fields ([7b5a879](https://github.com/informatievlaanderen/organisation-registry/commit/7b5a8798ad06f38753d899c58b8d7624b0f238f1))


### Features

* use dev uris in launchSettings ([d72fa9d](https://github.com/informatievlaanderen/organisation-registry/commit/d72fa9df58e4e0d03dbde690a733b96f74a4bc79))

# [1.13.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.12.0...v1.13.0) (2020-02-17)


### Bug Fixes

* don't show inactive results in mep report ([2ec7776](https://github.com/informatievlaanderen/organisation-registry/commit/2ec7776a027674a0f2c75f99eaa336a0e8812a08))


### Features

* allow setting max retry attempts in config ([3589cb6](https://github.com/informatievlaanderen/organisation-registry/commit/3589cb68453219c79432112cd94c2136996164d6))
* log runner name ([67257fe](https://github.com/informatievlaanderen/organisation-registry/commit/67257fe64c8162721363fb4c27b63f561857f1b3))
* set ES batch size via params ([8c02d44](https://github.com/informatievlaanderen/organisation-registry/commit/8c02d446e71c0b83b43287f276deb5cccbc4a52e))

# [1.12.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.11.0...v1.12.0) (2020-02-17)


### Features

* pass original exception to ES exception ([e84b0c6](https://github.com/informatievlaanderen/organisation-registry/commit/e84b0c637fe5e87de5a0a0171ec8f8b606031ac5))

# [1.11.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.10.2...v1.11.0) (2020-02-11)


### Features

* use base64 string for Kbo cert ([0e00d22](https://github.com/informatievlaanderen/organisation-registry/commit/0e00d2265662283a45d165e40b34c6157dcf7272))

## [1.10.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.10.1...v1.10.2) (2020-02-07)


### Bug Fixes

* use the formal framework parent org ([56ed2ec](https://github.com/informatievlaanderen/organisation-registry/commit/56ed2ecb9c156bce98c1a9795d9597b7ad792122))

## [1.10.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.10.0...v1.10.1) (2020-02-03)


### Bug Fixes

* make FormalFrameworkOrganisationReport more testable ([ff4ccf4](https://github.com/informatievlaanderen/organisation-registry/commit/ff4ccf4d4a2b7d9fa189c1a898d3ad406dda205d))
* use only the currently active org classifications ([29827c9](https://github.com/informatievlaanderen/organisation-registry/commit/29827c9cfd783a3b9c32642aa6a38207cf3f0d3a))

# [1.10.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.9.2...v1.10.0) (2020-01-28)


### Bug Fixes

* force build ([8b296e1](https://github.com/informatievlaanderen/organisation-registry/commit/8b296e19e16ea8f8f22b3c8a6fa349b97a9070dd))
* increase no_output_timeout ([236e3c2](https://github.com/informatievlaanderen/organisation-registry/commit/236e3c227c9bd2ff4ed6e35cf1a43388b8568cce))


### Features

* re-enable api integration tests ([3a94e40](https://github.com/informatievlaanderen/organisation-registry/commit/3a94e40af3de723401fafae915edb049944afea9))

## [1.9.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.9.1...v1.9.2) (2020-01-10)


### Bug Fixes

* use optional guids for body mandate requests ([11d3397](https://github.com/informatievlaanderen/organisation-registry/commit/11d339704fa26474868acf42f9795f41f46a8a5f))
* use OR json options in mvc ([58e6d63](https://github.com/informatievlaanderen/organisation-registry/commit/58e6d634fea7c7ba13d66643b474311df114a11f))

## [1.9.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.9.0...v1.9.1) (2019-12-27)


### Bug Fixes

* don't nest query ([a28f77b](https://github.com/informatievlaanderen/organisation-registry/commit/a28f77bac98a82d13c6743b02c3487e7148ff96d))

# [1.9.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.8.2...v1.9.0) (2019-12-24)


### Bug Fixes

* remove hardcoded literate console logging ([1dfb24a](https://github.com/informatievlaanderen/organisation-registry/commit/1dfb24a0e10fd092561dcbdf5970011a794d10dc))


### Features

* add mutex to ftp dump ([7a5bf4c](https://github.com/informatievlaanderen/organisation-registry/commit/7a5bf4c0762e0f4fc3c36c398b04863f3933f7e9))
* add mutex to vlaanderenbenotifier ([fdac74c](https://github.com/informatievlaanderen/organisation-registry/commit/fdac74cc7b61be1992057025befaf8ace02ed6e4))

## [1.8.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.8.1...v1.8.2) (2019-12-20)

## [1.8.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.8.0...v1.8.1) (2019-12-20)


### Bug Fixes

* use OR serialization settings ([cbd9b87](https://github.com/informatievlaanderen/organisation-registry/commit/cbd9b8762dd68c2a112ca623387cc2ea2a5ec6ad))

# [1.8.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.7.0...v1.8.0) (2019-12-19)


### Bug Fixes

* make logging setup consistent, pass ILoggerFactory ([1591307](https://github.com/informatievlaanderen/organisation-registry/commit/159130755c213a7e70e5cfb0a0d457aef8449072))


### Features

* allow anonymous connection if no user provided ([37e2781](https://github.com/informatievlaanderen/organisation-registry/commit/37e2781f3aa61ecd9b19a3c3e3f03af9339a14d3))
* use mutex to prevent concurring processing in elasticsearch runner ([376f425](https://github.com/informatievlaanderen/organisation-registry/commit/376f42533b44f876457f737fa5a946fffb1f5fc8))
* use mutex to prevent concurring processing in reporting runner ([c6090b9](https://github.com/informatievlaanderen/organisation-registry/commit/c6090b977666e41bf52bce1444f2766631cf400d))

# [1.7.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.6.2...v1.7.0) (2019-12-18)


### Bug Fixes

* don't run dynamo tests unless env var is set ([387e7e2](https://github.com/informatievlaanderen/organisation-registry/commit/387e7e22e6ffe2e955a379663028befedc36bb72))


### Features

* add DistributedMutex ([eb1b876](https://github.com/informatievlaanderen/organisation-registry/commit/eb1b876f615a590f8b93b77c49856fe0b467c8fa))
* print settings on run ([9b33be5](https://github.com/informatievlaanderen/organisation-registry/commit/9b33be5287cacfdd552ea6ddb788655848e64aea))
* use mutex to prevent concurring processing ([ef0db79](https://github.com/informatievlaanderen/organisation-registry/commit/ef0db792e10eceffab369b4e3ed36ae4dd6ea0ae))

## [1.6.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.6.1...v1.6.2) (2019-12-17)


### Bug Fixes

* prevent flood of localization warnings in logging ([f592f5a](https://github.com/informatievlaanderen/organisation-registry/commit/f592f5aa11ee033631f099cac6b4b3de92e50253))

## [1.6.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.6.0...v1.6.1) (2019-12-16)


### Bug Fixes

* push scheduler to production ([fe6e5ad](https://github.com/informatievlaanderen/organisation-registry/commit/fe6e5ad1e9a2ffedb2b82a54add88e97906e794c))

# [1.6.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.5.1...v1.6.0) (2019-12-16)


### Features

* add scheduler to docker build ([8419123](https://github.com/informatievlaanderen/organisation-registry/commit/841912392ff76ed009b996e7d850e97daabb9df8))

## [1.5.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.5.0...v1.5.1) (2019-12-13)


### Bug Fixes

* configure logging to provide ILoggerFactory sooner ([0007d34](https://github.com/informatievlaanderen/organisation-registry/commit/0007d34c1f4db89a07fa8e5613ba6b4338a5389e))
* copy any files in workspace ([cc3625f](https://github.com/informatievlaanderen/organisation-registry/commit/cc3625f68b68ff20fe0a610025509a18d6ced7c2))
* create semver file manually ([46c832b](https://github.com/informatievlaanderen/organisation-registry/commit/46c832be4eda2304e9db54ae575e600424a8529d))
* create workspace dir ([97a0e17](https://github.com/informatievlaanderen/organisation-registry/commit/97a0e170c6c61bfcfdea32d52ef2a8a5a62cfa44))
* use correct syntax ([f006587](https://github.com/informatievlaanderen/organisation-registry/commit/f006587c071bd76be5e55db3f7cbad72402f6a2d))

# [1.5.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.4.0...v1.5.0) (2019-12-13)


### Features

* default log levels to Information ([855578b](https://github.com/informatievlaanderen/organisation-registry/commit/855578bc76b33df23d5222b43c95101a44993689))

# [1.4.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.3.5...v1.4.0) (2019-12-12)


### Features

* add scheduler image ([272252e](https://github.com/informatievlaanderen/organisation-registry/commit/272252ed3659320c2b9fbab216684320f5ab90f2))

## [1.3.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.3.4...v1.3.5) (2019-12-11)


### Bug Fixes

* rename roles consistently ([9abae8b](https://github.com/informatievlaanderen/organisation-registry/commit/9abae8b8778b477756c12a129929c27031179587))

## [1.3.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.3.3...v1.3.4) (2019-12-10)


### Bug Fixes

* add missing kboNumber form control ([53a81f2](https://github.com/informatievlaanderen/organisation-registry/commit/53a81f203e672ab95926b79a776c6c2ce9b2a58c))

## [1.3.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.3.2...v1.3.3) (2019-12-09)


### Bug Fixes

* redirect using $http_host ([c6b76db](https://github.com/informatievlaanderen/organisation-registry/commit/c6b76dba19d68d5f8b6755bf09c9e7d19c7c5a7d))

## [1.3.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.3.1...v1.3.2) (2019-12-06)


### Bug Fixes

* coalesce empty string for FormalFrameworkName ([6d0bd70](https://github.com/informatievlaanderen/organisation-registry/commit/6d0bd70a5e584f2f0ec4cf0d3204f83d883d9516))

## [1.3.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.3.0...v1.3.1) (2019-12-06)


### Bug Fixes

* use serilog values for logging ([28c3b85](https://github.com/informatievlaanderen/organisation-registry/commit/28c3b8507685124c1ff2f1d0fafa9d3a914e806a))

# [1.3.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.2.0...v1.3.0) (2019-12-06)


### Features

* also oic exception log to logger ([ab72bf6](https://github.com/informatievlaanderen/organisation-registry/commit/ab72bf6733adf2c5a7d9112e423ed388dd35a874))

# [1.2.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.1.1...v1.2.0) (2019-12-06)


### Features

* increase log level ([9b65709](https://github.com/informatievlaanderen/organisation-registry/commit/9b65709f06fa2cfe73adc3a127e88dd1029f1ed2))
* provide more info on oic exchange failure ([056115d](https://github.com/informatievlaanderen/organisation-registry/commit/056115d3f9a2415924092e7969d134a641325a79))

## [1.1.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.1.0...v1.1.1) (2019-12-06)


### Bug Fixes

* push docs to nuget DC-24 ([937d911](https://github.com/informatievlaanderen/organisation-registry/commit/937d911d81b4b4817b1f5e014840e7650611ea3a))
* rename listview ([1ac6fb6](https://github.com/informatievlaanderen/organisation-registry/commit/1ac6fb6ac5edabbd47a7f92dc4e5d1889af1c969))

# [1.1.0](https://github.com/informatievlaanderen/organisation-registry/compare/v1.0.6...v1.1.0) (2019-12-03)


### Bug Fixes

* add paket.template for public api DC-24 ([fad7259](https://github.com/informatievlaanderen/organisation-registry/commit/fad72598d0c3b80018b18a25553c5fe17bcd3b78))
* add paket.template for public api DC-24 ([20d4971](https://github.com/informatievlaanderen/organisation-registry/commit/20d4971e11cc7a78c5da3f823e65aadf25c01f13))
* push docker containers to production ([f9b344f](https://github.com/informatievlaanderen/organisation-registry/commit/f9b344f775e314e2c00708cc26ac983f8f5c682e))


### Features

* dockerize AgentschapZorgEnGezondheid.FtpDump DC-7 ([fbbc877](https://github.com/informatievlaanderen/organisation-registry/commit/fbbc87702ec0e860695f86f0743260c6c19b24ba))
* dockerize ElasticSearch.Projections DC-9 ([15d7f0b](https://github.com/informatievlaanderen/organisation-registry/commit/15d7f0b96ce8bda71146c8e80e6f1c10e090e2a9))
* dockerize Projections.Delegations DC-10 ([e4787d3](https://github.com/informatievlaanderen/organisation-registry/commit/e4787d3de858681593de72e2e63feff5cabbbb27))
* dockerize Projections.Reporting DC-11 ([a63ba9a](https://github.com/informatievlaanderen/organisation-registry/commit/a63ba9a0a26b76526f6835e8f02d4319a5a589d5))
* dockerize VlaanderenBeNotifier DC-8 ([77d364e](https://github.com/informatievlaanderen/organisation-registry/commit/77d364e86bd2bc1d7bd83abddfdc7a44a6bd2088))

## [1.0.6](https://github.com/informatievlaanderen/organisation-registry/compare/v1.0.5...v1.0.6) (2019-12-03)


### Bug Fixes

* use correct header names ([e622c42](https://github.com/informatievlaanderen/organisation-registry/commit/e622c42330441b0529b7b209fcf527f9144ea9b2))

## [1.0.5](https://github.com/informatievlaanderen/organisation-registry/compare/v1.0.4...v1.0.5) (2019-12-03)


### Bug Fixes

* use correct api url ([c49bfb8](https://github.com/informatievlaanderen/organisation-registry/commit/c49bfb8a01816e932a8fc4c636bcb30eb4a5ee05))

## [1.0.4](https://github.com/informatievlaanderen/organisation-registry/compare/v1.0.3...v1.0.4) (2019-12-03)


### Bug Fixes

* correct title before angular loads ([92dc130](https://github.com/informatievlaanderen/organisation-registry/commit/92dc130e20a38f9a491dbd6e2e9f6fb4a02939d7))

## [1.0.3](https://github.com/informatievlaanderen/organisation-registry/compare/v1.0.2...v1.0.3) (2019-12-02)


### Bug Fixes

* use 9xxx port range ([b882889](https://github.com/informatievlaanderen/organisation-registry/commit/b8828897100dc8fd9803ddc3f6a74346a82cf7a8))

## [1.0.2](https://github.com/informatievlaanderen/organisation-registry/compare/v1.0.1...v1.0.2) (2019-12-02)


### Bug Fixes

* dont push non existent docker images ([0cbe6c0](https://github.com/informatievlaanderen/organisation-registry/commit/0cbe6c0add7c8a8274b9dc85e3443e1e169d07c9))

## [1.0.1](https://github.com/informatievlaanderen/organisation-registry/compare/v1.0.0...v1.0.1) (2019-12-02)


### Bug Fixes

* dont push non existent nugets ([6a33912](https://github.com/informatievlaanderen/organisation-registry/commit/6a339127e77b9b6c21a8f68b5bb3ac546e686db6))

# 1.0.0 (2019-12-02)


### Bug Fixes

* add circleci support ([92ba7e3](https://github.com/informatievlaanderen/organisation-registry/commit/92ba7e39775744717dbcfcbcc1c06a2226735c9d))
* add json compact serilog ([ec81271](https://github.com/informatievlaanderen/organisation-registry/commit/ec8127198b000231edb45d3bcbe319b4dcad3d2f))
* add missing values for tests ([8555520](https://github.com/informatievlaanderen/organisation-registry/commit/85555201e1b8f9a0de92beb715b253cdbde4c164))
* copy appsettings ([83155fa](https://github.com/informatievlaanderen/organisation-registry/commit/83155faae9e3c94fcf931ef1e12dd35ddcb9defe))
* make sure Url.Action still works ([80c0177](https://github.com/informatievlaanderen/organisation-registry/commit/80c01776a02804f0e57f0fd532eaa2dd7794c25e))
* only build api and site ([1090e3d](https://github.com/informatievlaanderen/organisation-registry/commit/1090e3d38dea520cda4c7aed28d9dbd126d852e4))
* point to correct default api endpoint ([58b87f9](https://github.com/informatievlaanderen/organisation-registry/commit/58b87f932e9186412f32d6c1fda6e933348e02ba))
* redirect oic to hash oic ([d468208](https://github.com/informatievlaanderen/organisation-registry/commit/d468208238271680802b04e10b95381cdeaa5d4f))
* redirect to idp on auth request ([1e2da40](https://github.com/informatievlaanderen/organisation-registry/commit/1e2da407f6f303240b6f1c1886ad50a6bfe0f004))
* remap port of sql server ([9d15098](https://github.com/informatievlaanderen/organisation-registry/commit/9d1509830f57d04ac5b5edacc242aa4ad5b71261))
* remove unnecessary comma ([edfe11b](https://github.com/informatievlaanderen/organisation-registry/commit/edfe11b9409ed4d865d717f22c1f49d71bf68c0e))
* rename ef context ([c8151e3](https://github.com/informatievlaanderen/organisation-registry/commit/c8151e3657d8a89f5a60425763b370a13d1954f5))
* require appsettings ([1db0710](https://github.com/informatievlaanderen/organisation-registry/commit/1db0710b67e99b8c0b3b7637d002b7846dd50eb8))
* run sql on default port ([bd60593](https://github.com/informatievlaanderen/organisation-registry/commit/bd6059385070a7f0d03dca46f139ed99086be6f4))
* run tests against localhost ([0ba8bf1](https://github.com/informatievlaanderen/organisation-registry/commit/0ba8bf124a5d37310e368bbe364f504419570878))
* see if build works without pack ([bd4f40a](https://github.com/informatievlaanderen/organisation-registry/commit/bd4f40a54f56197eb589aec2b3589d364defaeac))
* see if build works without tests ([df5f0c8](https://github.com/informatievlaanderen/organisation-registry/commit/df5f0c8b82c6586d2bec0f8cd76e7b9f7fd5a070))
* title is Wegwijs ([eda763a](https://github.com/informatievlaanderen/organisation-registry/commit/eda763af91313e9b2ecb4e3581843044bedc9726))
* use different connstrings for fixtures ([babddd0](https://github.com/informatievlaanderen/organisation-registry/commit/babddd06712016e7b184c1687453b40eb84d3dec))
* use hasAnyOfRoles ([14d54c4](https://github.com/informatievlaanderen/organisation-registry/commit/14d54c480fcc0ef63209bec676a5565be47f7a40))
* use local docker db as default ([41da3db](https://github.com/informatievlaanderen/organisation-registry/commit/41da3db76489d9b1b9a63e1cbb3329cfb72117b4))
* use nullable GUIDs for optional values ([d756739](https://github.com/informatievlaanderen/organisation-registry/commit/d756739cd24a0373db4ed5bd74e5937b3136f64e))
* use staging uris as default ([15d9d6c](https://github.com/informatievlaanderen/organisation-registry/commit/15d9d6ce0f5e9de69e03ae4f9834b48ed87c27e9))


### Features

* add agentschap zorg en gezondheid ([bf77a0b](https://github.com/informatievlaanderen/organisation-registry/commit/bf77a0bd9b34ea640e153e753f8cce3ba27b24df))
* add api ([7289d19](https://github.com/informatievlaanderen/organisation-registry/commit/7289d19ad57ad2e7eaff12984ae91819490a53ff))
* add command timeout ([58348f7](https://github.com/informatievlaanderen/organisation-registry/commit/58348f7c88097174bac5193a7652c12976b23220))
* add compensating action runner, not in sln! ([62423a8](https://github.com/informatievlaanderen/organisation-registry/commit/62423a84b8720b66e04c8683aecfbdfa9e77a5f1))
* add configuration db ([511a8f8](https://github.com/informatievlaanderen/organisation-registry/commit/511a8f8fe79fc4a0118b5f97cae65129d816dbb4))
* add default cors ([143ef58](https://github.com/informatievlaanderen/organisation-registry/commit/143ef58734af15df85cac9b7f7cee2b04ecba4ed))
* add default datadog settings ([77d0f3b](https://github.com/informatievlaanderen/organisation-registry/commit/77d0f3bac1d733ae4696e74e674ce32432de8d54))
* add delegation projections ([5c70117](https://github.com/informatievlaanderen/organisation-registry/commit/5c7011711956e9914ae6c1de74047ac166ae7304))
* add domain ([b913220](https://github.com/informatievlaanderen/organisation-registry/commit/b913220394ecec959f9b9ea405c844f708f967ac))
* add elasticsearch ([e4434bf](https://github.com/informatievlaanderen/organisation-registry/commit/e4434bf8277bb1dca6369d5adb4a8b364eef9a2c))
* add es projections ([f61c4ca](https://github.com/informatievlaanderen/organisation-registry/commit/f61c4cabf89c4501e0513e9757050530f7c41a88))
* add event rewriter, not in sln! ([2164dd0](https://github.com/informatievlaanderen/organisation-registry/commit/2164dd0881e46b69310640a979ff69d48a6d8a7e))
* add file splitter ([70caa4b](https://github.com/informatievlaanderen/organisation-registry/commit/70caa4b492579ae2c6c18395962a88781a8ea140))
* add infrastructure ([803e7e6](https://github.com/informatievlaanderen/organisation-registry/commit/803e7e6b66a939dc4823dbd2bf69487f7c17abff))
* add magda wcf ([607e132](https://github.com/informatievlaanderen/organisation-registry/commit/607e132a1e24755a321d9253a7842436a1d55a6d))
* add reporting projections ([355a4bb](https://github.com/informatievlaanderen/organisation-registry/commit/355a4bbf011f4a2c52dcd14e3886a55e97ffac04))
* add sql projection tables ([96a9a5d](https://github.com/informatievlaanderen/organisation-registry/commit/96a9a5deceff68a9d58c2f14f0d88147ecad361d))
* add tests ([eaede7f](https://github.com/informatievlaanderen/organisation-registry/commit/eaede7f7cb830aabb7fd631e2f3818542cb39c9a))
* add ui ([b7069b5](https://github.com/informatievlaanderen/organisation-registry/commit/b7069b58c92a0740beee05ab577d41da7ce3e0cb))
* add upgrader for namespace move ([d62fde8](https://github.com/informatievlaanderen/organisation-registry/commit/d62fde86b674118be87b421920f320399b5cc023))
* add vlaanderen be notifier ([30e0284](https://github.com/informatievlaanderen/organisation-registry/commit/30e028485b520046ee6b29ba17627e0c9fee62fe))
* developer is always 'in role' ([0f17c3d](https://github.com/informatievlaanderen/organisation-registry/commit/0f17c3de8e5efa22fde5b69e231f93bcf2997b4b))
* remove appInsights ([bfd9053](https://github.com/informatievlaanderen/organisation-registry/commit/bfd9053f30358e4c662da5e9db743b7100c9e9e2))
* remove unused AuthSettings ([caa77bc](https://github.com/informatievlaanderen/organisation-registry/commit/caa77bc6c6298b4c34799de51bb2ed7e6086b651))
* serialize events by full name ([456b11f](https://github.com/informatievlaanderen/organisation-registry/commit/456b11ff83d301093f9ed7c3a78c9f72b907f047))
* use empty cert when configured cert can't be found ([474b77f](https://github.com/informatievlaanderen/organisation-registry/commit/474b77f91eb64d361af418e3d60815ff0e30f620))
