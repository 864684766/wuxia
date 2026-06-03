using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 将单个宝箱不透明像素标记到阻挡网格。
/// </summary>
public static class TreasureChestPlacementTileMarker
{
  /// <summary>
  /// 标记单个宝箱占用的格子。
  /// </summary>
  /// <param name="mask">阻挡掩码。</param>
  /// <param name="pixels">宝箱纹理像素。</param>
  /// <param name="textureWidth">纹理宽度。</param>
  /// <param name="chest">宝箱条目。</param>
  /// <param name="tileSize">格子边长。</param>
  public static void Mark(
    bool[,] mask,
    Color[] pixels,
    int textureWidth,
    TreasureChestEntry chest,
    int tileSize)
  {
    var source = TreasureChestFrameAtlas.GetFrame(chest.State);
    int step = MapBuildingCollisionConfig.SampleStep;
    float scale = TreasureChestCollisionScaleConfig.WorldScale;
    MarkOpaqueSamples(mask, pixels, textureWidth, chest, source, tileSize, step, scale);
  }

  private static void MarkOpaqueSamples(
    bool[,] mask,
    Color[] pixels,
    int textureWidth,
    TreasureChestEntry chest,
    Rectangle source,
    int tileSize,
    int step,
    float scale)
  {
    for (int ly = 0; ly < source.Height; ly += step)
    {
      for (int lx = 0; lx < source.Width; lx += step)
        TryMarkPixel(mask, pixels, textureWidth, chest, source, tileSize, lx, ly, scale);
    }
  }

  private static void TryMarkPixel(
    bool[,] mask,
    Color[] pixels,
    int textureWidth,
    TreasureChestEntry chest,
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
    var world = TreasureChestWorldPixelMapper.ToWorld(
      localX, localY, source, chest.WorldPosition, scale);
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
