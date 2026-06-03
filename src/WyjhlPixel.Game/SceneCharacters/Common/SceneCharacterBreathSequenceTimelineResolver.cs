namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 按显式帧序列与逐步时长解析呼吸时间轴采样。
/// </summary>
public static class SceneCharacterBreathSequenceTimelineResolver
{
  /// <summary>
  /// 解析当前时间轴采样。
  /// </summary>
  /// <param name="elapsedSeconds">累计动画秒数。</param>
  /// <param name="frameSequence">帧索引序列（可含重复以实现停留）。</param>
  /// <param name="stepDurationsSeconds">与序列等长的每步时长。</param>
  /// <returns>时间轴采样。</returns>
  public static SceneCharacterBreathTimelineSample Resolve(
    float elapsedSeconds,
    int[] frameSequence,
    float[] stepDurationsSeconds)
  {
    float cycle = SumDurations(stepDurationsSeconds);
    float t = WrapTime(elapsedSeconds, cycle);
    int step = FindStepIndex(t, stepDurationsSeconds);
    float progress = ComputeStepProgress(t, step, stepDurationsSeconds);
    int current = frameSequence[step];
    int previous = ResolvePreviousFrame(frameSequence, step);
    return new SceneCharacterBreathTimelineSample(current, previous, progress);
  }

  private static float SumDurations(float[] durations)
  {
    float sum = 0f;
    for (int i = 0; i < durations.Length; i++)
      sum += durations[i];
    return sum;
  }

  private static float WrapTime(float elapsed, float cycle)
  {
    if (cycle <= 0f)
      return 0f;
    float mod = elapsed % cycle;
    return mod < 0f ? mod + cycle : mod;
  }

  private static int FindStepIndex(float t, float[] durations)
  {
    float acc = 0f;
    for (int i = 0; i < durations.Length; i++)
    {
      acc += durations[i];
      if (t < acc)
        return i;
    }
    return durations.Length - 1;
  }

  private static float ComputeStepProgress(float t, int step, float[] durations)
  {
    float start = 0f;
    for (int i = 0; i < step; i++)
      start += durations[i];
    float len = durations[step];
    if (len <= 0f)
      return 0f;
    return (t - start) / len;
  }

  private static int ResolvePreviousFrame(int[] sequence, int step)
  {
    int count = sequence.Length;
    int prevStep = step - 1;
    if (prevStep < 0)
      prevStep = count - 1;
    return sequence[prevStep];
  }
}
