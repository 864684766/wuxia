using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫呼吸：共用裁剪框 + 脚底锚点绘制。
/// </summary>
public static class NewcomerVillageFarmerFootPinnedBreathDrawer
{
  /// <summary>
  /// 绘制当前帧。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="frameIndex">帧索引。</param>
  /// <param name="worldFeet">世界脚底。</param>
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
    NewcomerVillageFarmerBreathHoldFrameDrawer.Draw(
      spriteBatch, texture, frameIndex, worldFeet, cameraZoom, layerDepth);
  }
}
