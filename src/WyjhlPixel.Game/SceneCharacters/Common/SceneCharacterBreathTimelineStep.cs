namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 呼吸时间轴一步（停留或过渡）。
/// </summary>
/// <param name="Kind">阶段类型。</param>
/// <param name="FrameA">停留帧号，或过渡起点。</param>
/// <param name="FrameB">过渡终点（Hold 时与 A 相同）。</param>
/// <param name="DurationSeconds">本步时长（秒）。</param>
public readonly record struct SceneCharacterBreathTimelineStep(
  SceneCharacterBreathTimelinePhaseKind Kind,
  int FrameA,
  int FrameB,
  float DurationSeconds);
