namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判定单个世界点是否阻挡（门口 / 建筑 / 碰撞图像素）。
/// </summary>
public static class MapWalkabilityWorldPointBlockedChecker
{
  /// <summary>
  /// 世界点是否不可行走（默认障碍膨胀）。
  /// </summary>
  /// <param name="state">行走碰撞状态。</param>
  /// <param name="worldX">世界 X。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsBlocked(
    MapWalkabilityCollisionState state,
    float worldX,
    float worldY)
  {
    return IsBlockedAtInflate(state, worldX, worldY, null);
  }

  /// <summary>
  /// 世界点是否不可行走（指定障碍膨胀，null 用默认）。
  /// </summary>
  /// <param name="state">行走碰撞状态。</param>
  /// <param name="worldX">世界 X。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <param name="obstacleInflatePixels">膨胀半径；null 为 overlay 默认值。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsBlockedAtInflate(
    MapWalkabilityCollisionState state,
    float worldX,
    float worldY,
    int? obstacleInflatePixels)
  {
    int tx = TileX(state, worldX);
    int ty = TileY(state, worldY);
    if (IsEntranceWalkable(tx, ty))
      return false;
    if (IsBuildingBlocked(state, tx, ty))
      return true;
    return !IsTerrainWalkable(state, worldX, worldY, obstacleInflatePixels);
  }

  private static bool IsTerrainWalkable(
    MapWalkabilityCollisionState state,
    float worldX,
    float worldY,
    int? obstacleInflatePixels)
  {
    if (obstacleInflatePixels.HasValue)
    {
      return MapCollisionWorldWalkableChecker.IsWalkable(
        state.Collision, worldX, worldY, obstacleInflatePixels.Value);
    }
    return MapCollisionWorldWalkableChecker.IsWalkable(
      state.Collision, worldX, worldY);
  }

  private static bool IsEntranceWalkable(int tileX, int tileY)
  {
    return MapBuildingEntranceCorridorOverrideChecker.IsForcedWalkable(
      tileX, tileY);
  }

  private static bool IsBuildingBlocked(
    MapWalkabilityCollisionState state,
    int tileX,
    int tileY)
  {
    var mask = state.Mask;
    return MapWalkabilityBuildingTileBlockedChecker.IsBlocked(
      state.Buildings, mask.Columns, mask.Rows, tileX, tileY);
  }

  private static int TileX(MapWalkabilityCollisionState state, float worldX)
  {
    return (int)(worldX / state.Collision.TileSize);
  }

  private static int TileY(MapWalkabilityCollisionState state, float worldY)
  {
    return (int)(worldY / state.Collision.TileSize);
  }
}
