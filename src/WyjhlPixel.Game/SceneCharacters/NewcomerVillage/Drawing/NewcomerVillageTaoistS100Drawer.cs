using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 绘制道士 S100（摸胡子循环动画）。
/// </summary>
public static class NewcomerVillageTaoistS100Drawer
{
  /// <summary>绘制道士。</summary>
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
      NewcomerVillageTaoistS100BeardStrokeAnimationConfig.Spec,
      worldBottomCenter,
      cameraZoom,
      layerDepth,
      (batch, frame, alpha, feet, zoom, depth) =>
        NewcomerVillageTaoistS100BeardStrokeCrossfadeFrameDrawer.Draw(
          batch, texture, frame, feet, zoom, depth, alpha));
  }
}
