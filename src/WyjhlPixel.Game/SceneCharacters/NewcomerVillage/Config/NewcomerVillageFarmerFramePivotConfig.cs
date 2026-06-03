using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫各帧脚底锚点（纹理加载时已对齐）。
/// </summary>
public static class NewcomerVillageFarmerFramePivotConfig
{
  /// <summary>
  /// 取指定帧锚点。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>锚点。</returns>
  public static SceneCharacterSpriteFramePivot GetPivot(int frameIndex)
  {
    var entry = NewcomerVillageFarmerSpriteConfig.GetFootPivot(frameIndex);
    return new SceneCharacterSpriteFramePivot(entry.OriginX, entry.OriginY);
  }
}
