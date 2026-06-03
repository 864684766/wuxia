using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫呼吸单帧硬切绘制（固定世界位置 + 共用裁剪与 scale）。
/// </summary>
public static class NewcomerVillageFarmerBreathHoldFrameDrawer
{
  /// <summary>
  /// 绘制指定帧。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="frameIndex">帧索引。</param>
  /// <param name="worldFeet">世界底边中心（固定）。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    int frameIndex,
    Vector2 worldFeet,
    float cameraZoom,
    float layerDepth)
  {
    NewcomerVillageFarmerBreathFixedPositionDrawer.Draw(
      spriteBatch, texture, frameIndex, worldFeet, cameraZoom, layerDepth);
  }
}
