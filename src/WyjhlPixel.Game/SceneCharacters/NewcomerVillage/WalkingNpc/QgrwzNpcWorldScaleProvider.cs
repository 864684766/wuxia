using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 乞丐老人世界缩放（与主角/NPC 同逻辑高度）。
/// </summary>
public static class QgrwzNpcWorldScaleProvider
{
  /// <summary>
  /// 获取统一 scale。
  /// </summary>
  public static float Get()
  {
    return SceneCharacterIntegerLogicalHeightScaleResolver.Resolve(
      QgrwzNpcSpriteTrimFrameRects.ReferenceTrimHeightPixels,
      NewcomerVillageCharacterDisplayConfig.LogicalDisplayHeightPixels);
  }
}
