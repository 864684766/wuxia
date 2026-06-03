namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 列内脚点 X 转纹理绝对 X。
/// </summary>
public static class SceneCharacterColumnLocalFootTextureXResolver
{
  /// <summary>
  /// 解析纹理空间脚点 X。
  /// </summary>
  /// <param name="columnLocalFootX">列内脚点 X。</param>
  /// <param name="frameIndex">帧/列索引。</param>
  /// <param name="columnWidthPixels">列宽。</param>
  /// <returns>纹理 X。</returns>
  public static int Resolve(
    int columnLocalFootX,
    int frameIndex,
    int columnWidthPixels)
  {
    return frameIndex * columnWidthPixels + columnLocalFootX;
  }
}
