namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 固定「停留 + 定长过渡」时间轴解析（过渡时长恒定，避免忽慢忽快）。
/// </summary>
public static class SceneCharacterBreathFixedTimelineResolver
{
  /// <summary>
  /// 解析当前播放采样。
  /// </summary>
  /// <param name="elapsedSeconds">累计动画秒数。</param>
  /// <param name="steps">时间轴步骤表。</param>
  /// <returns>播放采样。</returns>
  public static SceneCharacterBreathTimelinePlaybackSample Resolve(
    float elapsedSeconds,
    SceneCharacterBreathTimelineStep[] steps)
  {
    float cycle = SumDuration(steps);
    float t = WrapTime(elapsedSeconds, cycle);
    int stepIndex = FindStepIndex(t, steps);
    return BuildSample(t, steps, stepIndex);
  }

  private static float SumDuration(SceneCharacterBreathTimelineStep[] steps)
  {
    float sum = 0f;
    for (int i = 0; i < steps.Length; i++)
      sum += steps[i].DurationSeconds;
    return sum;
  }

  private static float WrapTime(float elapsed, float cycle)
  {
    if (cycle <= 0f)
      return 0f;
    float mod = elapsed % cycle;
    return mod < 0f ? mod + 1f : mod;
  }

  private static int FindStepIndex(float t, SceneCharacterBreathTimelineStep[] steps)
  {
    float acc = 0f;
    for (int i = 0; i < steps.Length; i++)
    {
      acc += steps[i].DurationSeconds;
      if (t < acc)
        return i;
    }
    return steps.Length - 1;
  }

  private static SceneCharacterBreathTimelinePlaybackSample BuildSample(
    float t,
    SceneCharacterBreathTimelineStep[] steps,
    int stepIndex)
  {
    var step = steps[stepIndex];
    float progress = ComputeStepProgress(t, steps, stepIndex);
    return MapStepToSample(step, progress);
  }

  private static float ComputeStepProgress(
    float t,
    SceneCharacterBreathTimelineStep[] steps,
    int stepIndex)
  {
    float start = 0f;
    for (int i = 0; i < stepIndex; i++)
      start += steps[i].DurationSeconds;
    float len = steps[stepIndex].DurationSeconds;
    if (len <= 0f)
      return 0f;
    return (t - start) / len;
  }

  private static SceneCharacterBreathTimelinePlaybackSample MapStepToSample(
    SceneCharacterBreathTimelineStep step,
    float progress)
  {
    if (step.Kind == SceneCharacterBreathTimelinePhaseKind.Hold)
      return BuildHoldSample(step.FrameA);
    return BuildTransitionSample(step.FrameA, step.FrameB, progress);
  }

  private static SceneCharacterBreathTimelinePlaybackSample BuildHoldSample(int frame)
  {
    return new SceneCharacterBreathTimelinePlaybackSample(
      false, frame, frame, frame, 0f);
  }

  private static SceneCharacterBreathTimelinePlaybackSample BuildTransitionSample(
    int from,
    int to,
    float progress)
  {
    float t = SceneCharacterSmoothStepInterpolator.Evaluate(progress);
    return new SceneCharacterBreathTimelinePlaybackSample(
      true, from, from, to, t);
  }
}
