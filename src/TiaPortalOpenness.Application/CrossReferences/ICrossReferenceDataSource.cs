namespace TiaPortalOpenness.Application.CrossReferences;

public interface ICrossReferenceDataSource
{
    Task<IReadOnlyList<EngineeringTreeNode>> LoadProjectTreeAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<EngineeringTreeNode>> LoadDataBlockMembersAsync(
        IReadOnlyCollection<string> dataBlockIds,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<CrossReferenceRow>> GetCrossReferencesAsync(
        IReadOnlyCollection<string> sourcePaths,
        CancellationToken cancellationToken);
}

public interface ICrossReferenceExporter
{
    Task ExportAsync(
        string filePath,
        IReadOnlyCollection<CrossReferenceRow> rows,
        CancellationToken cancellationToken);
}
