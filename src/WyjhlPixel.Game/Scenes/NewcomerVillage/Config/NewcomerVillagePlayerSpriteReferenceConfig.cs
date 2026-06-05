namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 主角站立帧参考尺寸（用于 NPC 与主角身体同高）。
/// </summary>
public static class NewcomerVillagePlayerSpriteReferenceConfig
{
  /// <summary>朝下站立帧裁剪高度（<see cref="UserRoleFrameAtlas.DownFrames"/> 中帧）。</summary>
  public const int DownStandingTrimHeightPixels = 266;

  /// <summary>朝下站立帧人物身体高度（纹理像素，脚底至头顶实测）。</summary>
  public const int DownStandingBodyHeightPixels = 255;

  /// <summary>
  /// 主角身体在逻辑屏上的显示高度（与 <see cref="NewcomerVillageCharacterDisplayConfig"/> 一致算法）。
  /// </summary>
  public static float BodyDisplayHeightPixels =>
    DownStandingBodyHeightPixels
    * (float)NewcomerVillageCharacterDisplayConfig.LogicalDisplayHeightPixels
    / DownStandingTrimHeightPixels;
}
