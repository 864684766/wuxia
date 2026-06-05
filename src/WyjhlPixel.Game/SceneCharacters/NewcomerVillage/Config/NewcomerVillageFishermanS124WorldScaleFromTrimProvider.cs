namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 钓翁缩放（预缩放素材 1:1 原图绘制，与农夫一致）。
/// </summary>
public static class NewcomerVillageFishermanS124WorldScaleFromTrimProvider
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
