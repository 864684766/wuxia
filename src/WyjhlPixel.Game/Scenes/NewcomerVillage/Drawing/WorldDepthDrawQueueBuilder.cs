using System;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 构建建筑阴影、建筑、宝箱与主角的深度排序绘制队列。
/// </summary>
public static class WorldDepthDrawQueueBuilder
{
  /// <summary>
  /// 构建按 Y 升序排列的绘制队列。
  /// </summary>
  /// <param name="placements">建筑摆放。</param>
  /// <param name="chests">宝箱列表。</param>
  /// <param name="playerState">主角状态。</param>
  /// <param name="sceneCharacters">场景人物摆放。</param>
  /// <returns>排序后的绘制项。</returns>
  public static WorldDepthDrawEntry[] Build(
    BuildingPlacementEntry[] placements,
    TreasureChestEntry[] chests,
    NewcomerVillagePlayerState playerState,
    SceneCharacterPlacementEntry[] sceneCharacters)
  {
    int buildingCount = placements.Length;
    int shadowCount = ResolveShadowEntryCount(buildingCount);
    int npcCount = sceneCharacters.Length;
    int total = shadowCount + buildingCount + chests.Length + npcCount + 1;
    var entries = new WorldDepthDrawEntry[total];
    FillBuildingShadows(entries, 0, placements, shadowCount);
    FillBuildings(entries, shadowCount, placements);
    int chestOffset = shadowCount + buildingCount;
    FillChests(entries, chestOffset, chests);
    int npcOffset = chestOffset + chests.Length;
    WorldDepthDrawQueueBuilderSceneCharacterFill.Fill(
      entries, npcOffset, sceneCharacters);
    FillPlayer(entries, total - 1, playerState, placements);
    Array.Sort(entries, WorldDepthDrawEntryComparer.Compare);
    return entries;
  }

  private static int ResolveShadowEntryCount(int buildingCount)
  {
    if (!NewcomerVillageBuildingShadowConfig.Enabled)
      return 0;
    return buildingCount;
  }

  private static void FillBuildingShadows(
    WorldDepthDrawEntry[] entries,
    int offset,
    BuildingPlacementEntry[] placements,
    int shadowCount)
  {
    for (int i = 0; i < shadowCount; i++)
      entries[offset + i] = CreateBuildingShadowEntry(placements, i);
  }

  private static WorldDepthDrawEntry CreateBuildingShadowEntry(
    BuildingPlacementEntry[] placements,
    int index)
  {
    float footY = placements[index].WorldPosition.Y;
    float sortY = BuildingShadowWorldSortYResolver.Resolve(placements[index]);
    float buildingDepth = WorldDepthLayerMapper.FromWorldY(
      footY, NewcomerVillageMapConfig.MapHeight);
    float shadowDepth = BuildingShadowLayerDepthResolver.Resolve(buildingDepth);
    return new WorldDepthDrawEntry(
      sortY, shadowDepth, WorldDepthDrawKind.BuildingShadow, index);
  }

  private static void FillBuildings(
    WorldDepthDrawEntry[] entries,
    int offset,
    BuildingPlacementEntry[] placements)
  {
    for (int i = 0; i < placements.Length; i++)
      entries[offset + i] = CreateBuildingEntry(placements, i);
  }

  private static WorldDepthDrawEntry CreateBuildingEntry(
    BuildingPlacementEntry[] placements,
    int index)
  {
    float sortY = placements[index].WorldPosition.Y;
    float depth = WorldDepthLayerMapper.FromWorldY(
      sortY, NewcomerVillageMapConfig.MapHeight);
    return new WorldDepthDrawEntry(
      sortY, depth, WorldDepthDrawKind.Building, index);
  }

  private static void FillChests(
    WorldDepthDrawEntry[] entries,
    int offset,
    TreasureChestEntry[] chests)
  {
    for (int i = 0; i < chests.Length; i++)
      entries[offset + i] = CreateChestEntry(chests, i);
  }

  private static WorldDepthDrawEntry CreateChestEntry(
    TreasureChestEntry[] chests,
    int index)
  {
    float sortY = chests[index].WorldPosition.Y;
    float depth = WorldDepthLayerMapper.FromWorldY(
      sortY, NewcomerVillageMapConfig.MapHeight);
    return new WorldDepthDrawEntry(sortY, depth, WorldDepthDrawKind.Chest, index);
  }

  private static void FillPlayer(
    WorldDepthDrawEntry[] entries,
    int playerIndex,
    NewcomerVillagePlayerState playerState,
    BuildingPlacementEntry[] placements)
  {
    float sortY = PlayerWorldDepthSortYResolver.Resolve(
      playerState.DisplayPosition, placements);
    float depth = WorldDepthLayerMapper.FromWorldY(
      sortY, NewcomerVillageMapConfig.MapHeight);
    entries[playerIndex] = new WorldDepthDrawEntry(
      sortY, depth, WorldDepthDrawKind.Player, -1);
  }
}
