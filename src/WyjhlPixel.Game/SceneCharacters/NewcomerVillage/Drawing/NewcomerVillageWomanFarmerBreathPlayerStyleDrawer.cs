using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农妇单帧绘制（裁剪 + 缩放 + 脚底锚定）。
/// </summary>
internal static class NewcomerVillageWomanFarmerBreathPlayerStyleDrawer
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
    var source = NewcomerVillageWomanFarmerSpriteTrimFrameRects.Get(frameIndex);
    float scale = NewcomerVillageWomanFarmerWorldScaleFromTrimProvider.Get(frameIndex);
    NewcomerVillageWomanFarmerBreathFootPinnedDrawInvoker.Draw(
      spriteBatch, texture, frameIndex, source,
      worldBottomCenter, scale, cameraZoom, layerDepth, color);
  }
}
