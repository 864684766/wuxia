using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 将圆心映射到 4px 物理网格并判定是否落在阻挡格内。
/// </summary>
public static class MapPhysicsWorldCenterBlockedChecker
{
  /// <summary>
  /// 圆心是否落在阻挡区（越界视为阻挡）。
  /// </summary>
  /// <param name="center">圆心世界坐标。</param>
  /// <param name="world">物理世界。</param>
  /// <returns>是否在阻挡区内。</returns>
  public static bool IsBlocked(Vector2 center, MapPhysicsCollisionWorld world)
  {
    var mask = world.BlockedMask;
    int tileX = TileIndex(center.X, mask.TileSize);
    int tileY = TileIndex(center.Y, mask.TileSize);
    return mask.IsBlocked(tileX, tileY);
  }

  private static int TileIndex(float worldCoord, int tileSize)
  {
    return (int)(worldCoord / tileSize);
  }
}
