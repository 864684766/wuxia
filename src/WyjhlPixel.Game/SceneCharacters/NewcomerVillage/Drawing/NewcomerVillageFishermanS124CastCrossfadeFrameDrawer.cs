using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 钓翁 S124 甩竿叠化帧入口。
/// </summary>
internal static class NewcomerVillageFishermanS124CastCrossfadeFrameDrawer
{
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
    NewcomerVillageFishermanS124BreathPlayerStyleDrawer.Draw(
      spriteBatch, texture, frameIndex, worldBottomCenter,
      cameraZoom, layerDepth, color);
  }
}
