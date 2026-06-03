namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判断碰撞图采样坐标是否越界。
/// </summary>
public static class MapCollisionMaskOutOfBoundsChecker
{
  /// <summary>
  /// 是否超出碰撞图范围（越界视为阻挡）。
  /// </summary>
  /// <param name="px">碰撞图 X。</param>
  /// <param name="py">碰撞图 Y。</param>
  /// <param name="mapWidth">碰撞图宽。</param>
  /// <param name="mapHeight">碰撞图高。</param>
  /// <returns>是否越界。</returns>
  public static bool IsOutOfBounds(int px, int py, int mapWidth, int mapHeight)
  {
    return px < 0 || py < 0 || px >= mapWidth || py >= mapHeight;
  }
}
