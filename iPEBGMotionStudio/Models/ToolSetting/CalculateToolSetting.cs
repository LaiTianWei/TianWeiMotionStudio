namespace iPEBGMotionStudio.Models.ToolSetting;

public class OperationFunctions
{
    public const string Add = "加";
    public const string Sub = "减";
    public const string Mul = "乘";
    public const string Dev = "除";
}

[Serializable]
public class CalculateToolSetting : ToolSetting
{
    public string Function = OperationFunctions.Add;
    public int ResultDecimalDigits = 2;
}
