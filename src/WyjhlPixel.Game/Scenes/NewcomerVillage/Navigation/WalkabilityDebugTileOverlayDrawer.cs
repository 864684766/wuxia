using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 用半透明色块绘制可走/不可走区域。
/// </summary>
public static class WalkabilityDebugTileOverlayDrawer
{
  /// <summary>
  /// 绘制格子色块 overlay。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 白贴图。</param>
  /// <param name="mask">阻挡掩码。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    MapAnalyzedBlockedMask mask,
    Vector2 cameraPosition,
    float zoom)
  {
    var range = FindVisibleRange(mask, cameraPosition, zoom);
    DrawTiles(spriteBatch, pixel, mask, range);
  }

  private static WalkabilityDebugVisibleTileRange FindVisibleRange(
    MapAnalyzedBlockedMask mask,
    Vector2 cameraPosition,
    float zoom)
  {
    return WalkabilityDebugVisibleTileRangeFinder.Find(
      mask.Columns,
      mask.Rows,
      mask.TileSize,
      cameraPosition,
      zoom,
      NewcomerVillageCameraZoomConfig.ViewportWidth,
      NewcomerVillageCameraZoomConfig.ViewportHeight);
  }

  private static void DrawTiles(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    MapAnalyzedBlockedMask mask,
    WalkabilityDebugVisibleTileRange range)
  {
    for (int ty = range.StartRow; ty < range.EndRow; ty++)
    {
      for (int tx = range.StartColumn; tx < range.EndColumn; tx++)
        DrawOneTile(spriteBatch, pixel, mask, tx, ty);
    }
  }

  private static void DrawOneTile(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    MapAnalyzedBlockedMask mask,
    int tileX,
    int tileY)
  {
    bool blocked = mask.IsBlocked(tileX, tileY);
    var color = blocked
      ? NewcomerVillageWalkabilityDebugConfig.BlockedTileTint
      : NewcomerVillageWalkabilityDebugConfig.WalkableTileTint;
    var rect = WalkabilityDebugWorldTileRectBuilder.Build(
      tileX, tileY, mask.TileSize);
    spriteBatch.Draw(pixel, rect, color);
  }
}
