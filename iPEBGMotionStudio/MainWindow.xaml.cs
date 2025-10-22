using PropertyChanged;
using System.ComponentModel;
using TianWeiToolsPro.Common.Extensions;
using TianWeiToolsPro.Common.Mvvm;
using TianWeiToolsPro.Controls;
using TianWeiToolsPro.Service;

namespace iPEBGMotionStudio;

[AddINotifyPropertyChangedInterface]
public partial class MainWindow : FilletWindow
{

    #region 字段

    private const string BaseTitle = "iPEBG Motion Studio";


    #endregion

    #region 属性

    public string CopyRight => $"? {DateTime.Now.Year} GuangDong TianWeiNet Technology Co.,Ltd. All Rights Reserved. Version：V1.0.4";


    public object MainContent { get; set; }

    public string MainWindowTitle { get; set; }

    public int TabSelectedIndex { get; set; }

    public NodifyObservableCollection<EditorViewModel> Editors { get; } = [];

    public EditorViewModel SelectedEditor
    { 
        get;
        set; 
    }

    public bool AutoSelectNewEditor { get; set; } = true;

    #endregion

    #region 命令

    public DelegateCommand<string> NavigateCommand { get; set; }

    public DelegateCommand AddEditorCommand { get; private set; }
    public DelegateCommand<Guid?> CloseEditorCommand { get; private set; }


    #endregion

    #region 构造初始化

    public MainWindow()
    {
        InitializeComponent();

        Editors.WhenAdded((editor) =>
        {
            if (AutoSelectNewEditor || Editors.Count == 1)
            {
                SelectedEditor = editor;
            }
            editor.OnOpenInnerCalculator += OnOpenInnerCalculator;
        })
        .WhenRemoved((editor) =>
        {
            editor.OnOpenInnerCalculator -= OnOpenInnerCalculator;
            var childEditors = Editors.Where(ed => ed.Parent == editor).ToList();
            childEditors.ForEach(ed => Editors.Remove(ed));
        });
        Editors.Add(new EditorViewModel
        {
            Name = $"Editor {Editors.Count + 1}"
        });
        Init();
        DataContext = this;
    }



    protected override void Init()
    {
        InitFields();
        InitCommands();
        InitProperties();
    }

    protected override void InitFields()
    {
        //初始化操作界面
        InitViews();
    }


    private void InitViews()
    {

    }


    protected override void InitCommands()
    {
        AddEditorCommand = new DelegateCommand(AddEditorAction);
        CloseEditorCommand = new DelegateCommand<Guid?>(CloseEditorAction, CanCloseEditor);
    }



    protected override void InitProperties()
    {
      
    }

    protected override void InitEvents()
    {
        base.InitEvents();
    }

    private void OnOpenInnerCalculator(EditorViewModel parentEditor, WorkFlowEngine engine)
    {
        var editor = Editors.FirstOrDefault(e => e.WorkFlowEngine == engine);
        if (editor != null)
        {
            SelectedEditor = editor;
        }
        else
        {
            var childEditor = new EditorViewModel
            {
                Parent = parentEditor,
                WorkFlowEngine = engine,
                Name = $"[Inner] Editor {Editors.Count + 1}"
            };
            Editors.Add(childEditor);
        }
    }


    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (MsgBoxService.ShowAsk("是否退出程序？") == false)
        {
            e.Cancel = true;
            return;
        }
        Application.Current.Shutdown();
        Environment.Exit(0);
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        Application.Current.Shutdown();
        Environment.Exit(0);
    }


    #endregion

    #region 方法实现

    private void AddEditorAction()
    {
        EditorViewModel viewModel = new()
        {
            Name = $"Editor {Editors.Count + 1}"
        };
        Editors.Add(viewModel);
    }

    private bool CanCloseEditor(Guid? guid)
    {
        return Editors.Count > 0 && SelectedEditor != null;
    }

    private void CloseEditorAction(Guid? id)
    {
        Editors.RemoveOne(editor => editor.Id == id);
    }



    #endregion

}