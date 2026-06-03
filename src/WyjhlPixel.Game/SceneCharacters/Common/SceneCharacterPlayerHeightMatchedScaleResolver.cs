namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 按目标世界高度计算精灵缩放，使 NPC 与主角同高。
/// </summary>
public static class SceneCharacterPlayerHeightMatchedScaleResolver
{
  /// <summary>
  /// 计算统一世界缩放系数。
  /// </summary>
  /// <param name="sourcePixelHeight">源矩形高度（像素）。</param>
  /// <param name="targetWorldHeight">目标世界高度（像素）。</param>
  /// <returns>SpriteBatch.Draw 使用的 scale。</returns>
  public static float Resolve(float sourcePixelHeight, float targetWorldHeight)
  {
    if (sourcePixelHeight <= 0f)
      return 1f;
    return targetWorldHeight / sourcePixelHeight;
  }
}
