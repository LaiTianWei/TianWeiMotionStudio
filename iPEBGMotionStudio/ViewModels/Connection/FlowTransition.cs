using System;

namespace iPEBGMotionStudio.ViewModels;

public sealed class FlowContext
{
    public FlowContext(WorkBase source, WorkBase target)
    {
        Source = source;
        Target = target;
    }

    public WorkBase Source { get; }
    public WorkBase Target { get; }
}

public class FlowTransition : Connection
{
    public FlowTransition(FlowInputOutput from, FlowInputOutput to)
    {
        GenerateStroke();
        Source = from;
        Target = to;
    }

    // 是否启用条件；false 时恒通过
    public bool UseCondition { get; set; }

    // 简单条件：不提供 Predicate 时作为兜底（默认 true 表示放行）
    public bool Condition { get; set; } = true;

    // 高级条件：基于上下文自定义判定。若设置，将优先生效
    public Func<FlowContext, bool>? Predicate { get; set; }

    // 评估是否允许“令牌”沿该边流动
    public bool CanPass(FlowContext ctx)
    {
        if (!UseCondition)
            return true;

        if (Predicate is not null)
            return SafeInvoke(Predicate, ctx);

        return Condition;
    }

    private static bool SafeInvoke(Func<FlowContext, bool> func, FlowContext ctx)
    {
        try
        {
            return func(ctx);
        }
        catch
        {
            // 出错按不通过处理，避免误触发
            return false;
        }
    }
}
