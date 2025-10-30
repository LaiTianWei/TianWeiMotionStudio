namespace iPEBGMotionStudio.ViewModels;

public class ValueTransition : Connection
{

    public ValueTransition(ValueInputOutput from, ValueInputOutput to)
    {
        GenerateStroke();
        Source = from;
        Target = to;
    }

}
