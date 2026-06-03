using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.UI;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 绘制行走调试图例（UI 层）。
/// </summary>
public static class WalkabilityDebugLegendDrawer
{
  /// <summary>
  /// 绘制图例色块与按键提示。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="viewportWidth">视口宽。</param>
  public static void Draw(SpriteBatch spriteBatch, Texture2D pixel, int viewportWidth)
  {
    DrawLegendByMode(spriteBatch, pixel);
    DrawHintBackground(spriteBatch, pixel, viewportWidth);
    DrawKeyHints(spriteBatch, pixel);
  }

  private static void DrawLegendByMode(SpriteBatch spriteBatch, Texture2D pixel)
  {
    var mode = NewcomerVillageWalkabilityDebugConfig.DisplayMode;
    if (mode == WalkabilityDebugDisplayMode.TerrainTint)
      DrawTerrainLegend(spriteBatch, pixel);
    else if (mode == WalkabilityDebugDisplayMode.TileTint)
      DrawTileLegend(spriteBatch, pixel);
    else
      DrawLineLegend(spriteBatch, pixel);
  }

  private static void DrawTerrainLegend(SpriteBatch spriteBatch, Texture2D pixel)
  {
    DrawSwatch(spriteBatch, pixel, 8, 28, NewcomerVillageWalkabilityDebugConfig.TerrainBlockedTint);
    DrawSwatch(spriteBatch, pixel, 44, 28, NewcomerVillageWalkabilityDebugConfig.BuildingTerrainTint);
  }

  private static void DrawTileLegend(SpriteBatch spriteBatch, Texture2D pixel)
  {
    DrawSwatch(spriteBatch, pixel, 8, 30, NewcomerVillageWalkabilityDebugConfig.BlockedTileTint);
    DrawSwatch(spriteBatch, pixel, 44, 30, NewcomerVillageWalkabilityDebugConfig.WalkableTileTint);
  }

  private static void DrawLineLegend(SpriteBatch spriteBatch, Texture2D pixel)
  {
    DrawSwatch(spriteBatch, pixel, 8, 30, NewcomerVillageWalkabilityDebugConfig.BlockedBorderColor);
    DrawSwatch(spriteBatch, pixel, 44, 30, NewcomerVillageWalkabilityDebugConfig.WalkableBorderColor);
  }

  private static void DrawHintBackground(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth)
  {
    int width = IsTerrainMode() ? 80 : 88;
    UiPrimitives.FillRect(
      spriteBatch,
      pixel,
      new Rectangle(viewportWidth - width - 8, 24, width, 24),
      new Color(0, 0, 0, 160));
  }

  private static void DrawKeyHints(SpriteBatch spriteBatch, Texture2D pixel)
  {
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(8, 112, 72, 8), new Color(255, 220, 80, 200));
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(84, 112, 72, 8), new Color(120, 200, 255, 200));
  }

  private static bool IsTerrainMode()
  {
    return NewcomerVillageWalkabilityDebugConfig.DisplayMode
      == WalkabilityDebugDisplayMode.TerrainTint;
  }

  private static void DrawSwatch(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int x,
    int y,
    Color color)
  {
    UiPrimitives.FillRect(spriteBatch, pixel, new Rectangle(x, y, 24, 8), color);
  }
}
