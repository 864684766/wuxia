using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 由行走计时解析平滑乒乓步帧列。
/// </summary>
public static class NewcomerVillagePlayerWalkColumnResolver
{
  /// <summary>
  /// 解析当前行走帧列。
  /// </summary>
  /// <param name="walkTimerSeconds">行走累计秒数。</param>
  /// <returns>列索引 0/1/2。</returns>
  public static int Resolve(float walkTimerSeconds)
  {
    float t = Wrap01(walkTimerSeconds / NewcomerVillagePlayerWalkAnimationConfig.CycleSeconds);
    int step = ResolveStepIndex(t);
    return NewcomerVillagePlayerWalkAnimationConfig.WalkColumns[step];
  }

  private static float Wrap01(float value)
  {
    float mod = value % 1f;
    return mod < 0f ? mod + 1f : mod;
  }

  private static int ResolveStepIndex(float t)
  {
    int count = NewcomerVillagePlayerWalkAnimationConfig.WalkColumns.Length;
    int index = (int)(t * count);
    if (index >= count)
      return count - 1;
    return index;
  }
}
