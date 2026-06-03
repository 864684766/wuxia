using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 向深度队列写入场景人物条目。
/// </summary>
internal static class WorldDepthDrawQueueBuilderSceneCharacterFill
{
  /// <summary>
  /// 填充场景人物绘制项。
  /// </summary>
  /// <param name="entries">目标数组。</param>
  /// <param name="offset">起始下标。</param>
  /// <param name="placements">人物摆放。</param>
  internal static void Fill(
    WorldDepthDrawEntry[] entries,
    int offset,
    SceneCharacterPlacementEntry[] placements)
  {
    for (int i = 0; i < placements.Length; i++)
      entries[offset + i] = CreateEntry(placements, i);
  }

  private static WorldDepthDrawEntry CreateEntry(
    SceneCharacterPlacementEntry[] placements,
    int index)
  {
    var placement = placements[index];
    float sortY = NewcomerVillageSceneCharacterDepthSortYResolver.Resolve(
      placement.WorldBottomCenter);
    float depth = WorldDepthLayerMapper.FromWorldY(
      sortY, NewcomerVillageMapConfig.MapHeight);
    return new WorldDepthDrawEntry(
      sortY, depth, WorldDepthDrawKind.SceneCharacter, index);
  }
}
