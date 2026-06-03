namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫绘制原点（列内底边中心，三帧恒定）。
/// </summary>
public static class NewcomerVillageFarmerSpriteDrawOriginConfig
{
  /// <summary>列内底边中心 X。</summary>
  public static readonly float BottomCenterX =
    NewcomerVillageFarmerSpriteConfig.ColumnWidthPixels * 0.5f;

  /// <summary>列内底边中心 Y（整列高）。</summary>
  public static readonly float BottomCenterY =
    NewcomerVillageFarmerSpriteConfig.ColumnHeightPixels;
}
