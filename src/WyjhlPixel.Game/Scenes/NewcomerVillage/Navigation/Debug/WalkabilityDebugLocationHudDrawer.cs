using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Debug;

/// <summary>
/// 屏幕 HUD：显示主角区块/格子/世界坐标。
/// </summary>
public static class WalkabilityDebugLocationHudDrawer
{
  /// <summary>
  /// 绘制位置 HUD。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="playerWorld">主角世界坐标。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    Vector2 playerWorld)
  {
    DrawBackground(spriteBatch, pixel);
    DrawValues(spriteBatch, pixel, playerWorld);
  }

  private static void DrawBackground(SpriteBatch spriteBatch, Texture2D pixel)
  {
    var panel = new Rectangle(8, 52, 200, 56);
    UiPrimitives.FillRect(spriteBatch, pixel, panel, new Color(0, 0, 0, 180));
    UiPrimitives.StrokeRect(spriteBatch, pixel, panel, new Color(255, 220, 80, 200), 1);
  }

  private static void DrawValues(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    Vector2 playerWorld)
  {
    int scale = MapDebugGridConfig.HudLabelScale;
    var sector = MapDebugSectorIdCalculator.FromWorld(playerWorld);
    var tile = MapDebugTileCoordResolver.FromWorld(playerWorld);
    int y = 58;
    DrawLine(spriteBatch, pixel, 14, y, sector.SectorId, scale, new Color(255, 220, 80));
    y += 14;
    DrawLinePair(spriteBatch, pixel, 14, y, tile.X, tile.Y, scale, Color.White);
    y += 14;
    DrawLinePair(spriteBatch, pixel, 14, y, (int)playerWorld.X, (int)playerWorld.Y, scale, new Color(180, 220, 255));
  }

  private static void DrawLine(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int x,
    int y,
    int sectorId,
    int scale,
    Color color)
  {
    PixelDigitDrawer.DrawNumber(spriteBatch, pixel, x, y, sectorId, 3, color, scale);
  }

  private static void DrawLinePair(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int x,
    int y,
    int first,
    int second,
    int scale,
    Color color)
  {
    int cursor = PixelDigitDrawer.DrawNumber(spriteBatch, pixel, x, y, first, 3, color, scale);
    DrawGap(spriteBatch, pixel, cursor, y, scale, color);
    PixelDigitDrawer.DrawNumber(spriteBatch, pixel, cursor + scale * 2, y, second, 3, color, scale);
  }

  private static void DrawGap(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int x,
    int y,
    int scale,
    Color color)
  {
    spriteBatch.Draw(pixel, new Rectangle(x, y + scale * 2, scale, scale), color);
  }
}
