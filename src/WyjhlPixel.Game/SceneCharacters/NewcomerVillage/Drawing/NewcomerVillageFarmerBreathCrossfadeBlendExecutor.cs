using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫呼吸叠化绘制（备选模式）。
/// </summary>
internal static class NewcomerVillageFarmerBreathCrossfadeBlendExecutor
{
  /// <summary>
  /// 按叠化采样绘制。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="blend">叠化采样。</param>
  /// <param name="worldFeet">脚底。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  internal static void Execute(
    SpriteBatch spriteBatch,
    Texture2D texture,
    SceneCharacterBreathAdjacentFrameBlendSample blend,
    Vector2 worldFeet,
    float cameraZoom,
    float layerDepth)
  {
    if (blend.FromFrameIndex == blend.ToFrameIndex)
    {
      DrawFrame(spriteBatch, texture, blend.FromFrameIndex, worldFeet, cameraZoom, layerDepth, 255);
      return;
    }
    byte a0 = ToAlpha(1f - blend.BlendT);
    byte a1 = ToAlpha(blend.BlendT);
    DrawFrame(spriteBatch, texture, blend.FromFrameIndex, worldFeet, cameraZoom, layerDepth, a0);
    DrawFrame(spriteBatch, texture, blend.ToFrameIndex, worldFeet, cameraZoom, layerDepth, a1);
  }

  private static void DrawFrame(
    SpriteBatch spriteBatch,
    Texture2D texture,
    int frameIndex,
    Vector2 worldFeet,
    float cameraZoom,
    float layerDepth,
    byte alpha)
  {
    NewcomerVillageFarmerBreathCrossfadeFrameDrawer.Draw(
      spriteBatch, texture, frameIndex, worldFeet, cameraZoom, layerDepth, alpha);
  }

  private static byte ToAlpha(float value)
  {
    int v = (int)(value * 255f);
    if (v < 0)
      return 0;
    if (v > 255)
      return 255;
    return (byte)v;
  }
}
