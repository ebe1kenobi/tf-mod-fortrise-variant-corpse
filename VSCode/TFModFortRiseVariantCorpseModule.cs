using System;
using System.Diagnostics;
using System.Reflection.Metadata;
using FortRise;
using Microsoft.Extensions.Logging;
using Microsoft.Xna.Framework;
using Monocle;
using MonoMod.Cil;
using TowerFall;

namespace TFModFortRiseVariantCorpse
{
  public class TFModFortRiseVariantCorpseModule : Mod
  {
    public static TFModFortRiseVariantCorpseModule Instance;
    private static Type[] Registerables = [
        typeof(TextureRegistry),
        typeof(Variants)

    ];
    internal Type[] Hookables = [
        typeof(MyPlayer),
        typeof(MyXGamepadInput),

    ];
    // purple 0: Color:{R:122 G:66 B:255 A:255}
    // blue 1: Color:{R:60 G:159 B:252 A:255}
    // red  Color:{R:211 G:0 B:0 A:255} 
    // pink Color:{R:248 G:120 B:248 A:255}
    public static Color purple = new Color(122, 66, 255, 255); 

    public static TFModFortRiseVariantCorpseSettings Settings => Instance.GetSettings<TFModFortRiseVariantCorpseSettings>()!;
    public TFModFortRiseVariantCorpseModule(IModContent content, IModuleContext context, ILogger logger) : base(content, context, logger)
    {
      if (!Debugger.IsAttached)
      {
        //Debugger.Launch(); // Proposera d’attacher Visual Studio
      }
      Instance = this;
      TFModFortRiseVariantCorpse.Logger.Init(logger);


      foreach (var hookable in Hookables)
      {
        hookable.GetMethod(nameof(IHookable.Load))!.Invoke(null, [context.Harmony]);
      }

      foreach (var registerable in Registerables)
      {
        registerable.GetMethod(nameof(IRegisterable.Register))!.Invoke(null, [content, context.Registry]);
      }
    }

    public override ModuleSettings CreateSettings()
    {
      return new TFModFortRiseVariantCorpseSettings();
    }



    public static bool activated(int playerIndex) {
      try
      {
        return Variants.Corpse.IsActive()
        || (TFModFortRiseVariantCorpseModule.Settings.activated && activatedFor(playerIndex));
      }
      catch (Exception ex)
      {
        return false; 
      }
    }

    public static bool activatedFor(int playerIndex)
    {
      if (TFModFortRiseVariantCorpseModule.Settings.activatedFor =="All") return true;
      Color color = ArcherData.Get(TFGame.Characters[playerIndex], TFGame.AltSelect[playerIndex]).ColorA;
      return color.Equals(purple);
    }
  }
}
