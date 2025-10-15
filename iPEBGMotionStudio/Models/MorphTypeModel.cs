namespace iPEBGMotionStudio.Models;

public class MorphTypeModel
{
    public string Name { get; set; }

    public MorphTypes MorphType { get; set; }

    public MorphTypeModel()
    {

    }

    public MorphTypeModel(string name, MorphTypes type)
    {
        Name = name;
        MorphType = type;
    }


    public override string ToString()
    {
        return $"{MorphType}({Name})";
    }
}



