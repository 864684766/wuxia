using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判定建筑精灵像素是否不透明（可产生碰撞）。
/// </summary>
public static class BuildingSpriteOpaqueChecker
{
  /// <summary>
  /// 判定像素是否计入建筑碰撞。
  /// </summary>
  /// <param name="color">像素颜色。</param>
  /// <returns>是否不透明。</returns>
  public static bool IsOpaque(Color color)
  {
    return color.A >= Config.MapBuildingCollisionConfig.MinOpaqueAlpha;
  }
}
