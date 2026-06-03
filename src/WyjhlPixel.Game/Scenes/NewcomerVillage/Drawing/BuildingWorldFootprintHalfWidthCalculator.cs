using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 计算建筑精灵在世界中的水平占位半宽。
/// </summary>
public static class BuildingWorldFootprintHalfWidthCalculator
{
  /// <summary>
  /// 获取建筑底边中心对应的水平半宽。
  /// </summary>
  /// <param name="spriteId">精灵编号。</param>
  /// <returns>世界像素半宽。</returns>
  public static float GetHalfWidth(int spriteId)
  {
    var source = NewcomerVillageBuildingSpriteConfig.GetSourceRect(spriteId);
    return source.Width * NewcomerVillageBuildingScaleConfig.WorldScale * 0.5f;
  }
}
