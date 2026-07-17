# NLAOpenness

Engineering Automation toolkit for Siemens TIA Portal Openness using C#/.NET.

## Current feature

The WPF desktop contains a DB explorer workflow with multi-select project and member trees, a tabular result view and Excel export. The current data source is a demo adapter so the UI can be reviewed without TIA Portal.

## Version gate

A Siemens adapter must target one exact TIA Portal version and use only the matching official Siemens documentation and assemblies. Unverified APIs and cross-version API mixing are prohibited.

## Solution

- `src/TiaPortalOpenness.Domain`
- `src/TiaPortalOpenness.Application`
- `src/TiaPortalOpenness.Infrastructure`
- `src/TiaPortalOpenness.Cli`
- `src/TiaPortalOpenness.Desktop`
- `tests/TiaPortalOpenness.UnitTests`
