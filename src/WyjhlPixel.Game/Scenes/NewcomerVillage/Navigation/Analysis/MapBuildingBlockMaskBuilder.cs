using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Navigation;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 由 buildSprites 全部摆放建筑生成阻挡掩码。
/// </summary>
public static class MapBuildingBlockMaskBuilder
{
  /// <summary>
  /// 构建建筑阻挡掩码。
  /// </summary>
  /// <param name="grid">分析网格尺寸。</param>
  /// <param name="buildSprites">建筑精灵表（已抠底）。</param>
  /// <param name="chestTexture">宝箱纹理（已抠底）。</param>
  /// <returns>建筑阻挡掩码。</returns>
  public static bool[,] Build(
    MapWalkabilityGrid grid,
    Texture2D buildSprites,
    Texture2D chestTexture)
  {
    var mask = CreateEmptyMask(grid.Rows, grid.Columns);
    var pixels = ReadPixels(buildSprites);
    MarkAllPlacements(mask, pixels, buildSprites.Width, grid.TileSize);
    MapBuildingBlockMaskChestAppender.Append(mask, chestTexture, grid.TileSize);
    MapBuildingBlockMaskSceneCharacterAppender.Append(mask, grid.TileSize);
    return mask;
  }

  private static bool[,] CreateEmptyMask(int rows, int cols)
  {
    return new bool[rows, cols];
  }

  private static Color[] ReadPixels(Texture2D texture)
  {
    var pixels = new Color[texture.Width * texture.Height];
    texture.GetData(pixels);
    return pixels;
  }

  private static void MarkAllPlacements(
    bool[,] mask,
    Color[] pixels,
    int textureWidth,
    int tileSize)
  {
    foreach (var placement in NewcomerVillageBuildingPlacements.Preview)
    {
      BuildingPlacementTileMarker.Mark(
        mask, pixels, textureWidth, placement, tileSize);
    }
  }
}
