using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 绘制钓翁 S124（甩竿循环动画）。
/// </summary>
public static class NewcomerVillageFishermanS124Drawer
{
  /// <summary>绘制钓翁。</summary>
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
      NewcomerVillageFishermanS124CastAnimationConfig.Spec,
      worldBottomCenter,
      cameraZoom,
      layerDepth,
      (batch, frame, alpha, feet, zoom, depth) =>
        NewcomerVillageFishermanS124CastCrossfadeFrameDrawer.Draw(
          batch, texture, frame, feet, zoom, depth, alpha));
  }
}
