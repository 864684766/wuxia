using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 全屏对照模式粉红边框（标识当前处于 PNG 叠图对照）。
/// </summary>
public static class CollisionMapAlignDebugFrameDrawer
{
  private const int BorderThickness = 4;
  private static readonly Color FrameColor = new(255, 60, 180, 255);

  /// <summary>
  /// 绘制视口四边边框。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight)
  {
    DrawTop(spriteBatch, pixel, viewportWidth);
    DrawBottom(spriteBatch, pixel, viewportWidth, viewportHeight);
    DrawSides(spriteBatch, pixel, viewportWidth, viewportHeight);
  }

  private static void DrawTop(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth)
  {
    var top = new Rectangle(0, 0, viewportWidth, BorderThickness);
    UiPrimitives.FillRect(spriteBatch, pixel, top, FrameColor);
  }

  private static void DrawBottom(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight)
  {
    int y = viewportHeight - BorderThickness;
    var bottom = new Rectangle(0, y, viewportWidth, BorderThickness);
    UiPrimitives.FillRect(spriteBatch, pixel, bottom, FrameColor);
  }

  private static void DrawSides(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight)
  {
    int innerH = viewportHeight - BorderThickness * 2;
    var left = new Rectangle(0, BorderThickness, BorderThickness, innerH);
    var right = new Rectangle(viewportWidth - BorderThickness, BorderThickness, BorderThickness, innerH);
    UiPrimitives.FillRect(spriteBatch, pixel, left, FrameColor);
    UiPrimitives.FillRect(spriteBatch, pixel, right, FrameColor);
  }
}
