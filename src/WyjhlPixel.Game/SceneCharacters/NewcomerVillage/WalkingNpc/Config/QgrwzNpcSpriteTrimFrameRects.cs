using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

/// <summary>
/// 乞丐老人各格抠图后源矩形与脚底（纹理绝对坐标，按格内抠图实测，避免跨行串帧）。
/// </summary>
public static class QgrwzNpcSpriteTrimFrameRects
{
  private static readonly Rectangle[,] TextureRects =
  {
    {
      new(96, 47, 244, 354),
      new(492, 47, 242, 354),
      new(885, 47, 243, 354),
    },
    {
      new(115, 444, 224, 345),
      new(510, 444, 223, 345),
      new(902, 444, 224, 345),
    },
    {
      new(98, 842, 244, 339),
      new(493, 842, 237, 338),
      new(885, 842, 237, 338),
    },
  };

  private static readonly Vector2[] FootPivots =
  {
    new(254, 400),
    new(621, 400),
    new(984, 400),
    new(222, 788),
    new(611, 788),
    new(1008, 788),
    new(242, 1180),
    new(608, 1180),
    new(1022, 1180),
  };

  /// <summary>裁剪参考高度（共用缩放）。</summary>
  public const int ReferenceTrimHeightPixels = 354;

  /// <summary>
  /// 取行列表帧源矩形。
  /// </summary>
  public static Rectangle Get(int rowIndex, int columnIndex)
  {
    int r = Clamp(rowIndex, GridRows() - 1);
    int c = Clamp(columnIndex, QgrwzNpcSpriteConfig.FramesPerDirection - 1);
    return TextureRects[r, c];
  }

  /// <summary>
  /// 取脚底锚点（纹理绝对坐标）。
  /// </summary>
  public static Vector2 GetFootPivot(int rowIndex, int columnIndex)
  {
    int r = Clamp(rowIndex, GridRows() - 1);
    int c = Clamp(columnIndex, QgrwzNpcSpriteConfig.FramesPerDirection - 1);
    int i = r * QgrwzNpcSpriteConfig.GridColumns + c;
    return FootPivots[i];
  }

  /// <summary>
  /// 取 SpriteBatch 原点（相对源矩形左上角）。
  /// </summary>
  public static Vector2 GetDrawOrigin(int rowIndex, int columnIndex)
  {
    var trim = Get(rowIndex, columnIndex);
    var foot = GetFootPivot(rowIndex, columnIndex);
    return new Vector2(foot.X - trim.X, foot.Y - trim.Y);
  }

  private static int GridRows() => QgrwzNpcSpriteConfig.GridRows;

  private static int Clamp(int value, int max)
  {
    if (value < 0)
      return 0;
    if (value > max)
      return max;
    return value;
  }
}
