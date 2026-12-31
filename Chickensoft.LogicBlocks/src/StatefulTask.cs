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
    _scheduler = StatefulTaskCore.CurrentScheduler;
  }

  public StatefulTask Input<TInput>(
    Func<TInput> toInput
  ) where TInput : struct
  {
    StatefulTaskCore.Continue(
      Task,
      Stateful,
      _scheduler,
      TaskContinuationOptions.OnlyOnRanToCompletion,
      toInput
    );

    return this;
  }

  public StatefulTask ErrorInput<TInput>(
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

  public StatefulTask CanceledInput<TInput>(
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
