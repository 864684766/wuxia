using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫三帧统一世界缩放（单一常量）。
/// </summary>
public static class NewcomerVillageFarmerWorldScaleUnifiedProvider
{
  /// <summary>
  /// 获取统一世界缩放。
  /// </summary>
  /// <returns>scale。</returns>
  public static float Get()
  {
    return NewcomerVillageFarmerWorldScaleConstantResolver.Resolve();
  }
}
