using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 场景内行走区域调试 overlay 绘制封装。
/// </summary>
public sealed class NewcomerVillageWalkabilityOverlay
{
  private readonly MapAnalyzedBlockedMask _mask;
  private readonly MapAnalyzedDebugTerrainGrid _terrain;
  private readonly WalkabilityBoundarySegment[] _segments;

  /// <summary>
  /// 创建 overlay。
  /// </summary>
  /// <param name="analysis">行走分析结果。</param>
  /// <param name="segments">边界线段（线段模式使用）。</param>
  public NewcomerVillageWalkabilityOverlay(
    MapAnalyzedWalkabilityAnalysisResult analysis,
    WalkabilityBoundarySegment[] segments)
  {
    _mask = analysis.Mask;
    _terrain = analysis.Terrain;
    _segments = segments;
  }

  /// <summary>
  /// 绘制调试 overlay。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  public void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    Vector2 cameraPosition,
    float zoom)
  {
    var mode = NewcomerVillageWalkabilityDebugConfig.DisplayMode;
    if (mode == WalkabilityDebugDisplayMode.TerrainTint)
    {
      DrawTerrainTint(spriteBatch, pixel, cameraPosition, zoom);
      return;
    }
    if (mode == WalkabilityDebugDisplayMode.TileTint)
    {
      DrawTileTint(spriteBatch, pixel, cameraPosition, zoom);
      return;
    }
    DrawBoundaryLines(spriteBatch, pixel);
  }

  private void DrawTerrainTint(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    Vector2 cameraPosition,
    float zoom)
  {
    WalkabilityDebugTerrainOverlayDrawer.Draw(
      spriteBatch, pixel, _terrain, cameraPosition, zoom);
  }

  private void DrawTileTint(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    Vector2 cameraPosition,
    float zoom)
  {
    WalkabilityDebugTileOverlayDrawer.Draw(
      spriteBatch, pixel, _mask, cameraPosition, zoom);
  }

  private void DrawBoundaryLines(SpriteBatch spriteBatch, Texture2D pixel)
  {
    WalkabilityDebugOverlayDrawer.Draw(spriteBatch, pixel, _segments);
  }
}
