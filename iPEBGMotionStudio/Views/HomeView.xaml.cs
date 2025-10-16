using iPEBGMotionStudio.Controls;
using Microsoft.Win32;
using System.IO;
using System.Windows.Media.Imaging;
using TianWeiToolsPro.Service;


namespace iPEBGMotionStudio.Views;

/// <summary>
/// Page1.xaml 的交互逻辑
/// </summary>
public partial class HomeView : UserControlBase
{

    public HomeView()
    {
        InitializeComponent();
        Init();
        DataContext = this;
    }
}

public partial class HomeView
{

    #region 字段


    #endregion

    #region 属性



    #endregion

    #region 命令



    #endregion

    #region 构造初始化

    protected override void InitFields()
    {

    }

    protected override void InitProperties()
    {

    }

    protected override void InitCommands()
    {

    }


    protected override void InitEvents()
    {
        base.InitEvents();
    }

    #endregion

    #region 事件


    #endregion

    #region 方法实现


    private void ViewActionExcute(string obj)
    {
        switch (obj)
        {
            default:
                break;
        }
    }


    private void SaveOutputImage()
    {
        var sfd = new SaveFileDialog
        {
            Title = "保存图片",
            Filter = "图片文件|*.png;*.bmp;*.jpg;*.jpeg;*.raw;*.tiff;*.tif;|其他文件|*.*",
        };

        if (sfd.ShowDialog() == false)
        {
            return;
        }

        string ext = Path.GetExtension(sfd.FileName).Trim().ToLower();
        BitmapEncoder encoder = ext switch
        {
            ".tif" or ".tiff" => new TiffBitmapEncoder(),
            ".png" => new PngBitmapEncoder(),
            ".jpeg" => new JpegBitmapEncoder(),
            _ => new PngBitmapEncoder(),
        };

        try
        {
            //encoder ??= new PngBitmapEncoder();
            //encoder.Frames.Add(BitmapFrame.Create(DstDrawHost.RenderBitmap));
            //FileStream stream = new(sfd.FileName, FileMode.Create, FileAccess.Write);
            //encoder.Save(stream);
            //stream.Close();
            //stream.Dispose();
            //NoticeBoxService.ShowInfos("保存图片成功！");
        }
        catch (Exception ex)
        {
            NoticeBoxService.ShowException(ex);
            return;
        }
    }


    #endregion

}
