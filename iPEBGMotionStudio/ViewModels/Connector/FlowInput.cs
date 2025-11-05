namespace iPEBGMotionStudio.ViewModels;

public class FlowInput : FlowInputOutput
{
    public override IoTypes IoType => IoTypes.Input;

    public FlowInput(string id)
    {
        ParentId = id;
        ConnectorPosition = Nodify.ConnectorPosition.Top;
    }

    public FlowInput(string name, string id) : this(id)
    {
        IoName = name;
    }
}
