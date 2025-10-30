namespace iPEBGMotionStudio.ViewModels;

public class ValueOutput : ValueInputOutput
{
    public override IoTypes IoType => IoTypes.Output;

    public ValueOutput()
    {
        Observers.WhenAdded(connector =>
        {
            if (connector.ParaType == paraType)
            {
                connector.ParaValue = ParaValue;
            }
        });
    }

    /// <summary> 构造一个新的 ConnectorViewModel。 </summary>
    public ValueOutput(string name, ParaTypes paraType, Guid parent) : this()
    {
        ParaName = name;
        ParaType = paraType;
        ParentId = parent;
        SetDefaultValue();
    }
}
