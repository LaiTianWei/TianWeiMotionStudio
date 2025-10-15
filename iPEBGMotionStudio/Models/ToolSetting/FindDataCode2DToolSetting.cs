namespace iPEBGMotionStudio.Models.ToolSetting;


public class DataCodeTypes
{
    public const string AztecCode = "Aztec Code";
    public const string DataMatrixECC200 = "Data Matrix ECC 200";
    public const string GS1AztecCode = "GS1 Aztec Code";
    public const string GS1DataMatrix = "GS1 DataMatrix";
    public const string GS1QRCode = "GS1 QR Code";
    public const string MicroQRCode = "Micro QR Code";
    public const string PDF417 = "PDF417";
    public const string QRCode = "QR Code";
}


[Serializable]
public class FindDataCode2DToolSetting : ToolSetting
{
    public double MinSorce = 0.5;

    public string RegionType = SearchRegionTypes.WholeImage;

    public string CodeType = DataCodeTypes.AztecCode;

    public ImagePolarityModel Polarity = ImagePolarityModel.WBBT;

    //最小对比度
    public int MinContrast = 30;

    public Point3D InitRelPoint;

    //public HObject Roi;

    //public HObject SearchRegion;

    /// <summary>是否显示搜索区域 </summary>
    public bool IsShowSearchRegion = true;

    /// <summary>是否显示找到的条码区域 </summary>
    public bool IsShowCodeRegion = true;

    /// <summary>是否显示解码结果 </summary>
    public bool IsShowDecodeResult = true;

}
