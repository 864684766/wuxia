namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农妇精灵表（210×140 PNG，三帧横排，1:1 原图绘制）。
/// </summary>
public static class NewcomerVillageWomanFarmerSpriteConfig
{
  /// <summary>呼吸帧数量。</summary>
  public const int BreathFrameCount = 3;

  /// <summary>各帧躯体高度（实测，不含阴影）。</summary>
  public static readonly int[] BodyHeightPixels = { 46, 48, 46 };

  /// <summary>各帧脚底锚点（纹理绝对坐标）。</summary>
  public static readonly SceneCharacterSpriteFramePivotEntry[] FootPivots =
  {
    new(61, 94),
    new(103, 94),
    new(146, 94),
  };

  /// <summary>
  /// 取帧脚底锚点。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>锚点。</returns>
  public static SceneCharacterSpriteFramePivotEntry GetFootPivot(int frameIndex)
  {
    return FootPivots[ClampFrameIndex(frameIndex)];
  }

  /// <summary>
  /// 取帧躯体高度（像素）。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>高度。</returns>
  public static int GetBodyHeightPixels(int frameIndex)
  {
    return BodyHeightPixels[ClampFrameIndex(frameIndex)];
  }

  private static int ClampFrameIndex(int frameIndex)
  {
    if (frameIndex < 0)
      return 0;
    if (frameIndex >= BreathFrameCount)
      return BreathFrameCount - 1;
    return frameIndex;
  }
}
