using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class WorkInfos
{
    public object Icon { get; set; }

    public string Title { get; set; }
    public WorkTypes WorkType { get; set; }

    public List<string> Input { get; } = [];

    public List<string> Output { get; } = [];

    public WorkInfos()
    {
    }

    public WorkInfos(string title, WorkTypes type)
    {
        Title = title;
        WorkType = type;
    }
}
