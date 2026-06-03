using System;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 解析阴影精灵世界宽度。
/// </summary>
public static class BuildingShadowSpriteWorldWidthResolver
{
  /// <summary>
  /// 由精灵编号计算世界宽。
  /// </summary>
  /// <param name="spriteId">建筑精灵编号。</param>
  /// <returns>世界像素宽。</returns>
  public static float Resolve(int spriteId)
  {
    float half = BuildingWorldFootprintHalfWidthCalculator.GetHalfWidth(spriteId);
    float scale = NewcomerVillageBuildingShadowSpriteConfig.WidthScale;
    return Math.Max(8f, half * 2f * scale);
  }
}
