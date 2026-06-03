using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 当主角站在建筑正前方时抬升排序 Y，避免被整栋遮挡。
/// </summary>
public static class PlayerBuildingFrontSortYResolver
{
  /// <summary>
  /// 计算单栋建筑对主角排序 Y 的抬升值。
  /// </summary>
  /// <param name="playerFeet">主角脚底坐标。</param>
  /// <param name="placement">建筑摆放。</param>
  /// <returns>抬升后的排序 Y；无重叠时不低于原始 Y。</returns>
  public static float ResolveForBuilding(Vector2 playerFeet, BuildingPlacementEntry placement)
  {
    if (!BuildingPlayerHorizontalOverlapChecker.Overlaps(playerFeet, placement))
      return playerFeet.Y;
    if (!IsNearOrSouthOfFootLine(
      playerFeet.Y,
      placement.WorldPosition.Y,
      BuildingDepthSortFrontToleranceResolver.Resolve(placement.SpriteId)))
      return playerFeet.Y;
    return placement.WorldPosition.Y + MapWorldDepthSortConfig.PlayerInFrontSortEpsilon;
  }

  private static bool IsNearOrSouthOfFootLine(
    float playerY,
    float buildingFootY,
    float tolerance)
  {
    return playerY >= buildingFootY - tolerance;
  }
}
