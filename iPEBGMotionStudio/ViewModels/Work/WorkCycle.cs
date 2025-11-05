using iPEBGMotionStudio.Services;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

/// <summary> 条件判断工作：根据 Settings 的比较运算计算布尔结果。 </summary>
public class WorkCycle : WorkBase
{
    public override string WorkName { get; set; } = "条件判断";

    // 注意：为避免修改外部枚举，这里使用已有的枚举项
    public override WorkTypes ToolType => WorkTypes.WorkCondition;

    public override WorkSettingsBase Settings { get; set; } = new WorkCycleSettings();

    public WorkCycleSettings CycleSettings => (WorkCycleSettings)Settings;

    private int cycleCount = 0;
    private bool isResetTriggered = false;

    public WorkCycle()
    {
        // 输入：左值/右值（作为参数连线占位，类型用 object 以兼容性最大化）
        ValueInputs.Add(new ValueInput("左值", ParaTypes.Double, Id));
        ValueInputs.Add(new ValueInput("右值", ParaTypes.Double, Id));

        // 值输出
        ValueOutputs.Add(new ValueOutput("循环次数", ParaTypes.Int, Id));

        // 流程输入
        FlowInputs.Add(new FlowInput("执行", Id)); // 主执行入口
        FlowInputs.Add(new FlowInput("循环", Id)); // 重置入口

        // 流程输出：为真/为假
        FlowOutputs.Add(new FlowOutput("真", Id));
        FlowOutputs.Add(new FlowOutput("假", Id));
    }


    protected override async Task<OperateResult> DoStartRunAsync()
    {
        WorkState = WorkStates.Running;
        // 每次运行时先重置选择，避免上一次运行的状态污染
        SelectedFlowOutputIndex = null;

        try
        {
            // 若被暂停，则等待恢复或取消
            await pauseGate.WaitAsync(cts.Token);

            // 如果是由“重置”端口触发的，则重置计数器
            if (isResetTriggered)
            {
                cycleCount = 0;
                ValueOutputs[0].ParaValue = cycleCount;
                LogServices.LogNormal($"{WorkName}：循环计数已重置");
                isResetTriggered = false; // 重置标志位
            }

            ValueOutputs[0].ParaValue = cycleCount;

            bool result = Evaluate(CycleSettings);

            LogServices.LogNormal($"{WorkName}：第 {cycleCount} 次执行，条件结果 = {result}");

            // 设置自身状态，以表明选择了哪个流程出口
            SelectedFlowOutputIndex = result ? 0 : 1; // 0 for True, 1 for False

            WorkState = WorkStates.Completed;
            return OperateResult.Success($"{WorkName}已完成，条件结果={result}");
        }
        catch (OperationCanceledException)
        {
            WorkState = WorkStates.Stopped;
            return OperateResult.Success($"{WorkName}已取消");
        }
        catch (Exception ex)
        {
            WorkState = WorkStates.Error;
            return OperateResult.Failure($"{WorkName}出错：{ex.Message}");
        }
    }

    public override async Task<OperateResult> PauseRunAsync()
    {
        if (WorkState == WorkStates.Running)
        {
            pauseGate.Reset();
            WorkState = WorkStates.Paused;
        }

        var operateResult = OperateResult.Success($"{WorkName}已暂停");
        var result = await Task.FromResult(operateResult);
        return result;
    }

    public override async Task<OperateResult> ResumeRunAsync()
    {
        if (WorkState == WorkStates.Paused)
        {
            pauseGate.Set();
            WorkState = WorkStates.Running;
        }

        var operateResult = OperateResult.Success($"{WorkName}已恢复");
        var result = await Task.FromResult(operateResult);
        return result;
    }


    public override async Task<OperateResult> StopRunAsync()
    {
        cycleCount = 0;
        // 触发取消（幂等）
        if (!cts.IsCancellationRequested)
        {
            await cts.CancelAsync();
        }

        // 若处于暂停，先唤醒以尽快响应取消
        pauseGate.Set();
        WorkState = WorkStates.Stopped;

        var operateResult = OperateResult.Success($"{WorkName}已停止");
        var result = await Task.FromResult(operateResult);
        return result;
    }


    private bool Evaluate(WorkCycleSettings setting)
    {
        // 模式1：按固定次数循环
        if (setting.IsUseMaxCycle)
        {
            return EvaluateByCycleCount(setting);
        }

        return EvaluateByCycleCondintions(setting);
    }

    private bool EvaluateByCycleCount(WorkCycleSettings setting)
    {
        // 如果当前循环次数小于设定的最大次数，则条件为真，继续循环
        if (cycleCount < setting.MaxCycleCount)
        {
            cycleCount++;
            return true;
        }
        cycleCount = 0;
        return false;
    }


    private bool EvaluateByCycleCondintions(WorkCycleSettings setting)
    {
        // 模式2：按条件判断循环
        switch (setting.Condition)
        {
            case Conditions.AlwaysTrue: return true;
            case Conditions.AlwaysFalse: return false;
        }

        var input1 = ValueInputs[0];
        var input2 = ValueInputs[1];

        if (input1.ParaType != input2.ParaType)
        {
            return false; // 类型不匹配时视为不相等
        }

        var v1 = input1?.ParaValue;
        var v2 = input2?.ParaValue;

        switch (input1.ParaType)
        {
            case ParaTypes.None:
                break;
            case ParaTypes.Bool:
                return BoolEvaluate(setting.Condition, v1, v2);

            case ParaTypes.Byte:
            case ParaTypes.Short:
            case ParaTypes.Int:
            case ParaTypes.Float:
            case ParaTypes.Double:
                return NumberEvaluate(setting.Condition, v1, v2);

            case ParaTypes.BoolList:
            case ParaTypes.ByteList:
            case ParaTypes.ShortList:
            case ParaTypes.IntList:
            case ParaTypes.FloatList:
            case ParaTypes.DoubleList:
                break;


            case ParaTypes.String:
                break;
            case ParaTypes.StringList:
                break;
            case ParaTypes.Point2d:
                break;
            case ParaTypes.Point2dList:
                break;
            case ParaTypes.Point3d:
                break;
            case ParaTypes.Point3dList:
                break;
            default:
                break;
        }

        var str1 = input1?.ParaValue?.ToString();
        var str2 = input2?.ParaValue?.ToString();
        // 退化为字符串比较（大小写敏感，按需要可调整）
        int cmp = string.CompareOrdinal(str1, str2);
        return setting.Condition switch
        {
            Conditions.Equal => cmp == 0,
            Conditions.NotEqual => cmp != 0,
            // 其余操作在非数字场景下视为 false
            _ => false
        };
    }


    private static bool BoolEvaluate(Conditions condition, object v1, object v2)
    {
        return condition switch
        {
            Conditions.Equal => v1 == v2,
            Conditions.NotEqual => v1 != v2,
            _ => false
        };
    }

    /// <summary> 数字比较 </summary>
    private static bool NumberEvaluate(Conditions condition, object v1, object v2)
    {
        if (!double.TryParse(v1.ToString(), out var doubleV1) || !double.TryParse(v2.ToString(), out var doubleV2))
        {
            return false; // 无法转换为数字时视为不相等
        }

        return condition switch
        {
            Conditions.Equal => doubleV1 == doubleV2,
            Conditions.NotEqual => doubleV1 != doubleV2,
            Conditions.Greater => doubleV1 > doubleV2,
            Conditions.GreaterOrEqual => doubleV1 >= doubleV2,
            Conditions.Less => doubleV1 < doubleV2,
            Conditions.LessOrEqual => doubleV1 <= doubleV2,
            _ => false
        };

    }
}