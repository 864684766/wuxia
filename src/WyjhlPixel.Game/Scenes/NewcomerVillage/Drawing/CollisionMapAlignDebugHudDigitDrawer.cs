using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 在对照 HUD 上绘制底图/碰撞图尺寸与偏移（像素数字）。
/// </summary>
public static class CollisionMapAlignDebugHudDigitDrawer
{
  private const int Scale = 2;
  private const int SizeDigits = 4;

  /// <summary>
  /// 绘制尺寸与偏移数字。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="baseWidth">底图宽。</param>
  /// <param name="collisionWidth">碰撞图宽。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int baseWidth,
    int collisionWidth)
  {
    DrawSizeLine(spriteBatch, pixel, 136, 32, baseWidth, new Color(80, 255, 120));
    DrawSizeLine(spriteBatch, pixel, 136, 44, collisionWidth, new Color(255, 80, 180));
    DrawOffset(spriteBatch, pixel);
  }

  private static void DrawOffset(SpriteBatch spriteBatch, Texture2D pixel)
  {
    DrawSizeLine(
      spriteBatch, pixel, 240, 32,
      MapCollisionAlignConfig.WorldOffsetX, new Color(255, 220, 80));
    DrawSizeLine(
      spriteBatch, pixel, 240, 44,
      MapCollisionAlignConfig.WorldOffsetY, new Color(255, 220, 80));
  }

  private static void DrawSizeLine(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int x,
    int y,
    int value,
    Color color)
  {
    PixelDigitDrawer.DrawNumber(
      spriteBatch, pixel, x, y, value, SizeDigits, color, Scale);
  }
}
