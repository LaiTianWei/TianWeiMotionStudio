namespace iPEBGMotionStudio.ViewModels;

public class ValueInput : ValueInputOutput
{
    public override IoTypes IoType => IoTypes.Input;

    public ValueInput()
    {
        Observers.WhenAdded(connector =>
        {
            if (connector.ParaType == paraType)
            {
                connector.ParaValue = ParaValue;
            }
        });
        ConnectorPosition = Nodify.ConnectorPosition.Left;
    }


    /// <summary> 构造一个新的 ConnectorViewModel。 </summary>
    public ValueInput(string name, ParaTypes paraType, string parent) : this()
    {
        ParaName = name;
        ParaType = paraType;
        ParentId = parent;
        SetDefaultValue();
    }
}
