# Changelog

## v2.4.0 - 2026-12-02

### What's Changed

* Bump Microsoft.NET.Test.Sdk from 18.11.0 to 18.12.0 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/33
* chore(deps): bump actions/create-github-app-token from 3.3.0 to 3.4.0 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/35
* chore(deps): bump stefanzweifel/changelog-updater-action from 1.12.0 to 1.13.3 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/34
* ci: add a ci job that sums up the pull request checks by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/36
* feat: update team API tokens by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/37
* feat: upgrade and rotate the DKIM key of a domain by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/38
* feat: manage the custom tracking domain of a project by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/39
* feat: support inbound malware quarantine, unmatched action and complaint rate by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/41
* feat: manage the inbound rules of a route by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/42

**Full Changelog**: https://github.com/lettermint/lettermint-dotnet/compare/v2.3.0...v2.4.0

## v2.3.0 - 2026-10-30

### What's Changed

* feat: add the inbound.rejected webhook event by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/29
* feat: manage project API tokens by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/30
* feat: manage team API tokens by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/31

**Full Changelog**: https://github.com/lettermint/lettermint-dotnet/compare/v2.2.0...v2.3.0

## v2.2.0 - 2026-10-23

### What's Changed

* Bump xunit.runner.visualstudio from 4.0.0 to 4.0.1 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/19
* Bump Microsoft.NET.Test.Sdk from 18.10.1 to 18.11.0 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/18
* feat: add messages resend by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/20
* feat: add per-email idempotency keys to batch send by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/21
* chore(deps): bump actions/create-github-app-token from 3.2.0 to 3.3.0 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/24
* feat: add webhook delivery retry by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/23
* feat: add team invites by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/25
* feat: add team role management by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/26
* feat: add team member removal and a project filter for the member list by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/27

**Full Changelog**: https://github.com/lettermint/lettermint-dotnet/compare/v2.1.0...v2.2.0

## v2.1.0 - 2026-10-11

### What's Changed

* feat: add AnalyticsPagesAsync, RetryAfter on server errors and the latest API types by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/17

**Full Changelog**: https://github.com/lettermint/lettermint-dotnet/compare/v2.0.1...v2.1.0

## v2.0.1 - 2026-10-04

This release fixes a flaky test that prevented the release of v2.0.0 - no changes.

### What's Changed

* test: use a new HttpListener for each loopback port attempt by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/16

**Full Changelog**: https://github.com/lettermint/lettermint-dotnet/compare/v2.0.0...v2.0.1

## v1.2.0 - 2026-10-01

### What's Changed

* Bump Microsoft.NET.Test.Sdk from 17.14.1 to 18.10.0 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/5
* Bump xunit.runner.visualstudio from 3.1.4 to 4.0.0 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/2
* Use the SDK release bot for changelog updates by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/6
* Bump Microsoft.NET.Test.Sdk from 18.10.0 to 18.10.1 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/8
* chore(deps): bump actions/create-github-app-token from 2.2.2 to 3.2.0 by @dependabot[bot] in https://github.com/lettermint/lettermint-dotnet/pull/7
* Read the release bot identity from GitHub by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/9
* feat(api): add sandbox delivery contracts by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/10
* chore(codegen): read OpenAPI specifications outside the SDK by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/11
* feat(api): add analytics and project report forwarding by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/12
* fix(contract): expose inbound route domains and remove private metadata by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/13

### New Contributors

* @dependabot[bot] made their first contribution in https://github.com/lettermint/lettermint-dotnet/pull/5

**Full Changelog**: https://github.com/lettermint/lettermint-dotnet/compare/v1.1.0...v1.2.0

## v1.1.0 - 2026-09-14

### What's Changed

* feat: add typed message tags by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/3
* chore: add all team as code owners by @bjarn in https://github.com/lettermint/lettermint-dotnet/pull/4

### New Contributors

* @bjarn made their first contribution in https://github.com/lettermint/lettermint-dotnet/pull/3

**Full Changelog**: https://github.com/lettermint/lettermint-dotnet/compare/v1.0.0...v1.1.0

## v1.0.0 - 2026-09-07

- Add the initial Lettermint SDK.

**Full Changelog**: https://github.com/lettermint/lettermint-dotnet/commits/v1.0.0

## Unreleased
