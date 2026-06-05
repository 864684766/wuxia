using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 乞丐老人世界缩放（230 宽预缩放素材 1:1 原图绘制）。
/// </summary>
public static class QgrwzNpcWorldScaleProvider
{
  /// <summary>按朝向与动画列计算 scale。</summary>
  public static float Get(QgrwzNpcFacing facing, int animColumn)
  {
    int row = facing switch
    {
      QgrwzNpcFacing.Up => QgrwzNpcSpriteConfig.UpRowIndex,
      QgrwzNpcFacing.Left or QgrwzNpcFacing.Right => QgrwzNpcSpriteConfig.LeftRowIndex,
      _ => QgrwzNpcSpriteConfig.DownRowIndex,
    };
    return QgrwzNpcWorldScaleFromTrimProvider.Get(row, animColumn);
  }
}
