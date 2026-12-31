namespace Chickensoft.LogicBlocks.Tests;

using Fixtures;
using Shouldly;

public class StatefulTaskCoreTest
{
  private static TestLogicBlockState.Input.TestInput TestInput() => new();

  [Fact]
  public async Task DeliversInputWhenTaskReachesSelectedOutcome()
  {
    var state = new TestLogicBlockState();
    var tester = state.Test();
    var tcs = new TaskCompletionSource<bool>();

    StatefulTaskCore.Continue(
      tcs.Task,
      tester,
      StatefulTaskCore.CurrentScheduler,
      TaskContinuationOptions.OnlyOnRanToCompletion,
      TestInput
    );

    tcs.SetResult(true);
    await tester.Task;

    tester.Inputs.ShouldContain(TestInput());
  }

  [Fact]
  public async Task SkipsInputWhenTaskOutcomeDoesNotMatchOptions()
  {
    var state = new TestLogicBlockState();
    var tester = state.Test();
    var tcs = new TaskCompletionSource<bool>();
    var invoked = false;

    StatefulTaskCore.Continue(
      tcs.Task,
      tester,
      StatefulTaskCore.CurrentScheduler,
      TaskContinuationOptions.OnlyOnRanToCompletion,
      () =>
      {
        invoked = true;
        return TestInput();
      }
    );

    tcs.SetCanceled();
    await tester.Task;

    invoked.ShouldBeFalse();
    tester.Inputs.ShouldBeEmpty();
  }

  [Fact]
  public async Task SkipsInputWhenStatefulIsStopped()
  {
    var state = new TestLogicBlockState();
    var tester = state.Test();
    var tcs = new TaskCompletionSource<bool>();

    StatefulTaskCore.Continue(
      tcs.Task,
      tester,
      StatefulTaskCore.CurrentScheduler,
      TaskContinuationOptions.OnlyOnRanToCompletion,
      TestInput
    );

    tester.Stop();

    tcs.SetResult(true);
    await tester.Task;

    tester.Inputs.ShouldBeEmpty();
  }

  [Fact]
  public async Task SkipsInputWhenStatefulIsDisposed()
  {
    var state = new TestLogicBlockState();
    var tester = state.Test();
    var tcs = new TaskCompletionSource<bool>();

    StatefulTaskCore.Continue(
      tcs.Task,
      tester,
      StatefulTaskCore.CurrentScheduler,
      TaskContinuationOptions.OnlyOnRanToCompletion,
      TestInput
    );

    tester.Dispose();

    tcs.SetResult(true);
    await tester.Task;

    tester.Inputs.ShouldBeEmpty();
  }

  [Fact]
  public async Task TracksContinuationOnStateful()
  {
    var state = new TestLogicBlockState();
    var tester = state.Test();
    var tcs = new TaskCompletionSource<bool>();

    StatefulTaskCore.Continue(
      tcs.Task,
      tester,
      StatefulTaskCore.CurrentScheduler,
      TaskContinuationOptions.OnlyOnRanToCompletion,
      TestInput
    );

    tester.Task.IsCompleted.ShouldBeFalse();

    tcs.SetResult(true);
    await tester.Task;

    tester.Task.IsCompleted.ShouldBeTrue();
  }

  [Fact]
  public async Task UsesCurrentSchedulerWhenNoSynchronizationContext()
  {
    var previous = SynchronizationContext.Current;
    try
    {
      SynchronizationContext.SetSynchronizationContext(null);

      var state = new TestLogicBlockState();
      var tester = state.Test();
      var tcs = new TaskCompletionSource<bool>();

      StatefulTaskCore.CurrentScheduler.ShouldBe(TaskScheduler.Current);

      StatefulTaskCore.Continue(
        tcs.Task,
        tester,
        StatefulTaskCore.CurrentScheduler,
        TaskContinuationOptions.OnlyOnRanToCompletion,
        TestInput
      );

      tcs.SetResult(true);
      await tester.Task;

      tester.Inputs.ShouldContain(TestInput());
    }
    finally
    {
      SynchronizationContext.SetSynchronizationContext(previous);
    }
  }
}
