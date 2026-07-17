namespace TiaPortalOpenness.Application.CrossReferences;

public sealed record CrossReferenceRow(
    string SourcePath,
    string SourceType,
    string ReferenceObject,
    string ReferenceType,
    string Access,
    string Location,
    string? Device,
    string? Block);
