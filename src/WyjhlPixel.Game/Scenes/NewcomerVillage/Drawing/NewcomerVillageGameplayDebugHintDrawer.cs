using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 正常游戏时右下角按键提示（M/F3 对照、N 叠图、B 灰格）。
/// </summary>
public static class NewcomerVillageGameplayDebugHintDrawer
{
  private const int BarWidth = 200;
  private const int BarHeight = 14;

  /// <summary>
  /// 绘制提示条。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <param name="showCollisionPngOverlay">是否已开启 N 叠图。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight,
    bool showCollisionPngOverlay)
  {
    DrawBackground(spriteBatch, pixel, viewportWidth, viewportHeight);
    DrawKeySwatches(spriteBatch, pixel, viewportWidth, viewportHeight, showCollisionPngOverlay);
  }

  private static void DrawBackground(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight)
  {
    int x = viewportWidth - BarWidth - 8;
    int y = viewportHeight - BarHeight - 8;
    var bar = new Rectangle(x, y, BarWidth, BarHeight);
    UiPrimitives.FillRect(spriteBatch, pixel, bar, new Color(0, 0, 0, 160));
  }

  private static void DrawKeySwatches(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight,
    bool showCollisionPngOverlay)
  {
    int x = viewportWidth - BarWidth;
    int y = viewportHeight - BarHeight - 2;
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(x + 4, y, 6, 6), new Color(255, 60, 180));
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(x + 14, y, 6, 6), new Color(80, 255, 120));
    Color nColor = showCollisionPngOverlay ? new Color(255, 40, 160) : new Color(120, 120, 140);
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(x + 24, y, 6, 6), nColor);
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(x + 34, y, 6, 6), new Color(170, 170, 185));
  }
}
