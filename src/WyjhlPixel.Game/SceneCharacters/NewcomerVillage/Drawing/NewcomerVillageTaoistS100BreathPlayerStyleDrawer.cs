using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 道士 S100 单帧绘制（脚底锚定）。
/// </summary>
internal static class NewcomerVillageTaoistS100BreathPlayerStyleDrawer
{
  internal static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    int frameIndex,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth,
    Color color)
  {
    var source = NewcomerVillageTaoistS100SpriteTrimFrameRects.Get(frameIndex);
    float scale = NewcomerVillageTaoistS100WorldScaleFromTrimProvider.Get(frameIndex);
    NewcomerVillageTaoistS100FootPinnedDrawInvoker.Draw(
      spriteBatch,
      texture,
      frameIndex,
      source,
      worldBottomCenter,
      scale,
      cameraZoom,
      layerDepth,
      color);
  }
}
