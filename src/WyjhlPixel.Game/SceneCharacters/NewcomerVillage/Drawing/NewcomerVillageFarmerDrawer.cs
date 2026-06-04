using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 绘制农夫（通用 NPC 待机动画 + 本角色单帧裁剪）。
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
    SceneCharacterNpcAnimationDrawer.Draw(
      spriteBatch,
      elapsedSeconds,
      NewcomerVillageFarmerBreathAnimationConfig.Spec,
      worldBottomCenter,
      cameraZoom,
      layerDepth,
      (batch, frame, alpha, feet, zoom, depth) =>
        NewcomerVillageFarmerBreathCrossfadeFrameDrawer.Draw(
          batch, texture, frame, feet, zoom, depth, alpha));
  }
}
