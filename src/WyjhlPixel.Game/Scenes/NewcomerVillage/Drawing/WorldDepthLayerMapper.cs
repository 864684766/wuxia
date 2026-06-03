namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 将世界 Y 坐标映射为 SpriteBatch 层深度（0–1）。
/// </summary>
public static class WorldDepthLayerMapper
{
  /// <summary>深度下限。</summary>
  public const float MinDepth = 0.05f;

  /// <summary>深度上限。</summary>
  public const float MaxDepth = 0.95f;

  /// <summary>
  /// 由世界 Y 与地图高度计算层深度。
  /// </summary>
  /// <param name="worldY">世界 Y。</param>
  /// <param name="mapHeight">地图高度。</param>
  /// <returns>0–1 层深度。</returns>
  public static float FromWorldY(float worldY, int mapHeight)
  {
    if (mapHeight <= 0)
      return MinDepth;
    float t = worldY / mapHeight;
    t = System.Math.Clamp(t, 0f, 1f);
    return MinDepth + t * (MaxDepth - MinDepth);
  }
}
