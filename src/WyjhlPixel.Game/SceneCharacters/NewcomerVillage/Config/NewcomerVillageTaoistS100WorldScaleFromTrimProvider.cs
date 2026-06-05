namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 道士 S100 缩放（1:1 原图像素绘制，不二次缩放）。
/// </summary>
public static class NewcomerVillageTaoistS100WorldScaleFromTrimProvider
{
  /// <summary>与 PNG 像素 1:1。</summary>
  public const float NativeAssetWorldScale = 1f;

  /// <summary>按帧索引计算世界缩放。</summary>
  public static float Get(int frameIndex)
  {
    _ = frameIndex;
    return NativeAssetWorldScale;
  }
}
