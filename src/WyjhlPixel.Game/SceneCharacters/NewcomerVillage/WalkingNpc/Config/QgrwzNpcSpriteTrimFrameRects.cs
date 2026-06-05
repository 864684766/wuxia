using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

/// <summary>
/// 乞丐老人各格源矩形与脚底（230×193 实测，阴影在脚底下方）。
/// </summary>
public static class QgrwzNpcSpriteTrimFrameRects
{
  private static readonly Rectangle[,] TextureRects =
  {
    {
      new(23, 6, 30, 45),
      new(99, 6, 30, 45),
      new(176, 6, 30, 48),
    },
    {
      new(23, 75, 28, 44),
      new(98, 75, 28, 44),
      new(178, 75, 26, 44),
    },
    {
      new(22, 144, 31, 45),
      new(99, 144, 30, 44),
      new(175, 144, 31, 45),
    },
  };

  private static readonly Vector2[] FootPivots =
  {
    new(41, 50),
    new(114, 50),
    new(190, 53),
    new(37, 118),
    new(111, 118),
    new(190, 118),
    new(39, 188),
    new(112, 187),
    new(195, 188),
  };

  /// <summary>裁剪参考高度（含脚底落地阴影）。</summary>
  public const int ReferenceTrimHeightPixels = 48;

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
