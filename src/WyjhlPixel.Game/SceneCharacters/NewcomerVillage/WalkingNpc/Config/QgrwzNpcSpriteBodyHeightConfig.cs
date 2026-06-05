namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

/// <summary>
/// 乞丐老人各格身体高度（纹理像素，不含脚底阴影）。
/// </summary>
public static class QgrwzNpcSpriteBodyHeightConfig
{
  /// <summary>共用身体高度（与农夫一致，不含阴影）。</summary>
  public const int UniformBodyHeightPixels = 45;

  /// <summary>取身体高度（各向行走格一致）。</summary>
  public static int Get(int rowIndex, int columnIndex)
  {
    _ = rowIndex;
    _ = columnIndex;
    return UniformBodyHeightPixels;
  }
}
