using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace TianWeiToolsPro.Controls;
public class NoticeBoxContainer : Window
{
    private readonly StackPanel containerPanel;

    private const int boxWidth = 250;

    private const int boxHeight = 125;

    private readonly int maxCount;

    public int Count => containerPanel == null ? 0 : containerPanel.Children.Count;

    public NoticeBoxContainer()
    {
        Width = boxWidth;
        Height = SystemParameters.WorkArea.Height;
        Left = SystemParameters.WorkArea.Right - Width;
        Top = 0;
        ShowInTaskbar = false;
        if (!double.IsNaN(Height))
        {
            maxCount = (int)(Height / boxHeight) - 1;
        }

        AllowsTransparency = true;
        Background = null;
        WindowStyle = WindowStyle.None;
        Topmost = true;

        containerPanel = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Bottom,
        };
        Content = containerPanel;
    }

    public void AddBox(Control box)
    {
        if (maxCount != 0 && Count > maxCount)
        {
            RemoveBox(Count - 1);
        }
        box.SetCurrentValue(HeightProperty, (double)boxHeight);
        containerPanel.Children.Insert(0, box);
    }

    public void RemoveBox(Control box)
    {
        TranslateTransform transform = new();
        box.SetCurrentValue(RenderTransformProperty, transform);
        DoubleAnimation animation = new(0, 500, new Duration(TimeSpan.FromMilliseconds(500)))
        {
            EasingFunction = new PowerEase { EasingMode = EasingMode.EaseInOut }
        };
        animation.Completed += (s, e) =>
        {
            containerPanel.Children.Remove(box);
            if (Count == 0)
            {
                Close();
            }
        };
        transform.BeginAnimation(TranslateTransform.XProperty, animation);
    }

    public bool RemoveBox(int index)
    {
        if (index < 0 || index >= Count)
        {
            return false;
        }
        if (containerPanel.Children[index] is not Control box)
        {
            return false;
        }
        RemoveBox(box);
        return true;
    }

    public void RemoveAll()
    {
        containerPanel.Children.Clear();
    }
}
