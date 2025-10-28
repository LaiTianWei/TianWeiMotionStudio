using iPEBGMotionStudio.Services;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

/// <summary>
/// 条件判断工作：根据 Settings 的比较运算计算布尔结果。
/// 输入：左值/右值（object，占位以便连线）
/// 输出：为真/为假（object，占位输出）
/// </summary>
public class WorkCondition : WorkBase
{
    public override string WorkName { get; set; } = "条件判断";

    // 注意：为避免修改外部枚举，这里使用已有的枚举项
    public override WorkTypes ToolType => WorkTypes.WorkCondition;

    public override WorkSettingsBase Settings { get; set; } = new WorkConditionSettings();

    public WorkConditionSettings ConditionSettings => (WorkConditionSettings)Settings;

    public WorkCondition()
    {
        // 输入：左值/右值（作为参数连线占位，类型用 object 以兼容性最大化）
        Inputs.Add(new ConnectorViewModel("左值", ParaTypes.None, Id, true));
        Inputs.Add(new ConnectorViewModel("右值", ParaTypes.None, Id, true));

        // 输出：为真/为假（作为流转占位，类型用 object 以兼容性最大化）
        Outputs.Add(new ConnectorViewModel("结果", ParaTypes.Bool, Id));
    }


    protected override async Task<OperateResult> DoStartRunAsync()
    {
        WorkState = WorkStates.Running;

        try
        {
            // 若被暂停，则等待恢复或取消
            await PauseGate.WaitAsync(Cts.Token);

            bool result = Evaluate(ConditionSettings);

            LogServices.LogNormal($"{WorkName}：条件结果 = {result}");

            Outputs[0].Value = result;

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

    public override Task<OperateResult> PauseRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }

    public override Task<OperateResult> ResumeRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }

    public override Task<OperateResult> StopRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }

    private bool Evaluate(WorkConditionSettings setting)
    {
        switch (setting.Condition)
        {
            case Conditions.AlwaysTrue: return true;
            case Conditions.AlwaysFalse: return false;
        }

        var input1 = Inputs[0];
        var input2 = Inputs[1];
        var v1 = input1?.Value;
        var v2 = input2?.Value;
        if ((v1 is ValueType) && (v2 is ValueType))
        {  // 优先尝试数值比较
            if (double.TryParse(v1.ToString(), out var doubleV1) && double.TryParse(v2.ToString(), out var doubleV2))
            {
                return setting.Condition switch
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


        var str1 = input1?.Value?.ToString();
        var str2 = input2?.Value?.ToString();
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
}