using PropertyChanged;
using System.Windows.Controls;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;

namespace TianWeiToolsPro.Controls;

[AddINotifyPropertyChangedInterface]
public class AnimationPage : Page
{


    public double AnimationFactor
    {
        get { return (double)GetValue(AnimationFactorProperty); }
        set { SetValue(AnimationFactorProperty, value); }
    }

    // Using a DependencyProperty as the backing store for AnimationFactor.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AnimationFactorProperty =
        DependencyProperty.Register("AnimationFactor", typeof(double), typeof(AnimationPage), new PropertyMetadata(1d));




    public bool IsAnimationed
    {
        get { return (bool)GetValue(IsAnimationedProperty); }
        set { SetValue(IsAnimationedProperty, value); }
    }

    // Using a DependencyProperty as the backing store for IsAnimationed.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsAnimationedProperty =
        DependencyProperty.Register("IsAnimationed", typeof(bool), typeof(AnimationPage), new PropertyMetadata(true));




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


    static AnimationPage()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(AnimationPage), new FrameworkPropertyMetadata(typeof(AnimationPage)));
    }

}
