using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 对照模式底部按键提示条。
/// </summary>
public static class CollisionMapAlignDebugHudHintDrawer
{
  private const int BarHeight = 16;
  private const int BarY = 0;

  /// <summary>
  /// 绘制顶部提示（绿=底图，粉=碰撞，M 退出）。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="viewportWidth">视口宽。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth)
  {
    DrawHintBar(spriteBatch, pixel, viewportWidth);
    DrawColorSwatches(spriteBatch, pixel);
  }

  private static void DrawHintBar(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth)
  {
    var bar = new Rectangle(0, BarY, viewportWidth, BarHeight);
    UiPrimitives.FillRect(spriteBatch, pixel, bar, new Color(0, 0, 0, 180));
  }

  private static void DrawColorSwatches(
    SpriteBatch spriteBatch,
    Texture2D pixel)
  {
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(8, 5, 8, 6), new Color(80, 255, 120));
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(20, 5, 8, 6), new Color(255, 80, 180, 180));
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(32, 5, 8, 6), Color.White);
  }
}
