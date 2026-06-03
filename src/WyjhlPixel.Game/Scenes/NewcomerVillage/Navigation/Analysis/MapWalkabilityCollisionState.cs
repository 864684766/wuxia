namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 行走碰撞运行时状态：碰撞像素缓存 + 建筑格 + 合并掩码。
/// </summary>
public sealed class MapWalkabilityCollisionState
{
  /// <summary>碰撞底图像素缓存。</summary>
  public MapCollisionPixelBuffer Collision { get; }

  /// <summary>建筑阻挡格（与 Mask 同尺寸）。</summary>
  public bool[,] Buildings { get; }

  /// <summary>合并后的格子阻挡掩码（调试用）。</summary>
  public MapAnalyzedBlockedMask Mask { get; }

  /// <summary>
  /// 创建行走碰撞状态。
  /// </summary>
  /// <param name="collision">碰撞缓存。</param>
  /// <param name="buildings">建筑阻挡。</param>
  /// <param name="mask">合并掩码。</param>
  public MapWalkabilityCollisionState(
    MapCollisionPixelBuffer collision,
    bool[,] buildings,
    MapAnalyzedBlockedMask mask)
  {
    Collision = collision;
    Buildings = buildings;
    Mask = mask;
  }
}
