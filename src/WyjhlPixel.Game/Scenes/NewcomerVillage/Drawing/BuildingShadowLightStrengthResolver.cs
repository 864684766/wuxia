using System;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 根据脚底与光源位置计算简易光照强度。
/// </summary>
public static class BuildingShadowLightStrengthResolver
{
  /// <summary>
  /// 返回 0–1，越大表示越靠近受光侧。
  /// </summary>
  /// <param name="footCenter">建筑底边中心。</param>
  /// <returns>光照 Lerp 系数。</returns>
  public static float Resolve(Vector2 footCenter)
  {
    float lx = NewcomerVillageBuildingLightConfig.LightWorldX;
    float ly = NewcomerVillageBuildingLightConfig.LightWorldY;
    float dx = footCenter.X - lx;
    float dy = footCenter.Y - ly;
    float len = MathF.Sqrt(dx * dx + dy * dy);
    if (len < 1f)
      return 0f;
    float nx = dx / len;
    float ny = dy / len;
    float facing = (nx + ny) * 0.5f;
    return Math.Clamp(facing * NewcomerVillageBuildingLightConfig.MaxLerpFactor, 0f, 1f);
  }
}
