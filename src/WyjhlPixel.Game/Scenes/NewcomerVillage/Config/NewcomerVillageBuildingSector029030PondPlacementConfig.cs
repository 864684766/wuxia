using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 装饰水池（buildSprites #15）摆放：落在 S029/S030/S041/S042 四块交界。
/// </summary>
public static class NewcomerVillageBuildingSector029030PondPlacementConfig
{
  /// <summary>buildSprites 石砌水池精灵编号。</summary>
  public const int PondSpriteId = 15;

  /// <summary>
  /// 读取水池底部中心世界坐标（由四块并集计算）。
  /// </summary>
  /// <returns>底部中心。</returns>
  public static Vector2 ReadBottomCenter()
  {
    return NewcomerVillageBuildingPondPlacementCenterCalculator.Compute();
  }
}
