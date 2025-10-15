using iPEBGMotionStudio.Models;
using iPEBGMotionStudio.Models.ToolSetting;

namespace iPEBGMotionStudio.ViewModels.Vision;


public class ImageScaleToolViewModel : ToolViewModel
{

    #region 字段

    private ImageScaleToolSetting toolSetting;

    private ImageScaleToolSettingView toolSettingView;

    #endregion

    #region 属性

    public override string Title => "灰度缩放";

    public override ToolTypes ToolType => ToolTypes.ImageScaleTool;

    #endregion

    #region 构造初始化


    public ImageScaleToolViewModel()
    {

    }

    protected override void InitFields()
    {
        toolSetting = new ImageScaleToolSetting();
        toolSettingView = new ImageScaleToolSettingView(toolSetting);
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
            NoticeBoxService.ShowError("错误：未指定输入图像!");
            SetError();
            return false;
        }
        try
        {
            Mat imgScaled = new();
            Cv2.ConvertScaleAbs(mat.Image, imgScaled, toolSetting.Mult, toolSetting.Add);
            Outputs[ParaNames.Image] = new KeyMat(imgScaled);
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
