using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Animation;

/// <summary>
/// 从动画缓冲提取各人物已播放秒数（供深度绘制用）。
/// </summary>
public static class NewcomerVillageSceneCharacterElapsedSecondsExtractor
{
  /// <summary>
  /// 构建与摆放数量一致的秒数数组。
  /// </summary>
  /// <param name="buffer">动画缓冲。</param>
  /// <returns>各人物 elapsed 秒数。</returns>
  public static float[] Extract(NewcomerVillageSceneCharacterAnimStateBuffer buffer)
  {
    var states = buffer.GetStates();
    var result = new float[states.Length];
    for (int i = 0; i < states.Length; i++)
      result[i] = states[i].ElapsedSeconds;
    return result;
  }
}
