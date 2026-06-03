using System;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 余弦缓动呼吸相位（0→1→0，单周期一次吸呼）。
/// </summary>
public static class SceneCharacterBreathCosinePhase01Resolver
{
  /// <summary>
  /// 解析归一化相位 [0,1]。
  /// </summary>
  /// <param name="elapsedSeconds">累计秒数。</param>
  /// <param name="cycleSeconds">周期秒数。</param>
  /// <returns>相位。</returns>
  public static float Resolve(float elapsedSeconds, float cycleSeconds)
  {
    if (cycleSeconds <= 0f)
      return 0f;
    float t = Wrap01(elapsedSeconds / cycleSeconds);
    return (1f - MathF.Cos(t * MathF.PI)) * 0.5f;
  }

  private static float Wrap01(float value)
  {
    float mod = value % 1f;
    return mod < 0f ? mod + 1f : mod;
  }
}
