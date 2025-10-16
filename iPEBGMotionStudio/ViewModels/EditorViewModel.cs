using PropertyChanged;
using System.Windows.Input;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class EditorViewModel
{
    public event Action<EditorViewModel, WorkFlowEditingEngine> OnOpenInnerCalculator;

    public Guid Id { get; } = Guid.NewGuid();


    public WorkFlowEditingEngine EditingEngine { get; set; }


    public string Name { get; set; }

    public ICommand OpenCalculatorCommand { get; }


    public EditorViewModel Parent { get; set; }

    public EditorViewModel()
    {
        EditingEngine = new WorkFlowEditingEngine();
        OpenCalculatorCommand = new DelegateCommand<WorkFlowEditingEngine>(calculator => OnOpenInnerCalculator?.Invoke(this, calculator));
    }


}