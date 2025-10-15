using System.Runtime.Serialization;

namespace iPEBGMotionStudio.Models.ToolSetting;

[Serializable]
public class ImageFilterToolSetting : ToolSetting
{
    [IgnoreDataMember]
    public FilterModel[] FilterModels { get; } =
    [
        new ("均值滤波",FilterTypes.Mean),
        new ("中值滤波",FilterTypes.Median),
        new ("高斯滤波",FilterTypes.Gaussian),
        new ("双边滤波",FilterTypes.Bilateral),
        new ("盒子滤波",FilterTypes.Box),
    ];

    private FilterModel selectedFilterModel;
    public FilterModel SelectedFilterModel
    {
        get => selectedFilterModel;
        set
        {
            selectedFilterModel = value;
            switch (selectedFilterModel.FilterType)
            {
                case FilterTypes.Mean:
                case FilterTypes.Gaussian:
                case FilterTypes.Box:
                    KerneltLengthVisiabe = Visibility.Visible;
                    KernelWidthVisiabe = Visibility.Visible;
                    KernelSizeVisiabe = Visibility.Collapsed;
                    SigmaColorVisiabe = Visibility.Collapsed;
                    SigmaSpaceVisiabe = Visibility.Collapsed;
                    KernelSize = 7;
                    break;
                case FilterTypes.Median:
                    KerneltLengthVisiabe = Visibility.Collapsed;
                    KernelWidthVisiabe = Visibility.Collapsed;
                    KernelSizeVisiabe = Visibility.Visible;
                    SigmaColorVisiabe = Visibility.Collapsed;
                    SigmaSpaceVisiabe = Visibility.Collapsed;
                    KernelSize = 7;
                    break;
                case FilterTypes.Bilateral:
                    KerneltLengthVisiabe = Visibility.Collapsed;
                    KernelWidthVisiabe = Visibility.Collapsed;
                    KernelSizeVisiabe = Visibility.Visible;
                    SigmaColorVisiabe = Visibility.Visible;
                    SigmaSpaceVisiabe = Visibility.Visible;
                    KernelSize = 25;

                    break;
                default:
                    break;
            }
        }
    }

    [IgnoreDataMember]
    public Visibility KerneltLengthVisiabe { get; set; } = Visibility.Visible;

    [IgnoreDataMember]
    public Visibility KernelWidthVisiabe { get; set; } = Visibility.Visible;

    [IgnoreDataMember]
    public Visibility KernelSizeVisiabe { get; set; } = Visibility.Collapsed;

    [IgnoreDataMember]
    public Visibility SigmaColorVisiabe { get; set; } = Visibility.Collapsed;

    [IgnoreDataMember]
    public Visibility SigmaSpaceVisiabe { get; set; } = Visibility.Collapsed;

    public byte KerneltLength { get; set; } = 7;

    public int KernelWidth { get; set; } = 7;

    public byte KernelSize { get; set; } = 7;

    public double SigmaColor { get; set; } = 30;

    public double SigmaSpace { get; set; } = 30;


    public ImageFilterToolSetting()
    {
        SelectedFilterModel = FilterModels[2];
    }

}
