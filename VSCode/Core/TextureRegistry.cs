using FortRise;
using Monocle;
using TowerFall;

namespace TFModFortRiseVariantCorpse;

// Optional way to use textures
public class TextureRegistry : IRegisterable
{
    // Variants
    public static ISubtextureEntry Corpse { get; private set; } = null!;

    public static void Register(IModContent content, IModRegistry registry)
    {
    Corpse = registry.Subtextures.RegisterTexture(
                content.Root.GetRelativePath("Content/Atlas/corpse.png")
            );
    }
}