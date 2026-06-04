namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫三帧共用裁剪框尺寸（列内像素，脚底对齐）。
/// </summary>
public static class NewcomerVillageFarmerSpriteUniformTrimConfig
{
  /// <summary>共用裁剪宽（取三帧最大宽）。</summary>
  public const int UniformWidthPixels = 242;

  /// <summary>共用裁剪高（取三帧最大高）。</summary>
  public const int UniformHeightPixels = 294;

  /// <summary>脚底在裁剪框内的 X（相对裁剪左缘，参考帧 0）。</summary>
  public const int FootAnchorXInTrim = 113;
}
