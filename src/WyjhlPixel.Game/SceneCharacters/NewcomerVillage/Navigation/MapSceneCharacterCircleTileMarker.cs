using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Navigation;

/// <summary>
/// 在 8px 建筑格上标记场景人物圆形阻挡区。
/// </summary>
public static class MapSceneCharacterCircleTileMarker
{
  /// <summary>
  /// 标记圆形区域内的格子为阻挡。
  /// </summary>
  /// <param name="mask">8px 阻挡掩码。</param>
  /// <param name="worldFeet">世界脚底中心。</param>
  /// <param name="radius">世界半径。</param>
  /// <param name="tileSize">格边长（8）。</param>
  public static void Mark(
    bool[,] mask,
    Vector2 worldFeet,
    float radius,
    int tileSize)
  {
    int cols = mask.GetLength(1);
    int rows = mask.GetLength(0);
    MarkTilesInRadius(mask, worldFeet, radius, tileSize, cols, rows);
  }

  private static void MarkTilesInRadius(
    bool[,] mask,
    Vector2 worldFeet,
    float radius,
    int tileSize,
    int cols,
    int rows)
  {
    int minTx = TileX(worldFeet.X - radius, tileSize);
    int maxTx = TileX(worldFeet.X + radius, tileSize);
    int minTy = TileY(worldFeet.Y - radius, tileSize);
    int maxTy = TileY(worldFeet.Y + radius, tileSize);
    MarkRange(mask, minTx, maxTx, minTy, maxTy, worldFeet, radius, tileSize, cols, rows);
  }

  private static void MarkRange(
    bool[,] mask,
    int minTx,
    int maxTx,
    int minTy,
    int maxTy,
    Vector2 center,
    float radius,
    int tileSize,
    int cols,
    int rows)
  {
    for (int ty = minTy; ty <= maxTy; ty++)
    {
      for (int tx = minTx; tx <= maxTx; tx++)
        TryMarkCell(mask, tx, ty, center, radius, tileSize, cols, rows);
    }
  }

  private static void TryMarkCell(
    bool[,] mask,
    int tx,
    int ty,
    Vector2 center,
    float radius,
    int tileSize,
    int cols,
    int rows)
  {
    if (tx < 0 || ty < 0 || tx >= cols || ty >= rows)
      return;
    if (!IsTileInsideCircle(tx, ty, center, radius, tileSize))
      return;
    mask[ty, tx] = true;
  }

  private static bool IsTileInsideCircle(
    int tx,
    int ty,
    Vector2 center,
    float radius,
    int tileSize)
  {
    float cx = tx * tileSize + tileSize * 0.5f;
    float cy = ty * tileSize + tileSize * 0.5f;
    float dx = cx - center.X;
    float dy = cy - center.Y;
    return dx * dx + dy * dy <= radius * radius;
  }

  private static int TileX(float worldX, int tileSize)
  {
    return (int)(worldX / tileSize);
  }

  private static int TileY(float worldY, int tileSize)
  {
    return (int)(worldY / tileSize);
  }
}
