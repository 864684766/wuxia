namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 主角碰撞采样：脚底全线 + 方向前探；窄道自动放宽前探膨胀。
/// </summary>
public static class NewcomerVillagePlayerCollisionConfig
{
  /// <summary>脚底横向半宽（世界像素）。</summary>
  public const float LateralHalfWidth = 5f;

  /// <summary>水平行进前探（略短，减轻桥端空气墙）。</summary>
  public const float ForwardLead = 2f;

  /// <summary>向下行进底边前探。</summary>
  public const float DownwardFootLead = 2f;

  /// <summary>脚底采样线相对底边向上偏移。</summary>
  public const float FootInsetFromBottom = 2f;

  /// <summary>向上移动躯干前探高度比例。</summary>
  public const float UpwardBodyLeadRatio = 0.4f;
}
