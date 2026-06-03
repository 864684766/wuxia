using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 带类别的主角碰撞采样点。
/// </summary>
public readonly struct MapWorldPlayerCollisionSamplePoint
{
  /// <summary>世界坐标。</summary>
  public Vector2 Position { get; }

  /// <summary>采样类别。</summary>
  public PlayerCollisionSampleKind Kind { get; }

  /// <summary>
  /// 创建采样点。
  /// </summary>
  /// <param name="position">世界坐标。</param>
  /// <param name="kind">类别。</param>
  public MapWorldPlayerCollisionSamplePoint(
    Vector2 position,
    PlayerCollisionSampleKind kind)
  {
    Position = position;
    Kind = kind;
  }
}
