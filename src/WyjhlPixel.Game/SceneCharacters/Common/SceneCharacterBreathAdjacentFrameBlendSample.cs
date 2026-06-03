namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 相邻呼吸帧叠化采样（仅 To = From+1）。
/// </summary>
/// <param name="FromFrameIndex">低帧索引。</param>
/// <param name="ToFrameIndex">高帧索引。</param>
/// <param name="BlendT">叠化系数 [0,1]（已 smoothstep）。</param>
public readonly record struct SceneCharacterBreathAdjacentFrameBlendSample(
  int FromFrameIndex,
  int ToFrameIndex,
  float BlendT);
