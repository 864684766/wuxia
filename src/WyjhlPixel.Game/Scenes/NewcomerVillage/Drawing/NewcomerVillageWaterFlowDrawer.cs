using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 在世界原点绘制流水动画（主体 Alpha 叠化 + 高亮加法层）。
/// </summary>
public static class NewcomerVillageWaterFlowDrawer
{
  /// <summary>绘制主体波纹/岸边泡沫（Alpha 混合）。</summary>
  public static void Draw(
    SpriteBatch spriteBatch,
    NewcomerVillageWaterFlowTextures textures,
    int frameIndex)
  {
    var frames = textures.Frames;
    if (frames.Length == 0)
      return;
    int i = frameIndex % frames.Length;
    if (frames[i] is not null)
      spriteBatch.Draw(frames[i], Vector2.Zero, Color.White);
  }

  /// <summary>绘制流纹与反光高亮（调用方须已 Begin Additive）。</summary>
  public static void DrawHighlight(
    SpriteBatch spriteBatch,
    NewcomerVillageWaterFlowTextures textures,
    int frameIndex)
  {
    var frames = textures.HighlightFrames;
    if (frames.Length == 0)
      return;
    int i = frameIndex % frames.Length;
    if (frames[i] is null)
      return;
    float s = NewcomerVillageWaterFlowConfig.HighlightDrawStrength;
    var tint = new Color((byte)(255 * s), (byte)(255 * s), (byte)(255 * s));
    spriteBatch.Draw(frames[i], Vector2.Zero, tint);
  }
}
