using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 绘制可见区块边框与编号。
/// </summary>
public static class MapDebugSectorGridDrawer
{
  /// <summary>
  /// 绘制区块调试网格。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    Vector2 cameraPosition,
    float zoom)
  {
    var range = FindVisibleRange(cameraPosition, zoom);
    var border = BuildBorderColor();
    DrawSectors(spriteBatch, pixel, range, border);
  }

  private static MapDebugVisibleSectorRange FindVisibleRange(
    Vector2 cameraPosition,
    float zoom)
  {
    int vw = NewcomerVillageCameraZoomConfig.ViewportWidth;
    int vh = NewcomerVillageCameraZoomConfig.ViewportHeight;
    float halfW = vw * 0.5f / zoom;
    float halfH = vh * 0.5f / zoom;
    float minX = cameraPosition.X - halfW;
    float maxX = cameraPosition.X + halfW;
    float minY = cameraPosition.Y - halfH;
    float maxY = cameraPosition.Y + halfH;
    return MapDebugVisibleSectorRangeFinder.Find(minX, maxX, minY, maxY);
  }

  private static Color BuildBorderColor()
  {
    return new Color(
      MapDebugGridConfig.BorderColorR,
      MapDebugGridConfig.BorderColorG,
      MapDebugGridConfig.BorderColorB,
      MapDebugGridConfig.BorderColorA);
  }

  private static void DrawSectors(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    MapDebugVisibleSectorRange range,
    Color border)
  {
    for (int sy = range.MinSectorY; sy <= range.MaxSectorY; sy++)
    {
      for (int sx = range.MinSectorX; sx <= range.MaxSectorX; sx++)
        DrawOneSector(spriteBatch, pixel, sx, sy, border);
    }
  }

  private static void DrawOneSector(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int sectorX,
    int sectorY,
    Color border)
  {
    var worldRect = MapDebugSectorBoundsBuilder.BuildWorldRect(sectorX, sectorY);
    UiPrimitives.StrokeRect(spriteBatch, pixel, worldRect, border, 1);
    DrawSectorLabel(spriteBatch, pixel, sectorX, sectorY);
  }

  private static void DrawSectorLabel(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int sectorX,
    int sectorY)
  {
    int id = sectorY * MapDebugGridConfig.SectorCountX + sectorX + 1;
    var center = MapDebugSectorBoundsBuilder.BuildWorldCenter(sectorX, sectorY);
    int scale = MapDebugGridConfig.WorldLabelScale;
    int labelW = (PixelDigitDrawer.DigitWidth + 1) * 3 * scale - scale;
    int x = (int)center.X - labelW / 2;
    int y = (int)center.Y - (PixelDigitDrawer.DigitHeight * scale) / 2;
    var color = new Color(
      MapDebugGridConfig.LabelColorR,
      MapDebugGridConfig.LabelColorG,
      MapDebugGridConfig.LabelColorB,
      230);
    PixelDigitDrawer.DrawNumber(spriteBatch, pixel, x, y, id, 3, color, scale);
  }
}
