using iPEBGMotionStudio.Models;
using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class ToolInfoViewModel
{
    public object Icon { get; set; }

    public string Title { get; set; }
    public ToolTypes Type { get; set; }

    public List<string> Input { get; } = [];

    public List<string> Output { get; } = [];

    public ToolInfoViewModel()
    {
    }

    public ToolInfoViewModel(string title, ToolTypes type)
    {
        Title = title;
        Type = type;
    }
}
