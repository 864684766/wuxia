using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 计算建筑精灵在世界中的显示高度。
/// </summary>
public static class BuildingWorldDisplayHeightCalculator
{
  /// <summary>
  /// 获取世界显示高度（像素）。
  /// </summary>
  /// <param name="spriteId">精灵编号。</param>
  /// <returns>高度。</returns>
  public static float GetHeight(int spriteId)
  {
    var source = NewcomerVillageBuildingSpriteConfig.GetSourceRect(spriteId);
    return source.Height * NewcomerVillageBuildingScaleConfig.WorldScale;
  }
}
