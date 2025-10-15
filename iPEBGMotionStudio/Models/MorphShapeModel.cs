namespace iPEBGMotionStudio.Models;

public class MorphShapeModel
{
    public string Name { get; set; }

    public MorphShapes MorphShape { get; set; }

    public MorphShapeModel()
    {

    }

    public MorphShapeModel(string name, MorphShapes type)
    {
        Name = name;
        MorphShape = type;
    }


    public override string ToString()
    {
        return $"{MorphShape}({Name})";
    }
}

