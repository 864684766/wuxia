using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 调试地形类别到半透明颜色的映射。
/// </summary>
public static class WalkabilityDebugTerrainColorMapper
{
  /// <summary>
  /// 获取地形对应的 overlay 颜色。
  /// </summary>
  /// <param name="kind">地形类别。</param>
  /// <returns>半透明颜色；可行走返回透明。</returns>
  public static Color Resolve(WalkabilityDebugTerrainKind kind)
  {
    return kind switch
    {
      WalkabilityDebugTerrainKind.TerrainBlocked =>
        NewcomerVillageWalkabilityDebugConfig.TerrainBlockedTint,
      WalkabilityDebugTerrainKind.Building =>
        NewcomerVillageWalkabilityDebugConfig.BuildingTerrainTint,
      _ => Color.Transparent,
    };
  }
}
