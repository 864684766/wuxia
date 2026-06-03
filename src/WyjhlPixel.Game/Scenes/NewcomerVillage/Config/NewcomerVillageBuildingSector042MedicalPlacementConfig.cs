namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 区块 S041/S042 医馆摆放参数（由 S063 迁入，入口南向村道）。
/// </summary>
public static class NewcomerVillageBuildingSector042MedicalPlacementConfig
{
  /// <summary>医馆精灵编号（buildSprites #9）。</summary>
  public const int MedicalHallSpriteId = 9;

  /// <summary>医馆基准底部中心 X（S042 初址）。</summary>
  public const float MedicalHallBaseBottomCenterX = 518f;

  /// <summary>医馆基准底部中心 Y（S042 初址）。</summary>
  public const float MedicalHallBaseBottomCenterY = 353f;

  /// <summary>向右微调像素（贴近村道）。</summary>
  public const float MedicalHallRightwardOffsetPixels = 40f;

  /// <summary>向下微调像素（靠近南侧村道）。</summary>
  public const float MedicalHallDownwardOffsetPixels = 150f;

  /// <summary>医馆底部中心世界 X。</summary>
  public const float MedicalHallBottomCenterX =
    MedicalHallBaseBottomCenterX + MedicalHallRightwardOffsetPixels;

  /// <summary>医馆底部中心世界 Y。</summary>
  public const float MedicalHallBottomCenterY =
    MedicalHallBaseBottomCenterY + MedicalHallDownwardOffsetPixels;
}
