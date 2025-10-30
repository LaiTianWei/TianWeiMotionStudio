namespace iPEBGMotionStudio.ViewModels;

public class FlowTransition : Connection
{
    public FlowTransition(FlowInputOutput from, FlowInputOutput to)
    {
        GenerateStroke();
        Source = from;
        Target = to;
    }
}
