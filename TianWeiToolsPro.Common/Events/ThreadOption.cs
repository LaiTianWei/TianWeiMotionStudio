namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Specifies on which thread a Prism.Events.PubSubEvent`1 subscriber will be called.
public enum ThreadOption
{
    //
    // 摘要:
    //     The call is done on the same thread on which the Prism.Events.PubSubEvent`1 was
    //     published.
    PublisherThread,
    //
    // 摘要:
    //     The call is done on the UI thread.
    UIThread,
    //
    // 摘要:
    //     The call is done asynchronously on a background thread.
    BackgroundThread
}
