using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 解析脚底碰撞采样线的世界 Y。
/// </summary>
public static class MapWorldPlayerCollisionFootYResolver
{
  /// <summary>
  /// 脚底采样线 Y（略上移，贴鞋底）。
  /// </summary>
  /// <param name="feetBottomCenterY">精灵底边中心 Y。</param>
  /// <returns>采样线 Y。</returns>
  public static float Resolve(float feetBottomCenterY)
  {
    return feetBottomCenterY - NewcomerVillagePlayerCollisionConfig.FootInsetFromBottom;
  }
}
