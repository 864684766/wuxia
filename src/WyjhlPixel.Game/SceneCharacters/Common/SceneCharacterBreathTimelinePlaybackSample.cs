namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 呼吸时间轴当前播放采样。
/// </summary>
/// <param name="IsTransition">是否为过渡叠化。</param>
/// <param name="HoldFrameIndex">停留时显示的帧。</param>
/// <param name="FromFrameIndex">过渡起点帧。</param>
/// <param name="ToFrameIndex">过渡终点帧。</param>
/// <param name="TransitionBlendT">过渡线性进度 [0,1]。</param>
public readonly record struct SceneCharacterBreathTimelinePlaybackSample(
  bool IsTransition,
  int HoldFrameIndex,
  int FromFrameIndex,
  int ToFrameIndex,
  float TransitionBlendT);
