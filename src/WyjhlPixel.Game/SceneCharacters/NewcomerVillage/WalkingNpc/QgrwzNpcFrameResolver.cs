using Microsoft.Xna.Framework;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 解析当前帧源矩形与翻转。
/// </summary>
public static class QgrwzNpcFrameResolver
{
  /// <summary>
  /// 解析绘制用源矩形。
  /// </summary>
  public static (Rectangle Source, Vector2 Origin, bool FlipHorizontal) Resolve(
    QgrwzNpcFacing facing,
    int animColumn)
  {
    int row = ResolveRow(facing);
    int col = System.Math.Clamp(animColumn, 0, QgrwzNpcSpriteConfig.FramesPerDirection - 1);
    bool flip = facing == QgrwzNpcFacing.Right;
    if (facing == QgrwzNpcFacing.Right)
      row = QgrwzNpcSpriteConfig.LeftRowIndex;
    var source = QgrwzNpcSpriteTrimFrameRects.Get(row, col);
    var origin = QgrwzNpcSpriteTrimFrameRects.GetDrawOrigin(row, col);
    return (source, origin, flip);
  }

  private static int ResolveRow(QgrwzNpcFacing facing)
  {
    return facing switch
    {
      QgrwzNpcFacing.Up => QgrwzNpcSpriteConfig.UpRowIndex,
      QgrwzNpcFacing.Left or QgrwzNpcFacing.Right => QgrwzNpcSpriteConfig.LeftRowIndex,
      _ => QgrwzNpcSpriteConfig.DownRowIndex,
    };
  }
}
