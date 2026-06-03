namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 调试 overlay 用地形类别（仅不可行走区域着色）。
/// </summary>
public enum WalkabilityDebugTerrainKind
{
  /// <summary>可行走，不着色。</summary>
  None = 0,

  /// <summary>碰撞底图黑色阻挡区。</summary>
  TerrainBlocked = 1,

  /// <summary>建筑精灵占用区。</summary>
  Building = 4,
}
