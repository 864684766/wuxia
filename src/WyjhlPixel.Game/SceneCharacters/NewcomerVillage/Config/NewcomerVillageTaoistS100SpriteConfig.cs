namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 道士 S100 精灵表锚点（230×153 白底 PNG，四帧统一 25×46，脚底锁定）。
/// </summary>
public static class NewcomerVillageTaoistS100SpriteConfig
{
  /// <summary>摸胡子动画帧数。</summary>
  public const int BeardStrokeFrameCount = 4;

  /// <summary>各帧躯体高度（实测，含脚底阴影）。</summary>
  public static readonly int[] BodyHeightPixels = { 46, 45, 46, 46 };

  /// <summary>各帧脚底锚点（纹理绝对坐标）。</summary>
  public static readonly SceneCharacterSpriteFramePivotEntry[] FootPivots =
  {
    new(55, 98),
    new(95, 98),
    new(134, 98),
    new(175, 98),
  };

  /// <summary>取帧脚底锚点（纹理绝对坐标）。</summary>
  public static SceneCharacterSpriteFramePivotEntry GetFootPivot(int frameIndex)
  {
    return FootPivots[Clamp(frameIndex)];
  }

  /// <summary>取帧躯体高度（像素）。</summary>
  public static int GetBodyHeightPixels(int frameIndex)
  {
    return BodyHeightPixels[Clamp(frameIndex)];
  }

  private static int Clamp(int frameIndex)
  {
    if (frameIndex < 0)
      return 0;
    if (frameIndex >= BeardStrokeFrameCount)
      return BeardStrokeFrameCount - 1;
    return frameIndex;
  }
}
