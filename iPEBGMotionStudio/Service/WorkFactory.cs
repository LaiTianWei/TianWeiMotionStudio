namespace iPEBGMotionStudio.Service;
public static class WorkFactory
{
    private static readonly List<Type> toolTypes =
    [
        //typeof(ImageAcqToolViewModel),
        //typeof(ImageFilterToolViewModel),
        //typeof(ImageScaleToolViewModel),
    ];

    private static readonly Dictionary<WorkTypes, Type> workTypeMap = new()
    {
        { WorkTypes.WorkCycle, typeof(WorkCycle) },
        { WorkTypes.WorkCondition, typeof(WorkCondition) },
        { WorkTypes.WorkDelay, typeof(WorkDelay) },
        { WorkTypes.SingleAxisMotion, typeof(SingleAxisMotion) },
        { WorkTypes.MultiAxisMotion, typeof(MultiAxisMotion) },
        { WorkTypes.WorkGroup, typeof(WorkGroup) }
    };


    public static List<WorkInfos> GetToolInfos()
    {
        List<WorkInfos> result = [];
        foreach (Type type in toolTypes)
        {
            var work = (WorkBase)Activator.CreateInstance(type);
            result.Add(work.GetInfos());
        }
        return result;
    }


    public static WorkBase CreateWork(WorkInfos info)
    {
        if (!workTypeMap.TryGetValue(info.WorkType, out Type workType))
        {
            return null;
        }
        return (WorkBase)Activator.CreateInstance(workType);
    }
}

