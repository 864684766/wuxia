using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 新手村流水动画帧纹理集（主体叠化 + 高亮加法层）。
/// </summary>
public sealed class NewcomerVillageWaterFlowTextures
{
  /// <summary>主体波纹/泡沫叠化帧。</summary>
  public Texture2D[] Frames { get; }

  /// <summary>高亮流纹/岸边反光帧（加法混合）。</summary>
  public Texture2D[] HighlightFrames { get; }

  /// <summary>创建流水纹理集。</summary>
  public NewcomerVillageWaterFlowTextures(
    Texture2D[] frames,
    Texture2D[] highlightFrames)
  {
    Frames = frames;
    HighlightFrames = highlightFrames;
  }
}
