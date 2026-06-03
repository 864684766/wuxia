using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 对照模式底部模式指示条（色块表示 1/2/3 视图）。
/// </summary>
public static class CollisionMapAlignDebugModeBannerDrawer
{
  private const int BarHeight = 20;

  /// <summary>
  /// 绘制底部模式条与高亮当前视图。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <param name="viewMode">当前视图。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight,
    CollisionMapAlignDebugViewMode viewMode)
  {
    DrawBar(spriteBatch, pixel, viewportWidth, viewportHeight);
    DrawModeSwatches(spriteBatch, pixel, viewportHeight, viewMode);
  }

  private static void DrawBar(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight)
  {
    int y = viewportHeight - BarHeight;
    var bar = new Rectangle(0, y, viewportWidth, BarHeight);
    UiPrimitives.FillRect(spriteBatch, pixel, bar, new Color(0, 0, 0, 210));
  }

  private static void DrawModeSwatches(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportHeight,
    CollisionMapAlignDebugViewMode viewMode)
  {
    int y = viewportHeight - BarHeight + 6;
    DrawSwatch(spriteBatch, pixel, 8, y, viewMode == CollisionMapAlignDebugViewMode.Overlay, new Color(80, 255, 120));
    DrawSwatch(spriteBatch, pixel, 28, y, viewMode == CollisionMapAlignDebugViewMode.Overlay, new Color(255, 40, 160, 200));
    DrawSwatch(spriteBatch, pixel, 48, y, viewMode == CollisionMapAlignDebugViewMode.BaseOnly, new Color(80, 255, 120));
    DrawSwatch(spriteBatch, pixel, 68, y, viewMode == CollisionMapAlignDebugViewMode.CollisionOnly, Color.White);
  }

  private static void DrawSwatch(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int x,
    int y,
    bool active,
    Color color)
  {
    int size = active ? 10 : 8;
    var rect = new Rectangle(x, y, size, size);
    UiPrimitives.FillRect(spriteBatch, pixel, rect, color);
  }
}
