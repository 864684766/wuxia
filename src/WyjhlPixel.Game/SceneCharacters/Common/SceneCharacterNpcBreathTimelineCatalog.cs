namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 由 <see cref="SceneCharacterNpcAnimationSpec"/> 生成 NPC 呼吸时间轴。
/// </summary>
public static class SceneCharacterNpcBreathTimelineCatalog
{
  /// <summary>
  /// 解析当前规格应播放的时间轴步骤表。
  /// </summary>
  /// <param name="spec">NPC 动画规格。</param>
  /// <returns>步骤表。</returns>
  public static SceneCharacterBreathTimelineStep[] GetActiveTimelineSteps(
    SceneCharacterNpcAnimationSpec spec)
  {
    return spec.TransitionMode switch
    {
      SceneCharacterBreathTransitionMode.Crossfade => BuildCrossfade(spec),
      SceneCharacterBreathTransitionMode.InterpHold => BuildInterpHold(spec),
      _ => BuildHardCut(spec),
    };
  }

  private static SceneCharacterBreathTimelineStep[] BuildInterpHold(
    SceneCharacterNpcAnimationSpec spec)
  {
    if (spec.CustomInterpHoldFrameSequence is { Length: > 0 } custom)
    {
      return SceneCharacterNpcInterpHoldTimelineBuilder.BuildFromFrameSequence(
        custom, spec.HoldInterpStepSeconds);
    }
    return SceneCharacterNpcInterpHoldTimelineBuilder.BuildPingPongBreath(
      spec.FrameCount,
      spec.HoldInterpStepSeconds,
      spec.InterpHoldsPerKeyframe);
  }

  private static SceneCharacterBreathTimelineStep[] BuildHardCut(
    SceneCharacterNpcAnimationSpec spec)
  {
    int n = System.Math.Max(1, spec.FrameCount);
    if (n == 1)
    {
      return new[]
      {
        SceneCharacterBreathTimelineStepFactory.Hold(0, spec.HoldEndSeconds),
      };
    }
    var steps = new SceneCharacterBreathTimelineStep[n + (n - 1)];
    int index = 0;
    for (int frame = 0; frame < n; frame++)
    {
      float duration = frame == 0 || frame == n - 1
        ? spec.HoldEndSeconds
        : spec.HoldMidSeconds;
      steps[index++] = SceneCharacterBreathTimelineStepFactory.Hold(frame, duration);
    }
    for (int frame = n - 2; frame >= 0; frame--)
    {
      float duration = frame == 0 ? spec.HoldEndSeconds : spec.HoldMidSeconds;
      steps[index++] = SceneCharacterBreathTimelineStepFactory.Hold(frame, duration);
    }
    return steps;
  }

  private static SceneCharacterBreathTimelineStep[] BuildCrossfade(
    SceneCharacterNpcAnimationSpec spec)
  {
    int n = System.Math.Max(1, spec.FrameCount);
    float t = spec.CrossfadeTransitionSeconds;
    if (n == 1)
    {
      return new[]
      {
        SceneCharacterBreathTimelineStepFactory.Hold(0, spec.HoldEndSeconds),
      };
    }
    int stepCount = n + (n - 1) + System.Math.Max(0, n - 2);
    var steps = new SceneCharacterBreathTimelineStep[stepCount];
    int index = 0;
    steps[index++] = SceneCharacterBreathTimelineStepFactory.Hold(0, spec.HoldEndSeconds);
    for (int frame = 1; frame < n; frame++)
    {
      steps[index++] = SceneCharacterBreathTimelineStepFactory.Transition(
        frame - 1, frame, t);
      float hold = frame == n - 1 ? spec.HoldEndSeconds : spec.HoldMidSeconds;
      steps[index++] = SceneCharacterBreathTimelineStepFactory.Hold(frame, hold);
    }
    for (int frame = n - 2; frame >= 1; frame--)
    {
      steps[index++] = SceneCharacterBreathTimelineStepFactory.Transition(
        frame + 1, frame, t);
      steps[index++] = SceneCharacterBreathTimelineStepFactory.Hold(frame, spec.HoldMidSeconds);
    }
    steps[index] = SceneCharacterBreathTimelineStepFactory.Transition(1, 0, t);
    return steps;
  }
}
