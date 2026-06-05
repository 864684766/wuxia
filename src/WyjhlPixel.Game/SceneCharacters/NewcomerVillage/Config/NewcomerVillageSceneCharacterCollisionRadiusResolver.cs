namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 按场景人物 Id 解析圆形阻挡半径。
/// </summary>
public static class NewcomerVillageSceneCharacterCollisionRadiusResolver
{
  /// <summary>
  /// 解析半径；未知 Id 返回 0（不阻挡）。
  /// </summary>
  /// <param name="characterId">人物 Id。</param>
  /// <returns>世界像素半径。</returns>
  public static float Resolve(int characterId)
  {
    return characterId switch
    {
      NewcomerVillageSceneCharacterIds.Farmer =>
        NewcomerVillageFarmerCollisionConfig.CircleRadiusWorldPixels,
      NewcomerVillageSceneCharacterIds.WomanFarmer =>
        NewcomerVillageWomanFarmerCollisionConfig.CircleRadiusWorldPixels,
      NewcomerVillageSceneCharacterIds.FishermanS124 =>
        NewcomerVillageFishermanS124CollisionConfig.CircleRadiusWorldPixels,
      NewcomerVillageSceneCharacterIds.TaoistS100 =>
        NewcomerVillageTaoistS100CollisionConfig.CircleRadiusWorldPixels,
      _ => 0f,
    };
  }
}
