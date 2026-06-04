using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫裁剪矩形内脚底原点（纹理绝对脚点 − 裁剪左上角）。
/// </summary>
public static class NewcomerVillageFarmerSpriteTrimFootOriginProvider
{
  /// <summary>
  /// 取绘制原点（相对源矩形左上角）。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>原点。</returns>
  public static Vector2 Get(int frameIndex)
  {
    var trim = NewcomerVillageFarmerSpriteTrimFrameRects.Get(frameIndex);
    var foot = NewcomerVillageFarmerSpriteConfig.GetFootPivot(frameIndex);
    return new Vector2(foot.OriginX - trim.X, foot.OriginY - trim.Y);
  }
}
