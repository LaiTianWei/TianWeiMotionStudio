using Microsoft.Win32;
using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Controls;


[AddINotifyPropertyChangedInterface]
public class UserControlBase : UserControl
{
    protected virtual void Init()
    {
        InitFields();
        InitProperties();
        InitCommands();
        InitEvents();
    }



    protected virtual void InitFields()
    {

    }

    protected virtual void InitProperties()
    {

    }

    protected virtual void InitCommands()
    {

    }

    protected virtual void InitEvents()
    {

    }


    protected string SelectImageFromFile()
    {
        OpenFileDialog ofd = new()
        {
            Title = "选择图片",
            Filter = "图片文件|*.png;*.bmp;*.jpg;*.jpeg;*.raw;*.tiff;*.tif;*.webp|其他文件|*.*",
        };

        if (ofd.ShowDialog() == false)
        {
            return null;
        }
        return ofd.FileName;
    }
}
