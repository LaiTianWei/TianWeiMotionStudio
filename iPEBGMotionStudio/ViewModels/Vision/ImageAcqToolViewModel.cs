using iPEBGMotionStudio.Models;
using iPEBGMotionStudio.Models.ToolSetting;
using Microsoft.Win32;

namespace iPEBGMotionStudio.ViewModels.Vision;


public class ImageAcqToolViewModel : ToolViewModel
{
    #region 字段

    private ImageAcqToolSettingView toolSettingView;

    private string imagePath;

    private readonly List<string> imageNames = [];

    /// <summary> 硬触发模式</summary>
    public bool HardTriggerMode = false;

    /// <summary> 曝光时间</summary>
    public double Exposure = 20;

    /// <summary> 是否处于实时采集模式 </summary>
    public bool IsCameraPlaying = false;

    /// <summary> 相机对象 </summary>
    //public CameraBase Camera;

    /// <summary>图像旋转角度 </summary>
    public int RotateAngle = 0;

    /// <summary>读取文件夹图像模式时每次运行是否自动切换图像 </summary>
    public bool AutoSwitch = true;

    /// <summary>是否显示图像的全部区域 </summary>
    public bool DisplayAllImageRegion = true;

    /// <summary>工作模式为读取文件夹图像时，当前图片的索引</summary>
    private int imageIndex = 0;

    public ImageAcqToolSetting Setting;


    #endregion

    #region 属性

    public override string Title => "图像采集";

    public override ToolTypes ToolType => ToolTypes.ImageAcqTool;

    #endregion

    #region 构造初始化


    public ImageAcqToolViewModel() : base()
    {

    }


    protected override void InitFields()
    {
        base.InitFields();
        Setting = new ImageAcqToolSetting();
        toolSettingView = new ImageAcqToolSettingView(Setting);
        ToolSetting = Setting;
    }

    protected override void InitProperties()
    {
        base.InitProperties();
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


    /// <summary> 图像另存 </summary>
    public void SaveImage()
    {
        if (Outputs[ParaNames.Image] is not KeyMat mat || mat.Image == null)
        {
            MsgBoxService.ShowInfos("图像为空,不能保存");
            return;
        }

        var dialog = new SaveFileDialog
        {
            FileName = DateTime.Now.ToString("yyyy_MM_dd"),
            Title = "请选择图像保存路径",
            Filter = "图像文件(*.png)|*.png|图像文件(*.jpg)|*.jpg|图像文件(*.tif)|*.tif|图像文件(*.*)|*.*"
        };
    }

    /// <summary> 运行工具 </summary>
    public override bool Run()
    {
        base.Run();
        try
        {
            Mat srcImg = null;

            switch (Setting.Source)
            {
                case ImageSources.Device:
                    srcImg = GrabImgFromCamera();
                    break;
                case ImageSources.File:
                    srcImg = GrabImgFromFile();
                    break;
                case ImageSources.Path:
                    srcImg = GrabImgFromPath();
                    break;
                default:
                    break;
            }


            if (srcImg == null)
            {
                return false;
            }


            //彩色图像转灰度图像
            if (Setting.IsToGrayImg && srcImg.Channels() == 3)
            {
                Mat matGray = srcImg.CvtColor(ColorConversionCodes.BGR2BGRA);
                Outputs[ParaNames.Image] = new KeyMat(matGray);
                //OutputController.SetBackgroundImage(image);
            }
            else
            {
                Outputs[ParaNames.Image] = new KeyMat(srcImg.Clone());
                //OutputController.SetBackgroundImage(srcImg);
            }
            return true;
        }
        catch (Exception ex)
        {
            NoticeBoxService.ShowException(ex);
            return false;
        }
    }

    private Mat GrabImgFromCamera()
    {
        NoticeBoxService.ShowWarning($"{Title}工具，从相机采集图像暂未实现!");
        SetWarnning();
        return null;
    }


    private Mat GrabImgFromFile()
    {
        if (string.IsNullOrEmpty(Setting.ImageName))
        {
            NoticeBoxService.ShowError($"错误：{Title}工具，未指定图像采集文件!");
            SetError();
            return null;
        }

        Mat mat = new(Setting.ImageName);
        return mat;
    }

    private Mat GrabImgFromPath()
    {
        if (string.IsNullOrEmpty(Setting.ImageDirectory))
        {
            NoticeBoxService.ShowError($"错误：{Title}工具，未指定图像采集路径!");
            SetError();
            return null;
        }

        if (!Directory.Exists(Setting.ImageDirectory))
        {
            NoticeBoxService.ShowError($"错误：{Title}工具，指定的图像路径不存在!");
            SetError();
            return null;
        }

        if (imagePath == null || imagePath != Setting.ImageDirectory)
        {
            imagePath = Setting.ImageDirectory;
            string[] files = Directory.GetFiles(Setting.ImageDirectory);
            if (files != null)
            {
                imageNames.Clear();
                foreach (string file in files)
                {
                    string extension = new FileInfo(file).Extension.ToLower();
                    if (extension is ".jpg" or ".bmp" or ".png" or ".tif")
                    {
                        imageNames.Add(file);
                    }
                }
            }
        }

        if (imageNames.Count == 0)
        {
            NoticeBoxService.ShowError($"{Setting.ImageDirectory}图像路径下无有效图像文件!");
            SetError();
            return null;
        }

        Mat mat = new(imageNames[imageIndex++]);
        if (imageIndex >= imageNames.Count)
        {
            imageIndex = 0;
        }
        return mat;
    }


    #endregion
}
