using Nodify;

namespace iPEBGMotionStudio.ViewModels;

public class FlowInput : FlowInputOutput
{
    public override IoTypes IoType => IoTypes.Input;

    public FlowInput(string id, ConnectorPosition position = ConnectorPosition.Left)
    {
        ParentId = id;
        IoPosition = position;
    }

    public FlowInput(string name, string id, ConnectorPosition position = ConnectorPosition.Left) : this(id, position)
    {
        IoName = name;
    }
}
