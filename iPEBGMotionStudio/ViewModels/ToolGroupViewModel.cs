using iPEBGMotionStudio.Models;

namespace iPEBGMotionStudio.ViewModels;

public class ToolGroupViewModel : ToolViewModel
{
    public Size GroupSize { get; set; }

    public override string Title => "工具组";

    public override ToolTypes ToolType => ToolTypes.GroupTool;
}
