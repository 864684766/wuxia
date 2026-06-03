using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 按精灵编号解析建筑正前方深度排序容差。
/// </summary>
public static class BuildingDepthSortFrontToleranceResolver
{
  /// <summary>
  /// 获取建筑底边判定容差（世界像素）。
  /// </summary>
  /// <param name="spriteId">精灵编号。</param>
  /// <returns>容差像素。</returns>
  public static float Resolve(int spriteId)
  {
    if (spriteId == NewcomerVillageBuildingSector027PlacementConfig.LargeHouseSpriteId)
      return NewcomerVillageBuildingSector027PlacementConfig
        .LargeHouseDepthSortFrontTolerancePixels;
    return MapWorldDepthSortConfig.BuildingFootLineTolerancePixels;
  }
}
