namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 由余弦相位解析相邻帧叠化（平滑过渡，不跳帧）。
/// </summary>
public static class SceneCharacterBreathAdjacentFrameBlendResolver
{
  /// <summary>
  /// 解析叠化采样。
  /// </summary>
  /// <param name="elapsedSeconds">动画秒数。</param>
  /// <param name="cycleSeconds">周期秒数。</param>
  /// <param name="frameCount">总帧数。</param>
  /// <returns>叠化采样。</returns>
  public static SceneCharacterBreathAdjacentFrameBlendSample Resolve(
    float elapsedSeconds,
    float cycleSeconds,
    int frameCount)
  {
    float phase = SceneCharacterBreathCosinePhase01Resolver.Resolve(
      elapsedSeconds, cycleSeconds);
    float frameFloat = phase * (frameCount - 1);
    int from = (int)System.MathF.Floor(frameFloat);
    int to = System.Math.Min(from + 1, frameCount - 1);
    float blend = SceneCharacterSmoothStepInterpolator.Evaluate(frameFloat - from);
    return new SceneCharacterBreathAdjacentFrameBlendSample(from, to, blend);
  }
}
