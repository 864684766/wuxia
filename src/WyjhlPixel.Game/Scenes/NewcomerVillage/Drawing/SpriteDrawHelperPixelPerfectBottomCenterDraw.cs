using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Camera;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 底边中心绘制并吸附世界像素网格（相机 Zoom=1 时最清晰）。
/// </summary>
public static class SpriteDrawHelperPixelPerfectBottomCenterDraw
{
  /// <summary>
  /// 绘制精灵。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <param name="worldScale">世界缩放。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  /// <param name="effects">翻转。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    Vector2 worldBottomCenter,
    float worldScale,
    float cameraZoom,
    float layerDepth,
    SpriteEffects effects)
  {
    var feet = CameraPositionSnapper.Snap(worldBottomCenter, cameraZoom);
    SpriteDrawHelper.DrawBottomCenter(
      spriteBatch, texture, sourceRect, feet, worldScale, layerDepth, effects);
  }
}
