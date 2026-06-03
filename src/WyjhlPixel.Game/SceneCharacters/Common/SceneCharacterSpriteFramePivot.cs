namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 帧内脚底锚点（源矩形左上角为原点）。
/// </summary>
/// <param name="OriginX">脚中心 X。</param>
/// <param name="OriginY">脚行 Y。</param>
public readonly record struct SceneCharacterSpriteFramePivot(int OriginX, int OriginY);
