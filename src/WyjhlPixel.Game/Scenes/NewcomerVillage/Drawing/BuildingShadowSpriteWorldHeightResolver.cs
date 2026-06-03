using System;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 按建筑显示高度解析阴影世界高度。
/// </summary>
public static class BuildingShadowSpriteWorldHeightResolver
{
  /// <summary>
  /// 计算阴影向下延伸高度。
  /// </summary>
  /// <param name="spriteId">建筑精灵编号。</param>
  /// <returns>世界像素高。</returns>
  public static float Resolve(int spriteId)
  {
    float buildingH = BuildingWorldDisplayHeightCalculator.GetHeight(spriteId);
    float h = buildingH * NewcomerVillageBuildingShadowSpriteConfig.HeightRatioOfBuilding;
    float min = NewcomerVillageBuildingShadowSpriteConfig.MinShadowHeightWorld;
    float max = NewcomerVillageBuildingShadowSpriteConfig.MaxShadowHeightWorld;
    return Math.Clamp(h, min, max);
  }
}
