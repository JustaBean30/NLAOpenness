# Siemens Openness version policy

## Mandatory rule

A Siemens Openness adapter must not be implemented until one exact TIA Portal version has been selected.

The adapter implementation must record:

1. TIA Portal version and update level.
2. Exact Siemens assembly names and file versions.
3. Official Siemens document title and revision.
4. Relevant chapter for every implemented capability.
5. Runtime prerequisites, permissions and license conditions documented by Siemens.

## Prohibited

- Mixing APIs from different TIA Portal versions.
- Guessing namespaces, classes, methods, properties, events or interfaces.
- Copying implementation details from third-party sources as authoritative API documentation.
- Adding a fake Siemens adapter merely to make the solution compile.
