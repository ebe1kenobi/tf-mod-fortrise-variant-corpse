using FortRise;

namespace TFModFortRiseVariantCorpse
{
  public class Variants : IRegisterable
  {
    public static IVariantEntry Corpse = null!;

    public static void Register(IModContent content, IModRegistry registry)
    {
      Corpse = registry.Variants.RegisterVariant("Corpse", new()
      {
        Title = "Corpse",
        Flags = CustomVariantFlags.None,
        Icon = TextureRegistry.Corpse
      });
    }
  }
}
