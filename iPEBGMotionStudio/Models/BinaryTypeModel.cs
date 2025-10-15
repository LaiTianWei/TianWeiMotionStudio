namespace iPEBGMotionStudio.Models;


public class BinaryTypeModel
{
    public string Name { get; set; }

    public BinaryTypes BinaryType { get; set; }

    public BinaryTypeModel()
    {

    }

    public BinaryTypeModel(BinaryTypes type)
    {
        BinaryType = type;
    }

    public BinaryTypeModel(string name, BinaryTypes type)
    {
        Name = name;
        BinaryType = type;
    }


    public override string ToString()
    {
        if (string.IsNullOrEmpty(Name))
        {
            return $"{BinaryType}";
        }
        return $"{BinaryType}({Name})";
    }
}
