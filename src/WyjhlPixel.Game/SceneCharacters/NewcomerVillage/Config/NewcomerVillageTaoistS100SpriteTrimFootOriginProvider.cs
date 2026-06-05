using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 道士 S100 裁剪矩形内脚底原点（绝对脚点 − 裁剪左上角）。
/// </summary>
public static class NewcomerVillageTaoistS100SpriteTrimFootOriginProvider
{
  /// <summary>取绘制原点（相对源矩形左上角）。</summary>
  public static Vector2 Get(int frameIndex)
  {
    var trim = NewcomerVillageTaoistS100SpriteTrimFrameRects.Get(frameIndex);
    var foot = NewcomerVillageTaoistS100SpriteConfig.GetFootPivot(frameIndex);
    return new Vector2(foot.OriginX - trim.X, foot.OriginY - trim.Y);
  }
}
