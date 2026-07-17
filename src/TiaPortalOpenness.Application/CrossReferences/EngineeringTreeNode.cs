namespace TiaPortalOpenness.Application.CrossReferences;

public enum EngineeringNodeKind
{
    Project,
    Device,
    Folder,
    DataBlock,
    Struct,
    Tag
}

public sealed record EngineeringTreeNode(
    string Id,
    string Name,
    string FullPath,
    EngineeringNodeKind Kind,
    string? DataType,
    IReadOnlyList<EngineeringTreeNode> Children);
