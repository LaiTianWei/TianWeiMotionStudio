namespace iPEBGMotionStudio.Models.ToolSetting;

public class SearchRegionTypes
{
    public const string WholeImage = "整个图片";
    public const string Region = "部分区域";
}


public class BarCodeTypes
{
    public const string Auto = "auto";
    public const string Industrial2_5 = "2/5 Industrial";
    public const string Interleaved2_5 = "2/5 Interleaved";
    public const string Codabar = "Codabar";
    public const string Code128 = "Code 128";
    public const string Code93 = "Code 93";
    public const string Code39 = "Code 39";
    public const string EAN8 = "EAN-8";
    public const string EAN8AddOn2 = "EAN-8 Add-On 2";
    public const string EAN8AddOn5 = "EAN-8 Add-On 5";
    public const string EAN13 = "EAN-13";
    public const string EAN13AddOn2 = "EAN-13 Add-On 2";
    public const string EAN13AddOn5 = "EAN-13 Add-On 5";
    public const string UPC_A = "UPC-A";
    public const string UPC_A_AddOn2 = "UPC-A Add-On 2";
    public const string UPC_A_AddOn5 = "UPC-A Add-On 5";
    public const string UPC_E = "UPC-E";
    public const string UPC_E_AddOn2 = "UPC-E Add-On 2";
    public const string UPC_E_AddOn5 = "UPC-E Add-On 5";
    public const string GS1DataBarExpandedStacked = "GS1 DataBar Expanded Stacked";
    public const string GS1DataBarExpanded = "GS1 DataBar Expanded";
    public const string GS1DataBarLimited = "GS1 DataBar Limited";
    public const string GS1DataBarOmnidir = "GS1 DataBar Omnidir";
    public const string GS1DataBarStackedOmnidir = "GS1 DataBar Stacked Omnidir";
    public const string GS1DataBarStacked = "GS1 DataBar Stacked";
    public const string GS1DataBarTruncated = "GS1 DataBar Truncated";
    public const string GS1128 = "GS1 128";
    public const string MSI = "MSI";
    public const string PharmaCode = "PharmaCode";
}

[Serializable]
public class FindBarcodeToolSetting : ToolSetting
{
    public double MinSorce = 0.5;

    public string RegionType = SearchRegionTypes.WholeImage;

    public string CodeType = BarCodeTypes.Auto;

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
