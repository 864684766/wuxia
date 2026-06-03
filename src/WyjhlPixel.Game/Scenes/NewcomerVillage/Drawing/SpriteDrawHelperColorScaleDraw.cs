using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 带颜色与非均匀缩放的底边中心精灵绘制。
/// </summary>
public static class SpriteDrawHelperColorScaleDraw
{
  /// <summary>
  /// 按世界底边中心绘制（可着色、非均匀缩放）。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <param name="worldScale">世界缩放。</param>
  /// <param name="color">乘色（含 Alpha）。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void DrawBottomCenter(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    Vector2 worldBottomCenter,
    Vector2 worldScale,
    Color color,
    float layerDepth)
  {
    var origin = new Vector2(sourceRect.Width * 0.5f, sourceRect.Height);
    spriteBatch.Draw(
      texture,
      worldBottomCenter,
      sourceRect,
      color,
      0f,
      origin,
      worldScale,
      SpriteEffects.None,
      layerDepth);
  }
}
