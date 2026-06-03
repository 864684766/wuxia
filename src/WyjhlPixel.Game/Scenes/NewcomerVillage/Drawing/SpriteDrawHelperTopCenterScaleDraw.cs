using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 顶边中心锚定绘制（阴影从建筑脚底向下延伸）。
/// </summary>
public static class SpriteDrawHelperTopCenterScaleDraw
{
  /// <summary>
  /// 在顶边中心世界坐标绘制。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="worldTopCenter">顶边中心。</param>
  /// <param name="worldScale">缩放。</param>
  /// <param name="color">乘色。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    Vector2 worldTopCenter,
    Vector2 worldScale,
    Color color,
    float layerDepth)
  {
    var origin = BuildingShadowSpriteTextureTopOriginProvider.Get(sourceRect.Width);
    spriteBatch.Draw(
      texture,
      worldTopCenter,
      sourceRect,
      color,
      0f,
      origin,
      worldScale,
      SpriteEffects.None,
      layerDepth);
  }
}
