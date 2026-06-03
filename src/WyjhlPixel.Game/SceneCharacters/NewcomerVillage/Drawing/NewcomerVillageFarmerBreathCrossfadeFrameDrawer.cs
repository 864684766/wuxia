using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫叠化帧（与主角相同裁剪绘制管线）。
/// </summary>
internal static class NewcomerVillageFarmerBreathCrossfadeFrameDrawer
{
  /// <summary>
  /// 绘制一帧。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="frameIndex">帧索引。</param>
  /// <param name="worldBottomCenter">固定世界底边中心。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  /// <param name="alpha">Alpha。</param>
  internal static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    int frameIndex,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth,
    byte alpha)
  {
    var color = new Color((byte)255, (byte)255, (byte)255, alpha);
    NewcomerVillageFarmerBreathPlayerStyleDrawer.Draw(
      spriteBatch, texture, frameIndex, worldBottomCenter,
      cameraZoom, layerDepth, color);
  }
}
