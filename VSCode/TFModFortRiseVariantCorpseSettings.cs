using FortRise;
using TowerFall;

namespace TFModFortRiseVariantCorpse
{
  public class TFModFortRiseVariantCorpseSettings : ModuleSettings
  {
    public override void Create(ISettingsCreate settings)
    {
      settings.CreateOnOff("Variant activated even \n\nwhen variant is not selected", activated, (x) => activated = x);
      settings.CreateOptions("Activated For", activatedFor, ["All", "Purple"], (x) => activatedFor = x.Item1);

    }
    //[SettingsName("Variant activated even \n\nwhen variant is not selected")]
    public bool activated { get; set; } = false;

    //public const int all = 0;
    //public const int purple = 1;
    //[SettingsName("Activated For")]
    //[SettingsOptions("All", "Purple")]
    public string activatedFor { get; set; } = "Purple";
  }
}
