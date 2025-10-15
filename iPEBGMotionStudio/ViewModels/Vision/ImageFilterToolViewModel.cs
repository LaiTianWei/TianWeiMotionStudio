using iPEBGMotionStudio.Models;
using iPEBGMotionStudio.Models.ToolSetting;

namespace iPEBGMotionStudio.ViewModels.Vision;


public class ImageFilterToolViewModel : ToolViewModel
{
    #region 字段

    private ImageFilterToolSetting toolSetting;

    private ImageFilteringToolSettingView toolSettingView;

    #endregion

    #region 属性

    public override string Title => "图像滤波";

    public override ToolTypes ToolType => ToolTypes.ImageFilterTool;

    #endregion

    #region 构造初始化


    public ImageFilterToolViewModel() : base()
    {

    }


    protected override void InitFields()
    {
        toolSetting = new ImageFilterToolSetting();
        toolSettingView = new ImageFilteringToolSettingView(toolSetting);
        ToolSetting = toolSetting;
    }

    protected override void InitProperties()
    {
        Inputs.Add(new ConnectorViewModel(ParaNames.Image, ParaTypes.Image, Id, true));
        Outputs.Add(new ConnectorViewModel(ParaNames.Image, ParaTypes.Image, Id));
    }

    #endregion

    #region 方法实现


    public override void ShowSettingView()
    {
        JobManager.ShowingToolSettingView = toolSettingView;
        if (Outputs != null && Outputs[ParaNames.Image] is KeyMat mat && mat.Image != null)
        {
            JobManager.PreViewImage = mat.Image.ToWriteableBitmap().Freezed();
        }
    }


    /// <summary> 运行工具 </summary>
    public override bool Run()
    {
        base.Run();

        if (Inputs[ParaNames.Image] is not KeyMat mat || mat.Image == null)
        {
            NoticeBoxService.ShowError($"错误：{Title}工具，未指定输入图像!");
            SetError();
            return false;
        }

        if (toolSetting.SelectedFilterModel == null)
        {
            NoticeBoxService.ShowError($"错误：{Title}工具，未指定选择滤波器类型!");
            return false;
        }
        try
        {
            Mat imgFiltered = new();
            switch (toolSetting.SelectedFilterModel.FilterType)
            {
                case FilterTypes.Mean:

                    imgFiltered = mat.Image.Blur(new(toolSetting.KerneltLength, toolSetting.KernelWidth));
                    break;
                case FilterTypes.Median:
                    if (toolSetting.KernelSize % 2 == 0)
                    {
                        MsgBoxService.ShowError("滤波核大小应该为奇数！");
                        return false;
                    }
                    imgFiltered = mat.Image.MedianBlur(toolSetting.KernelSize);
                    break;
                case FilterTypes.Gaussian:
                    imgFiltered = mat.Image.GaussianBlur(new(toolSetting.KerneltLength, toolSetting.KernelWidth), 1);
                    break;
                case FilterTypes.Bilateral:
                    if (toolSetting.KernelSize % 2 == 0)
                    {
                        MsgBoxService.ShowError("滤波核大小应该为奇数！");
                        return false;
                    }
                    imgFiltered = mat.Image.BilateralFilter(toolSetting.KernelSize, toolSetting.SigmaColor, toolSetting.SigmaSpace);
                    break;
                case FilterTypes.Box:
                    imgFiltered = mat.Image.BoxFilter(mat.Image.Type(), new(toolSetting.KerneltLength, toolSetting.KernelWidth));
                    break;
                default:
                    break;
            }
            Outputs[ParaNames.Image] = new KeyMat(imgFiltered);
            return true;
        }
        catch (Exception ex)
        {
            NoticeBoxService.ShowError(ex.Message);
            return false;
        }
    }


    #endregion
}
