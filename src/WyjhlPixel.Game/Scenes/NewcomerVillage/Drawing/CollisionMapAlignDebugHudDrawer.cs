using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 碰撞对照模式 UI 提示（尺寸、偏移、按键）。
/// </summary>
public static class CollisionMapAlignDebugHudDrawer
{
  /// <summary>
  /// 绘制对照模式说明条。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="baseWidth">底图宽。</param>
  /// <param name="baseHeight">底图高。</param>
  /// <param name="collisionWidth">碰撞图宽。</param>
  /// <param name="collisionHeight">碰撞图高。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int baseWidth,
    int baseHeight,
    int collisionWidth,
    int collisionHeight)
  {
    DrawBackground(spriteBatch, pixel, viewportWidth);
    DrawSizeMarkers(spriteBatch, pixel, baseWidth, baseHeight, collisionWidth, collisionHeight);
    CollisionMapAlignDebugHudDigitDrawer.Draw(
      spriteBatch, pixel, baseWidth, collisionWidth);
    CollisionMapAlignDebugHudMaskOffsetDigitDrawer.Draw(spriteBatch, pixel);
  }

  private static void DrawBackground(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth)
  {
    var bar = new Rectangle(0, 24, viewportWidth, 48);
    UiPrimitives.FillRect(spriteBatch, pixel, bar, new Color(0, 0, 0, 200));
  }

  private static void DrawSizeMarkers(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int baseWidth,
    int baseHeight,
    int collisionWidth,
    int collisionHeight)
  {
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(8, 32, 120, 6), new Color(80, 255, 120));
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(8, 44, 120, 6), new Color(255, 80, 180));
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(140, 32, 80, 6), new Color(255, 220, 80));
    DrawMismatchHint(spriteBatch, pixel, baseWidth, baseHeight, collisionWidth, collisionHeight);
  }

  private static void DrawMismatchHint(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int baseWidth,
    int baseHeight,
    int collisionWidth,
    int collisionHeight)
  {
    if (baseWidth == collisionWidth && baseHeight == collisionHeight)
      return;
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(240, 32, 160, 18), new Color(255, 70, 90, 220));
  }
}
