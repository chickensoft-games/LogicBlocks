namespace Chickensoft.LogicBlocks;

public readonly struct StatefulTask
{
  public Task Task { get; }
  public IStateful Stateful { get; }

  private readonly TaskScheduler _scheduler;

  internal StatefulTask(Task task, IStateful stateful)
  {
    Task = task;
    Stateful = stateful;
    _scheduler = SynchronizationContext.Current is not null
      ? TaskScheduler.FromCurrentSynchronizationContext()
      : TaskScheduler.Current;
  }

  public StatefulTask Input<TInput>(
    Func<TInput> toInput
  ) where TInput : struct
  {
    var stateful = Stateful;

    stateful.TrackTask(
      Task.ContinueWith(
        t =>
        {
          if (stateful.Status == LogicBlockStatus.Started)
          {
            stateful.Input(toInput());
          }
        },
        CancellationToken.None,
        TaskContinuationOptions.OnlyOnRanToCompletion,
        _scheduler
      )
    );

    return this;
  }

  public StatefulTask ErrorInput<TInput>(
    Func<Exception, TInput> toInput
  ) where TInput : struct
  {
    var stateful = Stateful;

    stateful.TrackTask(
      Task.ContinueWith(
        t =>
        {
          if (stateful.Status == LogicBlockStatus.Started)
          {
            stateful.Input(toInput(t.Exception));
          }
        },
        CancellationToken.None,
        TaskContinuationOptions.OnlyOnFaulted,
        _scheduler
      )
    );

    return this;
  }

  public StatefulTask CanceledInput<TInput>(
    Func<TInput> toInput
  ) where TInput : struct
  {
    var stateful = Stateful;

    stateful.TrackTask(
      Task.ContinueWith(
        t =>
        {
          if (stateful.Status == LogicBlockStatus.Started)
          {
            stateful.Input(toInput());
          }
        },
        CancellationToken.None,
        TaskContinuationOptions.OnlyOnCanceled,
        _scheduler
      )
    );

    return this;
  }
}
