using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 绘制农夫（像素清晰管线）。
/// </summary>
public static class NewcomerVillageFarmerDrawer
{
  /// <summary>
  /// 绘制农夫。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="elapsedSeconds">动画秒数。</param>
  /// <param name="worldBottomCenter">世界脚底。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    float elapsedSeconds,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth)
  {
    NewcomerVillageFarmerBreathSmoothCrossfadeDrawer.Draw(
      spriteBatch, texture, elapsedSeconds, worldBottomCenter, cameraZoom, layerDepth);
  }
}
