using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 将建筑脚底换算为可见地基线世界 Y（跳过贴图底缘近白地皮）。
/// </summary>
public static class BuildingShadowVisualBottomWorldYResolver
{
  /// <summary>
  /// 解析可见底边 Y（世界坐标）。
  /// </summary>
  /// <param name="footCenter">摆放脚底中心。</param>
  /// <param name="spriteId">精灵编号。</param>
  /// <returns>可见地基线 Y。</returns>
  public static float Resolve(Vector2 footCenter, int spriteId)
  {
    var source = NewcomerVillageBuildingSpriteConfig.GetSourceRect(spriteId);
    int bottomRow = BuildingSpriteOpaqueBottomRowCache.GetBottomRow(spriteId);
    float belowFoot = (source.Height - 1 - bottomRow);
    float scale = NewcomerVillageBuildingScaleConfig.WorldScale;
    return footCenter.Y - belowFoot * scale;
  }
}
