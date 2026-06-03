using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫绘制（裁剪源矩形 + 统一 scale + 脚底锚定，与主角同源缩放规则）。
/// </summary>
internal static class NewcomerVillageFarmerBreathPlayerStyleDrawer
{
  /// <summary>
  /// 绘制指定帧。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="frameIndex">帧索引。</param>
  /// <param name="worldBottomCenter">固定世界脚点。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  /// <param name="color">乘色。</param>
  internal static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    int frameIndex,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth,
    Color color)
  {
    var source = NewcomerVillageFarmerSpriteTrimFrameRects.Get(frameIndex);
    float scale = NewcomerVillageFarmerWorldScaleFromTrimProvider.Get(frameIndex);
    NewcomerVillageFarmerBreathFootPinnedDrawInvoker.Draw(
      spriteBatch, texture, frameIndex, source,
      worldBottomCenter, scale, cameraZoom, layerDepth, color);
  }
}
