namespace iPEBGMotionStudio.Service;
public static class WorkFactory
{
    private static readonly List<Type> toolTypes =
    [
        //typeof(ImageAcqToolViewModel),
        //typeof(ImageFilterToolViewModel),
        //typeof(ImageScaleToolViewModel),
    ];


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
        WorkBase work = null;
        switch (info.WorkType)
        {
            case WorkTypes.WorkCondition:
                work = new WorkCondition();
                break;

            case WorkTypes.WorkDelay:
                work = new WorkDelay();
                break;

            case WorkTypes.SingleAxisMotion:
                work = new SingleAxisMotion();
                break;
            case WorkTypes.MultiAxisMotion:
                work = new MultiAxisMotion();
                break;

            case WorkTypes.WorkGroup:
                work = new WorkGroup();
                break;

            default:
                break;
        }
        return work;
    }
}

