namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 构建呼吸时间轴步骤。
/// </summary>
public static class SceneCharacterBreathTimelineStepFactory
{
  /// <summary>
  /// 创建停留步。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <param name="durationSeconds">停留秒数。</param>
  /// <returns>时间轴步。</returns>
  public static SceneCharacterBreathTimelineStep Hold(int frameIndex, float durationSeconds)
  {
    return new SceneCharacterBreathTimelineStep(
      SceneCharacterBreathTimelinePhaseKind.Hold,
      frameIndex,
      frameIndex,
      durationSeconds);
  }

  /// <summary>
  /// 创建定长过渡步。
  /// </summary>
  /// <param name="fromFrame">起点帧。</param>
  /// <param name="toFrame">终点帧。</param>
  /// <param name="durationSeconds">过渡秒数（固定，不随周期变化）。</param>
  /// <returns>时间轴步。</returns>
  public static SceneCharacterBreathTimelineStep Transition(
    int fromFrame,
    int toFrame,
    float durationSeconds)
  {
    return new SceneCharacterBreathTimelineStep(
      SceneCharacterBreathTimelinePhaseKind.Transition,
      fromFrame,
      toFrame,
      durationSeconds);
  }
}
