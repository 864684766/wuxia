using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Animation;

/// <summary>
/// 新手村场景人物动画时钟缓冲（与 Placements 一一对应）。
/// </summary>
public sealed class NewcomerVillageSceneCharacterAnimStateBuffer
{
  private readonly SceneCharacterAnimElapsedState[] _states;

  /// <summary>创建与摆放数量一致的动画状态。</summary>
  public NewcomerVillageSceneCharacterAnimStateBuffer()
  {
    int count = NewcomerVillageSceneCharacterPlacements.All.Length;
    _states = new SceneCharacterAnimElapsedState[count];
  }

  /// <summary>获取内部状态数组（只读绘制/更新用）。</summary>
  /// <returns>动画状态数组。</returns>
  public SceneCharacterAnimElapsedState[] GetStates()
  {
    return _states;
  }
}
