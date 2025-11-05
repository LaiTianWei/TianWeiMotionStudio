namespace iPEBGMotionStudio.ViewModels;

public class FlowOutput : FlowInputOutput
{
    public override IoTypes IoType => IoTypes.Output;

    public FlowOutput(string id)
    {
        ParentId = id;
        ConnectorPosition = Nodify.ConnectorPosition.Bottom;
    }

    public FlowOutput(string name, string id) : this(id)
    {
        IoName = name;
    }
}
