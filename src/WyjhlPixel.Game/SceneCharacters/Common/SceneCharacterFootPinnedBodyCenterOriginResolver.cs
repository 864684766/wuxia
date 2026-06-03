using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 躯体水平中心 + 脚底 Y 作为 SpriteBatch 原点（稳定脸部）。
/// </summary>
public static class SceneCharacterFootPinnedBodyCenterOriginResolver
{
  /// <summary>
  /// 解析原点（列内像素）。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <param name="footPivot">脚底锚点。</param>
  /// <returns>原点 X/Y。</returns>
  public static SceneCharacterSpriteFramePivot Resolve(
    int frameIndex,
    SceneCharacterSpriteFramePivot footPivot)
  {
    int centerX = NewcomerVillageFarmerSpriteBodyCenterXConfig.Get(frameIndex);
    return new SceneCharacterSpriteFramePivot(centerX, footPivot.OriginY);
  }
}
