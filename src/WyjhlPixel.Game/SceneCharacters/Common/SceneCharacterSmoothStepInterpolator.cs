namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 平滑插值曲线（减轻帧间跳变）。
/// </summary>
public static class SceneCharacterSmoothStepInterpolator
{
  /// <summary>
  /// 计算 smoothstep(t)。
  /// </summary>
  /// <param name="t">线性进度 [0,1]。</param>
  /// <returns>平滑后的 [0,1]。</returns>
  public static float Evaluate(float t)
  {
    float clamped = Clamp01(t);
    return clamped * clamped * (3f - 2f * clamped);
  }

  private static float Clamp01(float value)
  {
    if (value < 0f)
      return 0f;
    if (value > 1f)
      return 1f;
    return value;
  }
}
