using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 由底图、碰撞底图与建筑精灵构建行走分析结果。
/// </summary>
public static class MapAnalyzedWalkabilityAnalysisBuilder
{
  /// <summary>
  /// 分析碰撞图与建筑并返回完整结果。
  /// </summary>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="collisionMap">黑白碰撞底图。</param>
  /// <param name="buildSprites">建筑精灵表。</param>
  /// <param name="chestTexture">宝箱纹理。</param>
  /// <returns>分析结果。</returns>
  public static MapAnalyzedWalkabilityAnalysisResult Build(
    Texture2D baseMap,
    Texture2D collisionMap,
    Texture2D buildSprites,
    Texture2D chestTexture)
  {
    var buffer = MapCollisionPixelBufferBuilder.Build(baseMap, collisionMap);
    var grid = MapWalkabilityGridBuilder.Build(baseMap);
    var buildings = MapBuildingBlockMaskBuilder.Build(
      grid, buildSprites, chestTexture);
    var blocked = MapBlockedMaskBuilder.Build(
      buffer, buildings, grid.Rows, grid.Columns);
    var mask = new MapAnalyzedBlockedMask(
      grid.Columns, grid.Rows, grid.TileSize, blocked);
    var terrainBlocked = MapCollisionMaskBuilder.BuildTerrainFlags(buffer, grid);
    var terrain = MapAnalyzedDebugTerrainLabelBuilder.Build(
      grid, terrainBlocked, buildings);
    var state = new MapWalkabilityCollisionState(buffer, buildings, mask);
    return new MapAnalyzedWalkabilityAnalysisResult(state, terrain);
  }
}
