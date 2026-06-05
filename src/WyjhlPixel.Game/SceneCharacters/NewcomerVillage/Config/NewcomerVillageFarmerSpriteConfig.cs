namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫精灵表（230×153，三帧横排，脚底锚点实测）。
/// </summary>
public static class NewcomerVillageFarmerSpriteConfig
{
  /// <summary>呼吸帧数量。</summary>
  public const int BreathFrameCount = 3;

  /// <summary>各帧躯体高度（实测）。</summary>
  public static readonly int[] BodyHeightPixels = { 45, 45, 45 };

  /// <summary>各帧脚底锚点（纹理绝对坐标）。</summary>
  public static readonly SceneCharacterSpriteFramePivotEntry[] FootPivots =
  {
    new(68, 98),
    new(111, 97),
    new(159, 98),
  };

  /// <summary>取帧脚底锚点。</summary>
  public static SceneCharacterSpriteFramePivotEntry GetFootPivot(int frameIndex)
  {
    return FootPivots[ClampFrameIndex(frameIndex)];
  }

  /// <summary>取帧躯体高度（像素）。</summary>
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
