using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 裁剪框内脚底原点（三帧恒定，配合共用裁剪框）。
/// </summary>
public static class NewcomerVillageFarmerSpriteTrimFootOriginResolver
{
  /// <summary>
  /// 解析 SpriteBatch 原点（相对裁剪矩形左上角）。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>原点。</returns>
  public static SceneCharacterSpriteFramePivot Resolve(int frameIndex)
  {
    var foot = NewcomerVillageFarmerSpriteConfig.GetFootPivot(frameIndex);
    var trim = NewcomerVillageFarmerSpriteTrimRectResolver.GetColumnLocalRect(frameIndex);
    int ox = foot.OriginX - trim.X;
    int oy = foot.OriginY - trim.Y;
    return new SceneCharacterSpriteFramePivot(ox, oy);
  }
}
