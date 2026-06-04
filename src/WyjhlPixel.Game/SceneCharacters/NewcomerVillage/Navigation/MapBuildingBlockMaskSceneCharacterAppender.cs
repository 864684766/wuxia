using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Navigation;

/// <summary>
/// 将场景人物圆形阻挡写入 8px 建筑格掩码。
/// </summary>
public static class MapBuildingBlockMaskSceneCharacterAppender
{
  /// <summary>
  /// 追加全部场景人物阻挡。
  /// </summary>
  /// <param name="mask">8px 阻挡掩码。</param>
  /// <param name="tileSize">格边长。</param>
  public static void Append(bool[,] mask, int tileSize)
  {
    foreach (var entry in NewcomerVillageSceneCharacterPlacements.All)
      MarkOne(mask, entry, tileSize);
  }

  private static void MarkOne(
    bool[,] mask,
    SceneCharacterPlacementEntry entry,
    int tileSize)
  {
    float radius = NewcomerVillageSceneCharacterCollisionRadiusResolver.Resolve(
      entry.CharacterId);
    if (radius <= 0f)
      return;
    MapSceneCharacterCircleTileMarker.Mark(
      mask, entry.WorldBottomCenter, radius, tileSize);
  }
}
