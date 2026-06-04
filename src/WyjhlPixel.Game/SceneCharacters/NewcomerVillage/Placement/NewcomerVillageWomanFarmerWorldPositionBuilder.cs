using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Placement;

/// <summary>
/// 构建农妇世界底边中心坐标（S115 + 可配置偏移）。
/// </summary>
public static class NewcomerVillageWomanFarmerWorldPositionBuilder
{
  /// <summary>
  /// 计算农妇脚底世界坐标。
  /// </summary>
  /// <returns>世界底边中心。</returns>
  public static Vector2 Build()
  {
    var center = MapDebugSectorWorldCenterFromIdCalculator.ResolveCenter(
      NewcomerVillageWomanFarmerPlacementConfig.SectorId);
    return ApplyOffset(center);
  }

  private static Vector2 ApplyOffset(Vector2 center)
  {
    float x = center.X + NewcomerVillageWomanFarmerPlacementConfig.CenterOffsetWorldX;
    float y = center.Y + NewcomerVillageWomanFarmerPlacementConfig.CenterOffsetWorldY;
    return new Vector2(x, y);
  }
}
