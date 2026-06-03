using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑阴影着色。
/// </summary>
public static class NewcomerVillageBuildingLightConfig
{
  /// <summary>光源世界 X。</summary>
  public const float LightWorldX = 0f;

  /// <summary>光源世界 Y。</summary>
  public const float LightWorldY = 0f;

  /// <summary>阴影核心色。</summary>
  public static readonly Color ShadowBaseColor = new(4, 8, 14, 220);

  /// <summary>外缘色。</summary>
  public static readonly Color ShadowLitColor = new(18, 24, 32, 175);

  /// <summary>最大 Lerp 强度。</summary>
  public const float MaxLerpFactor = 0.1f;
}
