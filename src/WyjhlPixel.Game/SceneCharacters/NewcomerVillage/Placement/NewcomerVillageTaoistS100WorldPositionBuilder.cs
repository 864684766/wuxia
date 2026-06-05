using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Placement;

/// <summary>
/// 构建道士 S100 世界底边中心（S100 + 可配置偏移）。
/// </summary>
public static class NewcomerVillageTaoistS100WorldPositionBuilder
{
  /// <summary>计算脚底世界坐标。</summary>
  public static Vector2 Build()
  {
    var center = MapDebugSectorWorldCenterFromIdCalculator.ResolveCenter(
      NewcomerVillageTaoistS100PlacementConfig.SectorId);
    float x = center.X + NewcomerVillageTaoistS100PlacementConfig.CenterOffsetWorldX;
    float y = center.Y + NewcomerVillageTaoistS100PlacementConfig.CenterOffsetWorldY;
    return new Vector2(x, y);
  }
}
