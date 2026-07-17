using TiaPortalOpenness.Application.CrossReferences;

namespace TiaPortalOpenness.Infrastructure.CrossReferences;

public sealed class DemoCrossReferenceDataSource : ICrossReferenceDataSource
{
    private static readonly EngineeringTreeNode[] DataBlocks =
    [
        new("db-process", "DB_Process", "PLC_1/Program blocks/DB_Process", EngineeringNodeKind.DataBlock, "Global DB", []),
        new("db-drive", "DB_Drive", "PLC_1/Program blocks/DB_Drive", EngineeringNodeKind.DataBlock, "Global DB", [])
    ];

    public Task<IReadOnlyList<EngineeringTreeNode>> LoadProjectTreeAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        EngineeringTreeNode root = new(
            "project-demo",
            "DemoProject",
            "DemoProject",
            EngineeringNodeKind.Project,
            null,
            [
                new(
                    "plc-1",
                    "PLC_1",
                    "DemoProject/PLC_1",
                    EngineeringNodeKind.Device,
                    "S7 PLC",
                    [
                        new(
                            "program-blocks",
                            "Program blocks",
                            "DemoProject/PLC_1/Program blocks",
                            EngineeringNodeKind.Folder,
                            null,
                            DataBlocks)
                    ])
            ]);

        return Task.FromResult<IReadOnlyList<EngineeringTreeNode>>([root]);
    }

    public Task<IReadOnlyList<EngineeringTreeNode>> LoadDataBlockMembersAsync(
        IReadOnlyCollection<string> dataBlockIds,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = new List<EngineeringTreeNode>();

        if (dataBlockIds.Contains("db-process"))
        {
            result.Add(new(
                "db-process",
                "DB_Process",
                "DB_Process",
                EngineeringNodeKind.DataBlock,
                "Global DB",
                [
                    new(
                        "db-process-motor",
                        "Motor",
                        "DB_Process.Motor",
                        EngineeringNodeKind.Struct,
                        "Struct",
                        [
                            new("db-process-motor-start", "Start", "DB_Process.Motor.Start", EngineeringNodeKind.Tag, "Bool", []),
                            new("db-process-motor-speed", "Speed", "DB_Process.Motor.Speed", EngineeringNodeKind.Tag, "Real", [])
                        ]),
                    new("db-process-ready", "Ready", "DB_Process.Ready", EngineeringNodeKind.Tag, "Bool", [])
                ]));
        }

        if (dataBlockIds.Contains("db-drive"))
        {
            result.Add(new(
                "db-drive",
                "DB_Drive",
                "DB_Drive",
                EngineeringNodeKind.DataBlock,
                "Global DB",
                [
                    new("db-drive-frequency", "Frequency", "DB_Drive.Frequency", EngineeringNodeKind.Tag, "Real", []),
                    new("db-drive-fault", "Fault", "DB_Drive.Fault", EngineeringNodeKind.Tag, "Bool", [])
                ]));
        }

        return Task.FromResult<IReadOnlyList<EngineeringTreeNode>>(result);
    }

    public Task<IReadOnlyList<CrossReferenceRow>> GetCrossReferencesAsync(
        IReadOnlyCollection<string> sourcePaths,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var rows = sourcePaths.SelectMany(path => new[]
        {
            new CrossReferenceRow(path, "DB member", "Main", "Used by", "Read", "Network 1", "PLC_1", "OB1"),
            new CrossReferenceRow(path, "DB member", "DriveControl", "Used by", "Write", "Network 4", "PLC_1", "FB20")
        }).ToArray();

        return Task.FromResult<IReadOnlyList<CrossReferenceRow>>(rows);
    }
}
