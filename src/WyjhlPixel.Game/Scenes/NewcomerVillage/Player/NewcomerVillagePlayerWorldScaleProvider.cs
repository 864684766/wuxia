using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 主角世界缩放（整数逻辑像素高度，与农夫一致）。
/// </summary>
public static class NewcomerVillagePlayerWorldScaleProvider
{
  /// <summary>
  /// 按源矩形高度计算缩放。
  /// </summary>
  /// <param name="sourcePixelHeight">当前帧源矩形高。</param>
  /// <returns>世界 scale。</returns>
  public static float Get(int sourcePixelHeight)
  {
    return SceneCharacterIntegerLogicalHeightScaleResolver.Resolve(
      sourcePixelHeight,
      NewcomerVillageCharacterDisplayConfig.LogicalDisplayHeightPixels);
  }
}
