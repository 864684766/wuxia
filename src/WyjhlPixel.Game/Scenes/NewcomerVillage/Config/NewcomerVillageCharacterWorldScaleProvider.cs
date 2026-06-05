using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 新手村主角与 NPC 统一世界缩放（按当前帧裁剪高度 → 固定逻辑显示高度）。
/// </summary>
public static class NewcomerVillageCharacterWorldScaleProvider
{
  /// <summary>
  /// 由源矩形高度计算世界 scale，使显示高度为
  /// <see cref="NewcomerVillageCharacterDisplayConfig.LogicalDisplayHeightPixels"/>。
  /// </summary>
  /// <param name="sourcePixelHeight">当前帧源矩形高度（像素）。</param>
  /// <returns>SpriteBatch 统一缩放系数。</returns>
  public static float FromSourceHeight(int sourcePixelHeight)
  {
    return SceneCharacterIntegerLogicalHeightScaleResolver.Resolve(
      sourcePixelHeight,
      NewcomerVillageCharacterDisplayConfig.LogicalDisplayHeightPixels);
  }

  /// <summary>
  /// 按人物身体高度缩放，使 NPC 身体与主角站立帧同高（忽略裁剪框内留白）。
  /// </summary>
  /// <param name="bodyHeightPixels">当前帧身体高度（纹理像素）。</param>
  /// <returns>SpriteBatch 缩放。</returns>
  public static float FromBodyHeightMatchingPlayer(int bodyHeightPixels)
  {
    if (bodyHeightPixels <= 0)
      return 1f;
    return NewcomerVillagePlayerSpriteReferenceConfig.BodyDisplayHeightPixels
      / bodyHeightPixels;
  }
}
