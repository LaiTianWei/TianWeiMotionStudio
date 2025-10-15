namespace iPEBGMotionStudio.Models.ToolSetting;

[Serializable]
public class ImageBinaryToolSetting : ToolSetting
{

    public BinaryTypeModel[] BinaryTypeModels { get; } =
    [
        new ("标准",BinaryTypes.Standard),
        new ("标准反转",BinaryTypes.StandardInv),
        new ("归零",BinaryTypes.ToZero),
        new ("归零反转",BinaryTypes.ToZeroInv),
        new ("保持",BinaryTypes.Trunc),
        new ("大津法",BinaryTypes.Otsu),
        new ("三角形法",BinaryTypes.Triangle),
        new ("局部Niblack算法", BinaryTypes.Niblack ),
        new ("局部Sauvola算法",BinaryTypes.Sauvola),
        new ("局部Wolf算法",BinaryTypes.Wolf),
        new ("局部Nick算法",BinaryTypes.Nick),
    ];

    private BinaryTypeModel selectedBinaryModel;
    public BinaryTypeModel SelectedBinaryModel
    {
        get => selectedBinaryModel;
        set
        {
            selectedBinaryModel = value;
            switch (selectedBinaryModel.BinaryType)
            {
                case BinaryTypes.Standard:
                case BinaryTypes.StandardInv:
                    BinaryThresholdVisiabe = Visibility.Visible;
                    BinaryMaxValVisiabe = Visibility.Visible;
                    KernelSizeVisiabe = Visibility.Collapsed;
                    break;
                case BinaryTypes.ToZero:
                case BinaryTypes.ToZeroInv:
                case BinaryTypes.Trunc:
                    BinaryThresholdVisiabe = Visibility.Visible;
                    BinaryMaxValVisiabe = Visibility.Collapsed;
                    KernelSizeVisiabe = Visibility.Collapsed;
                    break;
                case BinaryTypes.Otsu:
                case BinaryTypes.Triangle:
                    BinaryThresholdVisiabe = Visibility.Collapsed;
                    BinaryMaxValVisiabe = Visibility.Collapsed;
                    KernelSizeVisiabe = Visibility.Collapsed;
                    break;
                case BinaryTypes.Niblack:
                case BinaryTypes.Sauvola:
                case BinaryTypes.Wolf:
                case BinaryTypes.Nick:
                    BinaryThresholdVisiabe = Visibility.Collapsed;
                    BinaryMaxValVisiabe = Visibility.Visible;
                    KernelSizeVisiabe = Visibility.Visible;
                    break;
                default:
                    break;
            }
        }
    }


    public Visibility BinaryThresholdVisiabe { get; set; } = Visibility.Visible;

    public Visibility BinaryMaxValVisiabe { get; set; } = Visibility.Visible;

    public Visibility KernelSizeVisiabe { get; set; } = Visibility.Collapsed;

    private byte binaryThreshold = 128;
    public byte BinaryThreshold
    {
        get => binaryThreshold;
        set
        {
            if (value > binaryMaxVal)
            {
                NoticeBoxService.ShowError("阈值不能大于灰度最大值！");
                return;
            }
            binaryThreshold = value;
        }
    }

    private byte binaryMaxVal = 255;
    public byte BinaryMaxVal
    {
        get => binaryMaxVal;
        set
        {
            if (value < binaryThreshold)
            {
                NoticeBoxService.ShowError("灰度最大值不能小于阈值！");
                return;
            }
            binaryMaxVal = value;
        }
    }

    private byte kernelSize = 51;
    public byte KernelSize
    {
        get => kernelSize;
        set
        {
            kernelSize = value;
        }
    }


    public ImageBinaryToolSetting()
    {
        SelectedBinaryModel = BinaryTypeModels[0];
    }

}
