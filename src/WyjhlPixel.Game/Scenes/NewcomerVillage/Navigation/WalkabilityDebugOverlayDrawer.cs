using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 绘制行走区域调试边界线（BoundaryLines 模式：绿线贴可走侧，红线贴不可走侧）。
/// </summary>
public static class WalkabilityDebugOverlayDrawer
{
  /// <summary>
  /// 绘制全部边界线段。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 白贴图。</param>
  /// <param name="segments">边界线段。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    WalkabilityBoundarySegment[] segments)
  {
    int thickness = NewcomerVillageWalkabilityDebugConfig.DebugLineWidth;
    foreach (var seg in segments)
      DrawOne(spriteBatch, pixel, seg, thickness);
  }

  private static void DrawOne(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    WalkabilityBoundarySegment seg,
    int thickness)
  {
    var color = seg.IsWalkableSide
      ? NewcomerVillageWalkabilityDebugConfig.WalkableBorderColor
      : NewcomerVillageWalkabilityDebugConfig.BlockedBorderColor;
    var rect = WalkabilityDebugWorldLineRectBuilder.Build(
      seg.Start, seg.End, thickness);
    spriteBatch.Draw(pixel, rect, color);
  }
}
