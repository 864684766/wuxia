using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 统一 <see cref="NewcomerVillagePlayerPhysicsConfig.CollisionMaskOffsetY"/> 的符号：
/// 配置正值 = 碰撞内容在屏幕上移（世界 Y 减小）。
/// </summary>
public static class CollisionMaskOffsetYApplier
{
  /// <summary>
  /// 世界 Y 映射到碰撞图采样行时使用（加到 worldY）。
  /// </summary>
  /// <param name="worldPy">底图世界 Y。</param>
  /// <returns>用于 UV 的校正 Y。</returns>
  public static float ToSamplingWorldY(float worldPy)
  {
    return worldPy + ReadOffset();
  }

  /// <summary>
  /// 碰撞图纹理行映射到世界 Y 时使用（从 mappedY 减去偏移）。
  /// </summary>
  /// <param name="mappedWorldY">未校准的世界 Y。</param>
  /// <returns>校准后的世界 Y。</returns>
  public static float ToMappedWorldY(float mappedWorldY)
  {
    return mappedWorldY - ReadOffset();
  }

  /// <summary>
  /// 碰撞图绘制锚点世界 Y（正值使贴图向上移）。
  /// </summary>
  /// <param name="anchorWorldY">未校准的锚点 Y。</param>
  /// <returns>绘制用锚点 Y。</returns>
  public static float ToDrawAnchorWorldY(float anchorWorldY)
  {
    return anchorWorldY - ReadOffset();
  }

  private static float ReadOffset()
  {
    return NewcomerVillagePlayerPhysicsConfig.CollisionMaskOffsetY;
  }
}
