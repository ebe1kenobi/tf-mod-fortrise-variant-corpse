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
        // Header commun a tous mes mods : sans lui FortRise retombe sur le nom du
        // mod et chacun cree sa propre colonne dans l'ecran des variantes.
        Header = "EBE1 MODS",
        Title = "Corpse",
        Flags = CustomVariantFlags.None,
        Icon = TextureRegistry.Corpse
      });
    }
  }
}
