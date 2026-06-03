namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 呼吸时间轴当前采样（当前帧、邻帧与步内进度）。
/// </summary>
/// <param name="CurrentFrameIndex">当前显示帧索引。</param>
/// <param name="PreviousFrameIndex">上一时间步帧索引（用于插值/叠化）。</param>
/// <param name="StepProgress">当前步内进度 [0,1)。</param>
public readonly record struct SceneCharacterBreathTimelineSample(
  int CurrentFrameIndex,
  int PreviousFrameIndex,
  float StepProgress);
