using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Placement;

/// <summary>
/// 构建钓翁世界底边中心（S046 与 S058 中点，再偏向河流）。
/// </summary>
public static class NewcomerVillageFishermanS124WorldPositionBuilder
{
  /// <summary>计算脚底世界坐标。</summary>
  public static Vector2 Build()
  {
    var south = MapDebugSectorWorldCenterFromIdCalculator.ResolveCenter(
      NewcomerVillageFishermanS124PlacementConfig.SectorIdSouth);
    var north = MapDebugSectorWorldCenterFromIdCalculator.ResolveCenter(
      NewcomerVillageFishermanS124PlacementConfig.SectorIdNorth);
    float x = (south.X + north.X) * 0.5f
      + NewcomerVillageFishermanS124PlacementConfig.CenterOffsetWorldX;
    float y = (south.Y + north.Y) * 0.5f
      + NewcomerVillageFishermanS124PlacementConfig.CenterOffsetWorldY;
    return new Vector2(x, y);
  }
}
