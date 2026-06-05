using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 钓翁裁剪矩形内脚底原点（锁定世界脚点，避免动画漂移）。
/// </summary>
public static class NewcomerVillageFishermanS124SpriteTrimFootOriginProvider
{
  /// <summary>取 SpriteBatch 原点（相对源矩形左上角）。</summary>
  public static Vector2 Get(int frameIndex)
  {
    var pivot = NewcomerVillageFishermanS124SpriteConfig.GetDrawOrigin(frameIndex);
    return new Vector2(pivot.OriginX, pivot.OriginY);
  }
}
