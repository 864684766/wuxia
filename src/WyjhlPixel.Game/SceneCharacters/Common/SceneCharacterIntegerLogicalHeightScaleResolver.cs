namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 按整逻辑像素高度计算精灵缩放，避免亚像素糊化。
/// </summary>
public static class SceneCharacterIntegerLogicalHeightScaleResolver
{
  /// <summary>
  /// 计算世界 scale（显示高度为整像素）。
  /// </summary>
  /// <param name="sourcePixelHeight">源矩形高度。</param>
  /// <param name="logicalDisplayHeightPixels">目标逻辑显示高度（整）。</param>
  /// <returns>世界缩放。</returns>
  public static float Resolve(int sourcePixelHeight, int logicalDisplayHeightPixels)
  {
    if (sourcePixelHeight <= 0)
      return 1f;
    int h = System.Math.Max(1, logicalDisplayHeightPixels);
    return h / (float)sourcePixelHeight;
  }
}
