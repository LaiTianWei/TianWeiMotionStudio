using System.Windows.Media.Imaging;

namespace iPEBGMotionStudio.ViewModels;

public class ImageOperateCache : ViewModelBase
{
    public string CacheName { get; set; }

    public WriteableBitmap Bitmap { get; set; }

    public ImageOperateCache(string name, WriteableBitmap bitmap)
    {

        CacheName = name;
        Bitmap = bitmap;
    }

    public ImageOperateCache(string name, Mat mat)
    {

        CacheName = name;
        if (mat != null)
        {
            Bitmap = mat.ToWriteableBitmap();
        }
    }

}
