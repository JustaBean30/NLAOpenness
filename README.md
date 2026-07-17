# TiaPortalOpenness

Engineering Automation toolkit for Siemens TIA Portal Openness using C#/.NET.

## Status

Initial architecture scaffold. No Siemens Openness API call is included until the target TIA Portal version is explicitly selected and verified against the official Siemens documentation.

## Version gate

Before adding a Siemens adapter, define the target version in `docs/version-policy.md` and reference only the matching Siemens assemblies and documentation.

## Planned architecture

- `src/TiaPortalOpenness.Domain`
- `src/TiaPortalOpenness.Application`
- `src/TiaPortalOpenness.Infrastructure`
- `src/TiaPortalOpenness.Cli`
- `tests/TiaPortalOpenness.UnitTests`

## Source policy

Only official Siemens sources are accepted for Openness API implementation:

- TIA Portal Openness documentation
- Siemens Industry Online Support
- Siemens Developer Portal
- TIA Portal Help
- Official Siemens manuals
