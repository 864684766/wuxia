using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 绘制农妇（通用 NPC 待机动画）。
/// </summary>
public static class NewcomerVillageWomanFarmerDrawer
{
  /// <summary>
  /// 绘制农妇。
  /// </summary>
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
      NewcomerVillageWomanFarmerBreathAnimationConfig.Spec,
      worldBottomCenter,
      cameraZoom,
      layerDepth,
      (batch, frame, alpha, feet, zoom, depth) =>
        NewcomerVillageWomanFarmerBreathCrossfadeFrameDrawer.Draw(
          batch, texture, frame, feet, zoom, depth, alpha));
  }
}
