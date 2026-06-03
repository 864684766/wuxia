using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Placement;

/// <summary>
/// 构建农夫世界底边中心坐标（S080 + 可配置偏移）。
/// </summary>
public static class NewcomerVillageFarmerWorldPositionBuilder
{
  /// <summary>
  /// 计算农夫脚底世界坐标。
  /// </summary>
  /// <returns>世界底边中心。</returns>
  public static Vector2 Build()
  {
    var center = MapDebugSectorWorldCenterFromIdCalculator.ResolveCenter(
      NewcomerVillageFarmerPlacementConfig.SectorId);
    return ApplyOffset(center);
  }

  private static Vector2 ApplyOffset(Vector2 center)
  {
    float x = center.X + NewcomerVillageFarmerPlacementConfig.CenterOffsetWorldX;
    float y = center.Y + NewcomerVillageFarmerPlacementConfig.CenterOffsetWorldY;
    return new Vector2(x, y);
  }
}
