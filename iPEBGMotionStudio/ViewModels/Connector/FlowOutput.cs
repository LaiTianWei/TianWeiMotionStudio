namespace iPEBGMotionStudio.ViewModels;

public class FlowOutput : FlowInputOutput
{
    public override IoTypes IoType => IoTypes.Output;

    public FlowOutput(Guid id)
    {
        ParentId = id;
    }

    public FlowOutput(string name, Guid id)
    {
        IoName = name;
        ParentId = id;
    }
}
