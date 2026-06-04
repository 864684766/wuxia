using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 行走动画列解析。
/// </summary>
public static class QgrwzNpcWalkColumnResolver
{
  /// <summary>
  /// 由计时解析行走列。
  /// </summary>
  public static int Resolve(float walkTimerSeconds)
  {
    float t = Wrap01(walkTimerSeconds / QgrwzNpcWalkAnimationConfig.CycleSeconds);
    int step = ResolveStepIndex(t);
    return QgrwzNpcWalkAnimationConfig.WalkColumns[step];
  }

  private static float Wrap01(float value)
  {
    float mod = value % 1f;
    return mod < 0f ? mod + 1f : mod;
  }

  private static int ResolveStepIndex(float t)
  {
    int count = QgrwzNpcWalkAnimationConfig.WalkColumns.Length;
    int index = (int)(t * count);
    if (index >= count)
      return count - 1;
    return index;
  }
}
