using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 绘制覆盖人物的前景遮挡层。
/// </summary>
public static class ForegroundOverlayDrawer
{
  /// <summary>
  /// 在世界原点绘制前景覆盖纹理。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="overlay">覆盖纹理。</param>
  public static void Draw(SpriteBatch spriteBatch, Texture2D overlay)
  {
    spriteBatch.Draw(overlay, Vector2.Zero, Color.White);
  }
}
