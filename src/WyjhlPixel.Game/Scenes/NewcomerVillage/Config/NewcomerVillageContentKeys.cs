namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 新手村 Content.Load 资源键（相对 Content 根目录，无扩展名）。
/// </summary>
public static class NewcomerVillageContentKeys
{
  /// <summary>新手村底图。</summary>
  public const string BaseMap = "Tiles/NewcomerVillage/VillageBase Map";

  /// <summary>新手村碰撞底图（黑=阻挡，白=可走）。</summary>
  public const string CollisionMap = "Tiles/NewcomerVillage/VillageBaseMap_Collision";

  /// <summary>建筑精灵表。</summary>
  public const string BuildSprites = "Sprites/NewcomerVillage/buildSprites";

  /// <summary>建筑脚底半透明阴影 PNG。</summary>
  public const string BuildingShadow = "Sprites/NewcomerVillage/buildingShadow";

  /// <summary>主角行走精灵表（Sprites/Protagonist/walk.png）。</summary>
  public const string UserRole = "Sprites/Protagonist/walk";

  /// <summary>通用宝箱精灵表。</summary>
  public const string Chest = "Sprites/Common/Chest_SpriteSheet";
}
