namespace iPEBGMotionStudio.Models;

[Serializable]
public class FilterModel
{
    public string Name { get; set; }

    public FilterTypes FilterType { get; set; }

    public FilterModel()
    {

    }

    public FilterModel(string name, FilterTypes type)
    {
        Name = name;
        FilterType = type;
    }


    public override string ToString()
    {
        return $"{FilterType}({Name})";
    }
}
