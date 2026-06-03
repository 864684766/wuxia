namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 行走分析结果：碰撞状态 + 调试地形网格。
/// </summary>
public sealed class MapAnalyzedWalkabilityAnalysisResult
{
  /// <summary>行走碰撞状态（移动与掩码）。</summary>
  public MapWalkabilityCollisionState CollisionState { get; }

  /// <summary>合并阻挡掩码（与 CollisionState.Mask 相同）。</summary>
  public MapAnalyzedBlockedMask Mask => CollisionState.Mask;

  /// <summary>调试地形网格。</summary>
  public MapAnalyzedDebugTerrainGrid Terrain { get; }

  /// <summary>
  /// 创建分析结果。
  /// </summary>
  /// <param name="collisionState">行走碰撞状态。</param>
  /// <param name="terrain">地形网格。</param>
  public MapAnalyzedWalkabilityAnalysisResult(
    MapWalkabilityCollisionState collisionState,
    MapAnalyzedDebugTerrainGrid terrain)
  {
    CollisionState = collisionState;
    Terrain = terrain;
  }
}
