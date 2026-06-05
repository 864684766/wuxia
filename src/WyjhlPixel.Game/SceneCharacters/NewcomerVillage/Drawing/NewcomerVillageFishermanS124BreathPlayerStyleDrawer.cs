using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 钓翁单帧绘制（脚底锚定，动画时脚点世界坐标不变）。
/// </summary>
internal static class NewcomerVillageFishermanS124BreathPlayerStyleDrawer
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
    var source = NewcomerVillageFishermanS124SpriteTrimFrameRects.Get(frameIndex);
    float scale = NewcomerVillageFishermanS124WorldScaleFromTrimProvider.Get(frameIndex);
    NewcomerVillageFishermanS124FootPinnedDrawInvoker.Draw(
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
