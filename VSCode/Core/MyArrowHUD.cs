using System.Collections.Generic;
using FortRise;
using HarmonyLib;
using TowerFall;

namespace TFModFortRiseVariantCorpse
{
  /// <summary>
  /// Cache le compteur de fleches de l'archer qui FAIT LE MORT.
  ///
  /// Un cadavre qui affiche son carquois au-dessus de lui vend la ruse : c'est le
  /// dernier detail qui trahissait un faux mort.
  ///
  /// **Pourquoi ici et pas dans <c>Player.HUDRender</c>.** Le mod y pose deja un
  /// prefix, et il ne part pas de facon fiable : cette methode tient en trois lignes,
  /// donc le JIT la recopie chez son appelant et le patch n'a plus rien a intercepter.
  /// C'est le meme piege que dans PlayTag, ou le decompte de la bombe avait disparu
  /// pour cette raison. La methode du DESSOUS, elle, est trop grosse pour etre
  /// recopiee : le patch part a chaque fois.
  ///
  /// **La portee.** On ne desactive rien globalement : le rendu n'est saute que pour
  /// les ArrowHUD des archers actuellement couches, un par un. Un archer debout, un
  /// autre mode de jeu, une partie sans le variant - rien ne change. Le mod Soccer et
  /// le mod PlayTag patchent la meme methode ; les trois cohabitent, chacun ne rendant
  /// faux que dans son propre cas.
  /// </summary>
  public class MyArrowHUD : IHookable
  {
    /// <summary>
    /// Les compteurs a cacher, ranges par joueur.
    ///
    /// Par INDICE et non dans un simple ensemble d'instances : c'est ce qui permet de
    /// vider l'entree d'un joueur au debut de chaque manche. Monocle ne previent pas de
    /// la fin d'une manche - il ne vide meme pas la scene - donc un registre qu'on ne
    /// nettoie pas explicitement reste rempli des objets de la manche precedente.
    /// </summary>
    private static readonly Dictionary<int, ArrowHUD> hidden = new Dictionary<int, ArrowHUD>(8);

    public static void Load(IHarmony harmony)
    {
      // Prefix, pour POUVOIR sauter le rendu vanilla : un postfix ne le permet pas.
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(ArrowHUD), nameof(ArrowHUD.Render)),
          prefix: new HarmonyMethod(Render_patch)
      );
    }

    /// <summary>L'archer se couche : son compteur disparait.</summary>
    public static void Hide(int playerIndex, ArrowHUD hud)
    {
      if (hud != null)
      {
        hidden[playerIndex] = hud;
      }
    }

    /// <summary>L'archer se releve, ou une nouvelle manche commence.</summary>
    public static void Show(int playerIndex)
    {
      hidden.Remove(playerIndex);
    }

    public static bool Render_patch(ArrowHUD __instance)
    {
      if (hidden.Count == 0)
      {
        return true;
      }

      foreach (ArrowHUD hud in hidden.Values)
      {
        if (ReferenceEquals(hud, __instance))
        {
          return false;
        }
      }

      return true;
    }
  }
}
