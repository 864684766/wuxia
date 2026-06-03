using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 用 Color.Lerp 为阴影贴图构建着色（简易动态光照）。
/// </summary>
public static class BuildingShadowLightColorBuilder
{
  /// <summary>
  /// 由脚底位置计算绘制颜色。
  /// </summary>
  /// <param name="footCenter">建筑底边中心。</param>
  /// <returns>SpriteBatch 乘色。</returns>
  public static Color Build(Vector2 footCenter)
  {
    float t = BuildingShadowLightStrengthResolver.Resolve(footCenter);
    return Color.Lerp(
      NewcomerVillageBuildingLightConfig.ShadowBaseColor,
      NewcomerVillageBuildingLightConfig.ShadowLitColor,
      t);
  }
}
