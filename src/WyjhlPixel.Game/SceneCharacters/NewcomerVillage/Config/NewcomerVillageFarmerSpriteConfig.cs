using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫精灵表（1536×1024，三等分 512×1024，按不透明躯体测算）。
/// </summary>
public static class NewcomerVillageFarmerSpriteConfig
{
  /// <summary>呼吸帧数量。</summary>
  public const int BreathFrameCount = 3;

  /// <summary>单帧列宽。</summary>
  public const int ColumnWidthPixels = 512;

  /// <summary>单帧列高。</summary>
  public const int ColumnHeightPixels = 1024;

  /// <summary>各帧不透明躯体高度（仅文档/调试；缩放见 UniformScaleConfig）。</summary>
  public static readonly int[] BodyHeightPixels = { 487, 500, 485 };

  /// <summary>各帧脚底锚点（列内实测，与 PNG 一致）。</summary>
  public static readonly SceneCharacterSpriteFramePivotEntry[] FootPivots =
  {
    new(293, 733),
    new(245, 734),
    new(204, 733),
  };

  /// <summary>三帧源矩形（整列裁剪）。</summary>
  public static readonly Rectangle[] BreathFrameRects =
  {
    new(0, 0, ColumnWidthPixels, ColumnHeightPixels),
    new(ColumnWidthPixels, 0, ColumnWidthPixels, ColumnHeightPixels),
    new(ColumnWidthPixels * 2, 0, ColumnWidthPixels, ColumnHeightPixels),
  };

  /// <summary>
  /// 取帧源矩形。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>源矩形。</returns>
  public static Rectangle GetFrameRect(int frameIndex)
  {
    return BreathFrameRects[ClampFrameIndex(frameIndex)];
  }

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
