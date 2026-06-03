using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫呼吸：固定世界底边中心，绘制方式与主角一致。
/// </summary>
internal static class NewcomerVillageFarmerBreathFixedPositionDrawer
{
  /// <summary>
  /// 绘制指定帧。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="frameIndex">帧索引。</param>
  /// <param name="worldBottomCenter">固定世界底边中心。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  internal static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    int frameIndex,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth)
  {
    NewcomerVillageFarmerBreathPlayerStyleDrawer.Draw(
      spriteBatch, texture, frameIndex, worldBottomCenter,
      cameraZoom, layerDepth, Color.White);
  }
}
