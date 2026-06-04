namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫各帧不透明躯体水平中心（抠图后实测，用于绘制补偿）。
/// </summary>
public static class NewcomerVillageFarmerSpriteBodyCenterXConfig
{
  /// <summary>各帧躯体中心 X（列内像素）。</summary>
  /// <summary>各帧躯体中心 X（纹理绝对坐标）。</summary>
  public static readonly int[] BodyCenterXPixels = { 448, 736, 1056 };

  /// <summary>
  /// 取帧躯体中心 X。
  /// </summary>
  /// <param name="frameIndex">帧索引。</param>
  /// <returns>中心 X。</returns>
  public static int Get(int frameIndex)
  {
    int i = Clamp(frameIndex);
    return BodyCenterXPixels[i];
  }

  private static int Clamp(int frameIndex)
  {
    if (frameIndex < 0)
      return 0;
    if (frameIndex >= BodyCenterXPixels.Length)
      return BodyCenterXPixels.Length - 1;
    return frameIndex;
  }
}
