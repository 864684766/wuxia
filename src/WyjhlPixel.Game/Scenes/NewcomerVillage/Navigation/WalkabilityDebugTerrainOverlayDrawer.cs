using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 按地形类别绘制半透明色块（灰=底图阻挡、棕=建筑）。
/// </summary>
public static class WalkabilityDebugTerrainOverlayDrawer
{
  /// <summary>
  /// 绘制地形分色 overlay。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 白贴图。</param>
  /// <param name="terrain">地形网格。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    MapAnalyzedDebugTerrainGrid terrain,
    Vector2 cameraPosition,
    float zoom)
  {
    var range = FindVisibleRange(terrain, cameraPosition, zoom);
    DrawRange(spriteBatch, pixel, terrain, range);
  }

  private static WalkabilityDebugVisibleTileRange FindVisibleRange(
    MapAnalyzedDebugTerrainGrid terrain,
    Vector2 cameraPosition,
    float zoom)
  {
    return WalkabilityDebugVisibleTileRangeFinder.Find(
      terrain.Columns,
      terrain.Rows,
      terrain.TileSize,
      cameraPosition,
      zoom,
      NewcomerVillageCameraZoomConfig.ViewportWidth,
      NewcomerVillageCameraZoomConfig.ViewportHeight);
  }

  private static void DrawRange(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    MapAnalyzedDebugTerrainGrid terrain,
    WalkabilityDebugVisibleTileRange range)
  {
    for (int ty = range.StartRow; ty < range.EndRow; ty++)
    {
      for (int tx = range.StartColumn; tx < range.EndColumn; tx++)
        DrawOneTile(spriteBatch, pixel, terrain, tx, ty);
    }
  }

  private static void DrawOneTile(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    MapAnalyzedDebugTerrainGrid terrain,
    int tileX,
    int tileY)
  {
    var kind = terrain.GetKind(tileX, tileY);
    var color = WalkabilityDebugTerrainColorMapper.Resolve(kind);
    if (color.A == 0)
      return;
    var rect = WalkabilityDebugWorldTileRectBuilder.Build(
      tileX, tileY, terrain.TileSize);
    spriteBatch.Draw(pixel, rect, color);
  }
}
