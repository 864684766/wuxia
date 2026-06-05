using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 阴影顶边锚在可见地基线上并向上重叠，与建筑底缘零间距贴合。
/// </summary>
public static class BuildingShadowSpriteTopAnchorResolver
{
  /// <summary>
  /// 解析阴影顶边中心世界坐标。
  /// </summary>
  /// <param name="footCenter">建筑脚底中心。</param>
  /// <param name="spriteId">精灵编号。</param>
  /// <returns>顶边中心。</returns>
  public static Vector2 Resolve(Vector2 footCenter, int spriteId)
  {
    float baseY = BuildingShadowVisualBottomWorldYResolver.Resolve(
      footCenter, spriteId);
    float ox = NewcomerVillageBuildingShadowSpriteConfig.TopAnchorOffsetWorldX;
    float oy = NewcomerVillageBuildingShadowSpriteConfig.TopAnchorOverlapWorldY;
    return new Vector2(footCenter.X + ox, baseY + oy);
  }
}
