namespace iPEBGMotionStudio.Models;
public enum ImagePolarities
{
    /// <summary> 白底黑字 </summary>
    WBBT,
    /// <summary> 黑底白字 </summary>
    BBWT,
}

public class ImagePolarityModel
{

    public static ImagePolarityModel WBBT { get; set; } = new("白底黑字", ImagePolarities.WBBT);

    public static ImagePolarityModel BBWT { get; set; } = new("黑底白字", ImagePolarities.BBWT);

    public string Name { get; set; }

    public ImagePolarities Polarities { get; set; }

    public ImagePolarityModel()
    {

    }

    public ImagePolarityModel(string name, ImagePolarities polarity)
    {
        Name = name;
        Polarities = polarity;
    }

    public override string ToString()
    {
        return $"{Polarities}({Name})";
    }

}
