using iPEBGMotionStudio.Models;
using iPEBGMotionStudio.Models.ToolSetting;

namespace iPEBGMotionStudio.ViewModels.Vision;


public class ImageBinaryToolViewModel : ToolViewModel
{
    #region 字段

    private ImageBinaryToolSettingView toolSettingView;


    private ImageBinaryToolSetting toolSetting;


    #endregion

    #region 属性

    public override string Title => "图像二值化";

    public override ToolTypes ToolType => ToolTypes.ImageBinaryTool;

    #endregion

    #region 构造初始化


    public ImageBinaryToolViewModel() : base()
    {

    }


    protected override void InitFields()
    {
        base.InitFields();
        toolSetting = new ImageBinaryToolSetting();
        toolSettingView = new ImageBinaryToolSettingView(toolSetting);
        ToolSetting = toolSetting;
    }

    protected override void InitProperties()
    {
        base.InitProperties();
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

        if (toolSetting.SelectedBinaryModel == null)
        {
            NoticeBoxService.ShowError($"错误：{Title}工具，未选择二值化类型!");
            return false;
        }

        try
        {
            Mat srcImg = mat.Image;
            Mat dstImg = new();
            switch (toolSetting.SelectedBinaryModel.BinaryType)
            {
                case BinaryTypes.Standard:
                    dstImg = srcImg.Threshold(toolSetting.BinaryThreshold, toolSetting.BinaryMaxVal, ThresholdTypes.Binary);
                    break;
                case BinaryTypes.StandardInv:
                    dstImg = srcImg.Threshold(toolSetting.BinaryThreshold, toolSetting.BinaryMaxVal, ThresholdTypes.BinaryInv);
                    break;
                case BinaryTypes.ToZero:
                    dstImg = srcImg.Threshold(toolSetting.BinaryThreshold, 255, ThresholdTypes.Tozero);
                    break;
                case BinaryTypes.ToZeroInv:
                    dstImg = srcImg.Threshold(toolSetting.BinaryThreshold, 255, ThresholdTypes.TozeroInv);
                    break;
                case BinaryTypes.Trunc:
                    if (srcImg.Channels() > 1)
                    {
                        srcImg = srcImg.CvtColor(ColorConversionCodes.BGR2GRAY);
                    }
                    dstImg = srcImg.Threshold(toolSetting.BinaryThreshold, 255, ThresholdTypes.Trunc);
                    break;
                case BinaryTypes.Otsu:
                    if (srcImg.Channels() > 1)
                    {
                        srcImg = srcImg.CvtColor(ColorConversionCodes.BGR2GRAY);
                    }
                    dstImg = srcImg.Threshold(toolSetting.BinaryThreshold, 255, ThresholdTypes.Otsu);
                    break;
                case BinaryTypes.Triangle:
                    if (srcImg.Channels() > 1)
                    {
                        srcImg = srcImg.CvtColor(ColorConversionCodes.BGR2GRAY);
                    }
                    dstImg = srcImg.Threshold(toolSetting.BinaryThreshold, 255, ThresholdTypes.Triangle);
                    break;
                case BinaryTypes.Niblack:
                    if (srcImg.Channels() > 1)
                    {
                        srcImg = srcImg.CvtColor(ColorConversionCodes.BGR2GRAY);
                    }
                    CvXImgProc.NiblackThreshold(srcImg, dstImg, toolSetting.BinaryMaxVal, ThresholdTypes.Binary, toolSetting.KernelSize, 0.1, LocalBinarizationMethods.Niblack);
                    break;
                case BinaryTypes.Sauvola:
                    if (srcImg.Channels() > 1)
                    {
                        srcImg = srcImg.CvtColor(ColorConversionCodes.BGR2GRAY);
                    }
                    CvXImgProc.NiblackThreshold(srcImg, dstImg, toolSetting.BinaryMaxVal, ThresholdTypes.Binary, toolSetting.KernelSize, 0.1, LocalBinarizationMethods.Sauvola);
                    break;
                case BinaryTypes.Wolf:
                    if (srcImg.Channels() > 1)
                    {
                        srcImg = srcImg.CvtColor(ColorConversionCodes.BGR2GRAY);
                    }
                    CvXImgProc.NiblackThreshold(srcImg, dstImg, toolSetting.BinaryMaxVal, ThresholdTypes.Binary, toolSetting.KernelSize, 0.1, LocalBinarizationMethods.Wolf);
                    break;
                case BinaryTypes.Nick:
                    if (srcImg.Channels() > 1)
                    {
                        srcImg = srcImg.CvtColor(ColorConversionCodes.BGR2GRAY);
                    }
                    CvXImgProc.NiblackThreshold(srcImg, dstImg, toolSetting.BinaryMaxVal, ThresholdTypes.Binary, toolSetting.KernelSize, 0.1, LocalBinarizationMethods.Nick);
                    break;
                default:
                    break;
            }

            Outputs[ParaNames.Image] = new KeyMat(dstImg);
            return true;
        }
        catch (Exception ex)
        {
            NoticeBoxService.ShowException(ex);
            return false;
        }
    }


    #endregion
}
