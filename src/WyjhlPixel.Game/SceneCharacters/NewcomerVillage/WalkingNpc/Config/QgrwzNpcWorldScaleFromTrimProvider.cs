namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

/// <summary>
/// 乞丐缩放（预缩放 230 宽素材按纹理 1:1 原图绘制）。
/// </summary>
public static class QgrwzNpcWorldScaleFromTrimProvider
{
  /// <summary>与 PNG 像素 1:1，不再二次缩小。</summary>
  public const float NativeAssetWorldScale = 1f;

  /// <summary>按朝向与动画列计算世界缩放。</summary>
  public static float Get(int rowIndex, int columnIndex)
  {
    _ = rowIndex;
    _ = columnIndex;
    return NativeAssetWorldScale;
  }
}
