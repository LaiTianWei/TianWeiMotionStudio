namespace iPEBGMotionStudio.ViewModels;

public class FlowInput : FlowInputOutput
{
    public override IoTypes IoType => IoTypes.Input;

    public FlowInput(Guid id)
    {
        ParentId = id;
    }
}
