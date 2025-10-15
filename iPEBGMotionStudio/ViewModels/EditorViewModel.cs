using PropertyChanged;
using System.Windows.Input;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class EditorViewModel
{
    public event Action<EditorViewModel, JobManagerViewModel> OnOpenInnerCalculator;

    public Guid Id { get; } = Guid.NewGuid();


    public JobManagerViewModel JobManager { get; set; }


    public string Name { get; set; }

    public ICommand OpenCalculatorCommand { get; }


    public EditorViewModel Parent { get; set; }

    public EditorViewModel()
    {
        JobManager = new JobManagerViewModel();
        OpenCalculatorCommand = new DelegateCommand<JobManagerViewModel>(calculator => OnOpenInnerCalculator?.Invoke(this, calculator));
    }


}