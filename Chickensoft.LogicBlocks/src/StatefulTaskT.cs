namespace Chickensoft.LogicBlocks;

public readonly struct StatefulTask<TValue>
{
  public Task<TValue> Task { get; }
  public IStateful Stateful { get; }

  private readonly TaskScheduler _scheduler;

  internal StatefulTask(Task<TValue> task, IStateful stateful)
  {
    Task = task;
    Stateful = stateful;
    _scheduler = StatefulTaskCore.CurrentScheduler;
  }

  public StatefulTask<TValue> Input<TInput>(
    Func<TValue, TInput> toInput
  ) where TInput : struct
  {
    var task = Task;

    StatefulTaskCore.Continue(
      task,
      Stateful,
      _scheduler,
      TaskContinuationOptions.OnlyOnRanToCompletion,
      () => toInput(task.Result)
    );

    return this;
  }

  public StatefulTask<TValue> ErrorInput<TInput>(
    Func<Exception, TInput> toInput
  ) where TInput : struct
  {
    var task = Task;

    StatefulTaskCore.Continue(
      task,
      Stateful,
      _scheduler,
      TaskContinuationOptions.OnlyOnFaulted,
      () => toInput(task.Exception)
    );

    return this;
  }

  public StatefulTask<TValue> CanceledInput<TInput>(
    Func<TInput> toInput
  ) where TInput : struct
  {
    StatefulTaskCore.Continue(
      Task,
      Stateful,
      _scheduler,
      TaskContinuationOptions.OnlyOnCanceled,
      toInput
    );

    return this;
  }
}
