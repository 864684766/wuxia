using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Placement;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Placement;

/// <summary>
/// 构建乞丐老人出生脚底坐标。
/// </summary>
public static class QgrwzNpcWorldPositionBuilder
{
  /// <summary>
  /// 计算世界底边中心。
  /// </summary>
  public static Vector2 Build()
  {
    var center = MapDebugSectorWorldCenterFromIdCalculator.ResolveCenter(
      QgrwzNpcPlacementConfig.SectorId);
    return new Vector2(
      center.X + QgrwzNpcPlacementConfig.CenterOffsetWorldX,
      center.Y + QgrwzNpcPlacementConfig.CenterOffsetWorldY);
  }
}
