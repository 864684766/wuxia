namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Dialogue;

/// <summary>
/// 与乞丐老人对话会话状态。
/// </summary>
public sealed class QgrwzNpcDialogueSession
{
  /// <summary>是否正在对话。</summary>
  public bool IsActive { get; private set; }

  /// <summary>当前行索引。</summary>
  public int LineIndex { get; private set; }

  /// <summary>
  /// 开始对话。
  /// </summary>
  public void Begin()
  {
    IsActive = true;
    LineIndex = 0;
  }

  /// <summary>
  /// 推进或结束；返回是否已结束。
  /// </summary>
  public bool AdvanceOrEnd(int lineCount)
  {
    if (!IsActive)
      return true;
    LineIndex++;
    if (LineIndex >= lineCount)
    {
      End();
      return true;
    }
    return false;
  }

  /// <summary>
  /// 结束对话。
  /// </summary>
  public void End()
  {
    IsActive = false;
    LineIndex = 0;
  }

  /// <summary>
  /// 当前行文案。
  /// </summary>
  public string? GetCurrentLine(string[] lines)
  {
    if (!IsActive || LineIndex < 0 || LineIndex >= lines.Length)
      return null;
    return lines[LineIndex];
  }
}
