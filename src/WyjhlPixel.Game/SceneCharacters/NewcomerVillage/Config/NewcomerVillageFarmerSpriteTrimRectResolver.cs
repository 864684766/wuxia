using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 按帧解析共用尺寸的裁剪源矩形（列内坐标）。
/// </summary>
public static class NewcomerVillageFarmerSpriteTrimRectResolver
{
  /// <summary>
  /// 取绘制用源矩形（三帧同宽同高，仅 X 随脚底平移）。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>列内裁剪矩形。</returns>
  public static Rectangle GetColumnLocalRect(int frameIndex)
  {
    var foot = NewcomerVillageFarmerSpriteConfig.GetFootPivot(frameIndex);
    int x = foot.OriginX - NewcomerVillageFarmerSpriteUniformTrimConfig.FootAnchorXInTrim;
    int y = foot.OriginY - NewcomerVillageFarmerSpriteUniformTrimConfig.UniformHeightPixels + 1;
    return BuildRect(x, y);
  }

  private static Rectangle BuildRect(int x, int y)
  {
    return new Rectangle(
      x,
      y,
      NewcomerVillageFarmerSpriteUniformTrimConfig.UniformWidthPixels,
      NewcomerVillageFarmerSpriteUniformTrimConfig.UniformHeightPixels);
  }
}
