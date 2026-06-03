using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 阴影贴图顶边中心原点（向下绘制）。
/// </summary>
public static class BuildingShadowSpriteTextureTopOriginProvider
{
  /// <summary>
  /// 获取顶边中心原点。
  /// </summary>
  /// <param name="sourceWidth">源矩形宽。</param>
  /// <returns>原点。</returns>
  public static Vector2 Get(int sourceWidth)
  {
    return new Vector2(sourceWidth * 0.5f, 0f);
  }
}
