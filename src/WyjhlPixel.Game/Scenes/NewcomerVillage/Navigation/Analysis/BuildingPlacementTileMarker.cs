using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 将单个建筑不透明像素标记到阻挡网格。
/// </summary>
public static class BuildingPlacementTileMarker
{
  /// <summary>
  /// 标记单个建筑占用的格子。
  /// </summary>
  /// <param name="mask">阻挡掩码。</param>
  /// <param name="pixels">建筑纹理像素。</param>
  /// <param name="textureWidth">纹理宽度。</param>
  /// <param name="placement">摆放条目。</param>
  /// <param name="tileSize">格子边长。</param>
  public static void Mark(
    bool[,] mask,
    Color[] pixels,
    int textureWidth,
    BuildingPlacementEntry placement,
    int tileSize)
  {
    var source = NewcomerVillageBuildingSpriteConfig.GetSourceRect(placement.SpriteId);
    int step = MapBuildingCollisionConfig.SampleStep;
    float scale = BuildingWorldPixelMapper.BuildingWorldScale;
    for (int ly = 0; ly < source.Height; ly += step)
    {
      for (int lx = 0; lx < source.Width; lx += step)
      {
        TryMarkPixel(mask, pixels, textureWidth, placement, source, tileSize, lx, ly, scale);
      }
    }
  }

  private static void TryMarkPixel(
    bool[,] mask,
    Color[] pixels,
    int textureWidth,
    BuildingPlacementEntry placement,
    Rectangle source,
    int tileSize,
    int localX,
    int localY,
    float scale)
  {
    int px = source.X + localX;
    int py = source.Y + localY;
    var color = pixels[py * textureWidth + px];
    if (!BuildingSpriteOpaqueChecker.IsOpaque(color))
      return;
    var world = BuildingWorldPixelMapper.ToWorld(
      localX, localY, source, placement.WorldPosition, scale);
    MarkWorldPoint(mask, world, tileSize);
  }

  private static void MarkWorldPoint(bool[,] mask, Vector2 world, int tileSize)
  {
    int tx = (int)(world.X / tileSize);
    int ty = (int)(world.Y / tileSize);
    if (tx < 0 || ty < 0 || tx >= mask.GetLength(1) || ty >= mask.GetLength(0))
      return;
    mask[ty, tx] = true;
  }
}
