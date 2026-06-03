using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 场景人物摆放条目（世界底边中心 + 角色标识）。
/// </summary>
/// <param name="CharacterId">场景内人物标识。</param>
/// <param name="WorldBottomCenter">世界坐标底边中心（脚底）。</param>
public readonly record struct SceneCharacterPlacementEntry(int CharacterId, Vector2 WorldBottomCenter);
