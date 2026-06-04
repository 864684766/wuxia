using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农妇叠化帧绘制入口。
/// </summary>
internal static class NewcomerVillageWomanFarmerBreathCrossfadeFrameDrawer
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
    NewcomerVillageWomanFarmerBreathPlayerStyleDrawer.Draw(
      spriteBatch, texture, frameIndex, worldBottomCenter,
      cameraZoom, layerDepth, color);
  }
}
