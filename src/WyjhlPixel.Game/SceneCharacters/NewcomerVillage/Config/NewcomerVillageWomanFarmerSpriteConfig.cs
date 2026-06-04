using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农妇精灵表（1248×832，三帧横向分布，抠图后实测）。
/// </summary>
public static class NewcomerVillageWomanFarmerSpriteConfig
{
  /// <summary>呼吸帧数量。</summary>
  public const int BreathFrameCount = 3;

  /// <summary>各帧不透明躯体高度。</summary>
  public static readonly int[] BodyHeightPixels = { 266, 279, 264 };

  /// <summary>各帧脚底锚点（纹理绝对坐标）。</summary>
  public static readonly SceneCharacterSpriteFramePivotEntry[] FootPivots =
  {
    new(368, 559),
    new(616, 559),
    new(868, 559),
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
