namespace iPEBGMotionStudio.Models;

public enum WorkStatusTypes
{
    /// <summary> 闲置 </summary>
    Idle,

    /// <summary>运行中 </summary>
    Running,

    /// <summary>已暂停 </summary>
    Paused,

    /// <summary>已完成 </summary>
    Completed,

    /// <summary>已停止 </summary>
    Stopped,

    /// <summary>警告 </summary>
    Wanning,

    /// <summary>错误 </summary>
    Error,
}
