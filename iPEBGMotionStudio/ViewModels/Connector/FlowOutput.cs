using Nodify;
namespace iPEBGMotionStudio.ViewModels;

public class FlowOutput : FlowInputOutput
{
    public override IoTypes IoType => IoTypes.Output;

    public FlowOutput(string id, ConnectorPosition position = ConnectorPosition.Bottom)
    {
        ParentId = id;
        IoPosition = position;
    }

    public FlowOutput(string name, string id, ConnectorPosition position = ConnectorPosition.Bottom) : this(id, position)
    {
        IoName = name;
    }
}
