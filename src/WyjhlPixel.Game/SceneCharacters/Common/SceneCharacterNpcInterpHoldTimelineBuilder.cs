namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 构建插帧 Hold 时间轴（硬切重复步，像素风 NPC 标配）。
/// </summary>
public static class SceneCharacterNpcInterpHoldTimelineBuilder
{
  /// <summary>
  /// 往返呼吸：上行每帧重复 <paramref name="holdsPerKeyframe"/> 次，下行 <c>n-2…0</c> 同理。
  /// </summary>
  /// <param name="frameCount">关键帧数量。</param>
  /// <param name="stepSeconds">每步停留秒数。</param>
  /// <param name="holdsPerKeyframe">同一关键帧连续停留次数。</param>
  /// <returns>时间轴步骤。</returns>
  public static SceneCharacterBreathTimelineStep[] BuildPingPongBreath(
    int frameCount,
    float stepSeconds,
    int holdsPerKeyframe)
  {
    int n = System.Math.Max(1, frameCount);
    int holds = System.Math.Max(1, holdsPerKeyframe);
    int upSteps = n * holds;
    int downSteps = System.Math.Max(0, n - 1) * holds;
    var steps = new SceneCharacterBreathTimelineStep[upSteps + downSteps];
    int index = 0;
    for (int frame = 0; frame < n; frame++)
    {
      for (int h = 0; h < holds; h++)
        steps[index++] = SceneCharacterBreathTimelineStepFactory.Hold(frame, stepSeconds);
    }
    for (int frame = n - 2; frame >= 0; frame--)
    {
      for (int h = 0; h < holds; h++)
        steps[index++] = SceneCharacterBreathTimelineStepFactory.Hold(frame, stepSeconds);
    }
    return steps;
  }

  /// <summary>
  /// 按显式帧序列逐步 Hold（用于精灵表内真实中间帧）。
  /// </summary>
  /// <param name="frameSequence">每步帧索引。</param>
  /// <param name="stepSeconds">每步秒数。</param>
  /// <returns>时间轴步骤。</returns>
  public static SceneCharacterBreathTimelineStep[] BuildFromFrameSequence(
    int[] frameSequence,
    float stepSeconds)
  {
    var steps = new SceneCharacterBreathTimelineStep[frameSequence.Length];
    for (int i = 0; i < frameSequence.Length; i++)
      steps[i] = SceneCharacterBreathTimelineStepFactory.Hold(frameSequence[i], stepSeconds);
    return steps;
  }
}
