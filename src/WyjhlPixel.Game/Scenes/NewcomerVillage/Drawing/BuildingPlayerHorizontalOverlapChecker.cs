using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 判定主角脚底是否与建筑水平占位重叠。
/// </summary>
public static class BuildingPlayerHorizontalOverlapChecker
{
  /// <summary>
  /// 判定主角是否落在建筑水平占位范围内。
  /// </summary>
  /// <param name="playerFeet">主角脚底世界坐标。</param>
  /// <param name="placement">建筑摆放。</param>
  /// <returns>是否水平重叠。</returns>
  public static bool Overlaps(Vector2 playerFeet, BuildingPlacementEntry placement)
  {
    float halfW = BuildingWorldFootprintHalfWidthCalculator.GetHalfWidth(placement.SpriteId);
    float margin = MapWorldDepthSortConfig.PlayerHorizontalOverlapMarginPixels;
    float left = placement.WorldPosition.X - halfW - margin;
    float right = placement.WorldPosition.X + halfW + margin;
    return playerFeet.X >= left && playerFeet.X <= right;
  }
}
