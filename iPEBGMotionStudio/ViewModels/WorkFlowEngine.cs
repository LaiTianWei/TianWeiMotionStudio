using iPEBGMotionStudio.Extensions;
using PropertyChanged;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using TianWeiToolsPro.Common.Models;
using TianWeiToolsPro.Common.Mvvm;
using TianWeiToolsPro.Service;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class WorkFlowEngine : BindableBase
{

    #region 属性

    public NodifyObservableCollection<WorkInfos> AvailableTools { get; } = [];

    public NodifyObservableCollection<WorkBase> Works { get; set; } = [];


    public NodifyObservableCollection<WorkBase> SelectedTools { get; set; } = [];

    public NodifyObservableCollection<Connection> Connections { get; } = [];

    public PendingConnection PendingConnection { get; set; } = new PendingConnection();

    public Page ShowingToolSettingView { get; set; }

    public WriteableBitmap PreViewImage { get; set; }

    #endregion

    #region 命令申明

    public DelegateCommand<Connector> StartConnectionCommand { get; private set; }
    public DelegateCommand CreateConnectionCommand { get; private set; }
    public DelegateCommand<Connector> DisconnectConnectorCommand { get; private set; }

    public DelegateCommand DeleteSelectionCommand { get; private set; }
    public DelegateCommand GroupSelectionCommand { get; private set; }

    public DelegateCommand UnGroupSelectionCommand { get; private set; }


    public DelegateCommand RunWorkCommand { get; private set; }

    public DelegateCommand<string> ToolsAlignCommand { get; private set; }

    public DelegateCommand ShowToolSettingViewCommand { get; private set; }

    #endregion

    #region 构造初始化


    public WorkFlowEngine()
    {
        InitFields();
        InitProperties();
        InitCommands();
        InitEvents();
    }



    private void InitFields()
    {

    }


    private void InitProperties()
    {
        //List<ToolInfoViewModel> infos = ToolServices.GetToolInfos();
        //foreach (ToolInfoViewModel info in infos)
        //{
        //    AvailableTools.Add(info);
        //}
    }

    private void InitCommands()
    {
        StartConnectionCommand = new DelegateCommand<Connector>(StartConnection, CanStartConnection);
        CreateConnectionCommand = new DelegateCommand(CreateConnection, CanCreateConnection);

        DisconnectConnectorCommand = new DelegateCommand<Connector>(DisconnectConnector);

        DeleteSelectionCommand = new DelegateCommand(DeleteSelection, CanDeleteSelection);
        GroupSelectionCommand = new DelegateCommand(GroupSelectedTools, CanDeleteSelection);

        RunWorkCommand = new DelegateCommand(RunWork);

        ToolsAlignCommand = new DelegateCommand<string>(ToolsAlign, CanOperateTools)
            .ObservesProperty(() => SelectedTools);
    }



    private void InitEvents()
    {

        SelectedTools.WhenAdded((e) => RaisePropertyChanged(nameof(SelectedTools)));
        SelectedTools.WhenRemoved((e) => RaisePropertyChanged(nameof(SelectedTools)));
        SelectedTools.WhenCleared((e) => RaisePropertyChanged(nameof(SelectedTools)));

        Connections.WhenAdded(c =>
        {
            c.Input.IsConnected = true;
            c.Output.IsConnected = true;
            c.Output.Observers.Add(c.Input);
        });

        Connections.WhenRemoved(c =>
        {
            //所有连接中,以这个连接的输出点为输出点的连接数量
            int outCount = Connections.Count(con => con.Output == c.Output);
            //假如以这个连接的输出点为输出点的连接数量为0,则应该设置该输出连接点为未连接状态
            if (outCount == 0)
            {
                c.Output.IsConnected = false;
            }
            c.Input.IsConnected = false;
            c.Output.Observers.Remove(c.Input);
        });

        Works.WhenAdded(x =>
        {
            x.Inputs.WhenRemoved(RemoveConnection);

            void RemoveConnection(Connector i)
            {
                var c = Connections.Where(con => con.Input == i || con.Output == i).ToList();
                c.ForEach(con => Connections.Remove(con));
            }
        });

        Works.WhenRemoved(x =>
        {
            foreach (Connector input in x.Inputs)
            {
                DisconnectConnector(input);
            }
            foreach (Connector output in x.Outputs)
            {
                DisconnectConnector(output);
            }
        });
    }

    #endregion

    #region 方法实现

    private void CreateConnection()
    {
        CreateConnection(PendingConnection.Source, PendingConnection.Target);
    }

    private bool CanCreateConnection()
    {
        return CanCreateConnection(PendingConnection.Source, PendingConnection.Target);
    }

    private void StartConnection(Connector model)
    {
        PendingConnection.IsVisible = true;
    }

    private bool CanStartConnection(Connector model)
    {
        return model != null && !(model.IsConnected && model.IsInput);
    }

    private void DisconnectConnector(Connector connector)
    {
        var connections = Connections.Where(c => c.Input == connector || c.Output == connector).ToList();
        connections.ForEach(c => Connections.Remove(c));
    }


    private void DeleteSelection()
    {
        var selected = SelectedTools.ToList();
        selected.ForEach(o => Works.Remove(o));
    }

    private bool CanDeleteSelection()
    {
        return SelectedTools != null && SelectedTools.Count > 0;
    }

    private void GroupSelectedTools()
    {
        var selected = SelectedTools.ToList();
        Rect bounding = selected.GetBoundingBox(50);
        var toolGroup = new WorkGroup
        {
            Location = bounding.Location,
            GroupSize = new Size(bounding.Width, bounding.Height)
        };
        AddWork(toolGroup);
    }

    private async void RunWork()
    {
        var result = await StartRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
    }


    public async Task<OperateResult> StartRunAsync()
    {
        OperateResult result = new();
        if (!Works.Any())
        {
            result.Message = "没有可运行的工作";
            return result;
        }

        foreach (WorkBase job in Works)
        {
            var tempResult = await job.StartAsync();
            if (!tempResult.IsSuccess)
            {
                result.Message = job.ToolType switch
                {
                    WorkTypes.SubWork => $"子工作:{job.WorkName}运行失败，原因：{tempResult.Message}",
                    WorkTypes.WorkGroup => $"工作组:{job.WorkName}运行失败，原因：{tempResult.Message}",
                    _ => $"子工作:{job.WorkName}运行失败，原因：{tempResult.Message}",
                };
                return result;
            }
        }
        return result;
    }


    private void ToolsAlign(string obj)
    {
        if (!SelectedTools.Any())
        {
            return;
        }

        switch (obj)
        {
            case "左对齐":
                double leftMin = SelectedTools.Min(x => x.Location.X);
                foreach (WorkBase tool in SelectedTools)
                {
                    tool.Location = new Point(leftMin, tool.Location.Y);
                }
                break;
            case "右对齐":
                double leftMax = SelectedTools.Max(x => x.Location.X);
                foreach (WorkBase tool in SelectedTools)
                {
                    tool.Location = new Point(leftMax, tool.Location.Y);
                }
                break;
            case "上对齐":
                double topMin = SelectedTools.Min(x => x.Location.Y);
                foreach (WorkBase tool in SelectedTools)
                {
                    tool.Location = new Point(tool.Location.X, topMin);
                }
                break;
            case "下对齐":
                double topMax = SelectedTools.Max(x => x.Location.Y);
                foreach (WorkBase tool in SelectedTools)
                {
                    tool.Location = new Point(tool.Location.X, topMax);
                }
                break;
            case "组合":
                var selected = SelectedTools.ToList();
                Rect bounding = selected.GetBoundingBox(50);
                var toolGroup = new WorkGroup
                {
                    Location = bounding.Location,
                    GroupSize = new Size(bounding.Width, bounding.Height)
                };
                AddWork(toolGroup);
                break;
            case "取消组合":
                WorkBase group = SelectedTools.FirstOrDefault(x => x is WorkGroup);
                if (group != null)
                {
                    Works.Remove(group);
                }
                break;
            default:
                break;
        }
    }

    private bool CanOperateTools(string obj)
    {
        return SelectedTools != null && SelectedTools.Count > 1;
    }

    internal bool CanCreateConnection(Connector source, Connector target)
    {
        if (target == null)
        {
            return false;
        }
        if (source == target)
        {
            return false;
        }
        if (source.ParentId == target.ParentId)
        {
            return false;
        }
        if (source.ParaType != target.ParaType)
        {
            return false;
        }
        if (source.IsInput == target.IsInput)
        {
            return false;
        }
        return true;
    }

    internal void CreateConnection(Connector source, Connector target)
    {
        if (target == null)
        {
            //PendingConnection.IsVisible = true;
            //ToolsMenu.OpenAt(PendingConnection.TargetLocation);
            //ToolsMenu.Closed += OnOperationsMenuClosed;
            return;
        }

        Connector input = source.IsInput ? source : target;
        Connector output = target.IsInput ? source : target;

        PendingConnection.IsVisible = false;

        DisconnectConnector(input);

        Connections.Add(new Connection(input, output));
    }


    internal void ClearWorks()
    {
        Works.Clear();
    }

    internal void AddWork(WorkBase job)
    {
        Works.Add(job);
    }


    internal void RemoveWork(WorkBase job)
    {
        Works.Remove(job);
    }



    #endregion
}