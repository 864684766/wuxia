using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 在对照 HUD 上绘制物理垂直校准 <see cref="NewcomerVillagePlayerPhysicsConfig.CollisionMaskOffsetY"/>。
/// </summary>
public static class CollisionMapAlignDebugHudMaskOffsetDigitDrawer
{
  private const int Scale = 2;
  private const int OffsetDigits = 3;
  private const int DrawX = 240;
  private const int DrawY = 56;

  /// <summary>
  /// 绘制碰撞掩码 Y 校准（整数截断显示）。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  public static void Draw(SpriteBatch spriteBatch, Texture2D pixel)
  {
    int value = ReadMaskOffsetPixels();
    var color = new Color(120, 200, 255);
    PixelDigitDrawer.DrawNumber(
      spriteBatch, pixel, DrawX, DrawY, value, OffsetDigits, color, Scale);
  }

  private static int ReadMaskOffsetPixels()
  {
    return (int)NewcomerVillagePlayerPhysicsConfig.CollisionMaskOffsetY;
  }
}
