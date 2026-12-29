namespace Chickensoft.LogicBlocks;

internal static class StatefulTaskCore
{
  internal static TaskScheduler CurrentScheduler =>
    SynchronizationContext.Current is not null
      ? TaskScheduler.FromCurrentSynchronizationContext()
      : TaskScheduler.Current;

  internal static void Continue<TInput>(
    Task task,
    IStateful stateful,
    TaskScheduler scheduler,
    TaskContinuationOptions options,
    Func<TInput> toInput
  ) where TInput : struct =>
    stateful.TrackTask(
      task.ContinueWith(
        _ =>
        {
          if (stateful.Status == LogicBlockStatus.Started)
          {
            stateful.Input(toInput());
          }
        },
        CancellationToken.None,
        options,
        scheduler
      )
    );
}
