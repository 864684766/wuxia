namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫缩放（预缩放素材按纹理 1:1 原图绘制）。
/// </summary>
public static class NewcomerVillageFarmerWorldScaleFromTrimProvider
{
  /// <summary>与 PNG 像素 1:1，不再二次缩小。</summary>
  public const float NativeAssetWorldScale = 1f;

  /// <summary>按帧索引计算世界缩放。</summary>
  public static float Get(int frameIndex)
  {
    _ = frameIndex;
    return NativeAssetWorldScale;
  }
}
