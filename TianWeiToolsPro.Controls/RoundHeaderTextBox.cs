namespace TianWeiToolsPro.Controls;
public class RoundHeaderTextBox : RoundHeaderBase
{

    private TextBox textBox;

    public bool IsReadOnly
    {
        get { return (bool)GetValue(IsReadOnlyProperty); }
        set { SetValue(IsReadOnlyProperty, value); }
    }

    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(RoundHeaderTextBox));


    public new string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    // Using a DependencyProperty as the backing store for Text.  This enables animation, styling, binding, etc...
    public new static readonly DependencyProperty TextProperty =
        DependencyProperty.Register("Text", typeof(string), typeof(RoundHeaderTextBox), new FrameworkPropertyMetadata() { BindsTwoWayByDefault = true });


    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        textBox = Template.FindName("PART_TextBox", this) as TextBox;
    }


    public void TextBoxFocus()
    {
        textBox?.Focus();
    }

}
