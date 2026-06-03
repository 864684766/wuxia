using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 在世界坐标系中绘制精灵（需 SpriteBatch 已设置相机变换矩阵）。
/// </summary>
public static class SpriteDrawHelper
{
  /// <summary>
  /// 按世界底边中心绘制精灵。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <param name="worldScale">精灵世界缩放。</param>
  /// <param name="layerDepth">深度。</param>
  public static void DrawBottomCenter(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    Vector2 worldBottomCenter,
    float worldScale,
    float layerDepth)
  {
    DrawBottomCenter(
      spriteBatch, texture, sourceRect, worldBottomCenter,
      worldScale, layerDepth, SpriteEffects.None);
  }

  /// <summary>
  /// 按世界底边中心绘制（着色 + 非均匀缩放）。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <param name="worldScale">世界缩放 (X,Y)。</param>
  /// <param name="color">乘色。</param>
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
    SpriteDrawHelperColorScaleDraw.DrawBottomCenter(
      spriteBatch, texture, sourceRect, worldBottomCenter,
      worldScale, color, layerDepth);
  }

  /// <summary>
  /// 按世界底边中心绘制精灵（可翻转）。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <param name="worldScale">精灵世界缩放。</param>
  /// <param name="layerDepth">深度。</param>
  /// <param name="effects">翻转。</param>
  public static void DrawBottomCenter(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    Vector2 worldBottomCenter,
    float worldScale,
    float layerDepth,
    SpriteEffects effects)
  {
    var origin = new Vector2(sourceRect.Width * 0.5f, sourceRect.Height);
    spriteBatch.Draw(
      texture,
      worldBottomCenter,
      sourceRect,
      Color.White,
      0f,
      origin,
      worldScale,
      effects,
      layerDepth);
  }
}
