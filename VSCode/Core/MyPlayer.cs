using System;
using System.Collections.Generic;
using System.Net;
using FortRise;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Monocle;
using MonoMod.Utils;
using TowerFall;
using static TowerFall.Player;

namespace TFModFortRiseVariantCorpse
{
  public class MyPlayer : IHookable
  {
    public static Dictionary<int, bool> isFakingDeath = new Dictionary<int, bool>(8);
    public static Dictionary<int, PlayerCorpse> fakeCorpse = new Dictionary<int, PlayerCorpse>(8);
    public static Dictionary<int, Player> player = new Dictionary<int, Player>(8);
    public static Dictionary<int, WrapHitbox> collider = new Dictionary<int, WrapHitbox>(8);
    public static Dictionary<int, bool> purpleParticle = new Dictionary<int, bool>(8);

    public static void Load(IHarmony harmony)
    {
      harmony.Patch(
          AccessTools.DeclaredConstructor(typeof(Player), [
            typeof(int),
            typeof(Vector2),
            typeof(Allegiance),
            typeof(Allegiance),
            typeof(PlayerInventory),
            typeof(HatStates),
            typeof(bool),
            typeof(bool),
            typeof(bool)
          ]),
          postfix: new HarmonyMethod(ctor_patch)
      );
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(Player), nameof(Player.Update)),
          postfix: new HarmonyMethod(Update_patch)
      );
      // Prefix (et non postfix) : quand le joueur fait le mort, on doit POUVOIR
      // sauter le rendu du HUD vanilla, ce qu'un postfix ne permet pas.
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(Player), nameof(Player.HUDRender)),
          prefix: new HarmonyMethod(HUDRender_patch)
      );
    }


    public static void ctor_patch(Player __instance, int playerIndex, Vector2 position, Allegiance allegiance, Allegiance teamColor, global::TowerFall.PlayerInventory inventory, global::TowerFall.Player.HatStates hatState, bool frozen, bool flash, bool indicator)
    {
      isFakingDeath[playerIndex] = false;
      fakeCorpse[playerIndex] = null;
      player[playerIndex] = __instance;

      // Nouvelle manche, nouvel archer : son compteur de fleches redevient visible.
      // Sans cette ligne, un joueur couche au coup de sifflet gardait un compteur
      // cache toute la manche suivante - Monocle ne nettoie rien de lui-meme.
      MyArrowHUD.Show(playerIndex);
    }

    /// <summary>
    /// Le HUD n'est dessine que si le joueur ne fait PAS le mort : sinon il trahirait
    /// la ruse (indicateur au-dessus de la tete) alors qu'il est cense etre mort.
    ///
    /// **A ne pas croire sur parole.** HUDRender tient en trois lignes, donc le JIT la
    /// recopie souvent chez son appelant, et le patch n'a plus rien a intercepter. Ce
    /// prefix part quand il part ; c'est <see cref="MyArrowHUD"/>, pose sur la methode
    /// du dessous, qui garantit la disparition du compteur de fleches.
    /// </summary>
    public static bool HUDRender_patch(Player __instance, bool wrapped)
    {
      bool faking;
      return !isFakingDeath.TryGetValue(__instance.PlayerIndex, out faking) || !faking;
    }

    public static void Update_patch(Player __instance)
    {

      if (!TFModFortRiseVariantCorpseModule.activated(__instance.PlayerIndex)) return;

      //check only Xgamepad supported
      if (!MyXGamepadInput.ShoulderCheck.ContainsKey(__instance.PlayerIndex)) return;

      if (MyXGamepadInput.ShoulderCheck[__instance.PlayerIndex] && !isFakingDeath[__instance.PlayerIndex])
      {
        StartFakeDeath(__instance.PlayerIndex, __instance);
      }

      if (!MyXGamepadInput.ShoulderCheck[__instance.PlayerIndex] && isFakingDeath[__instance.PlayerIndex])
      {
        EndFakeDeath(__instance.PlayerIndex, __instance);
      }

      if (isFakingDeath[__instance.PlayerIndex])
      {
        UpdateFakeDeath(__instance.PlayerIndex, __instance);
      }
    }

    public static void StartFakeDeath(int playerIndex, global::TowerFall.Player self)
    {
      if (!isFakingDeath[playerIndex] && !player[playerIndex].Dead)
      {
        isFakingDeath[playerIndex] = true;
        MyArrowHUD.Hide(playerIndex, self.ArrowHUD);
        purpleParticle[playerIndex] = self.ArcherData.PurpleParticles;
        self.ArcherData.PurpleParticles = false;
        //player[playerIndex].Collidable = false;
        WrapHitbox newCollider = new WrapHitbox(1f, 0f, 0f, 8f);
        
        var dynData = DynamicData.For(player[playerIndex]);
        collider[playerIndex] = (WrapHitbox)dynData.Get("Collider");
        dynData.Set("Collider", newCollider);
        dynData.Dispose();
        player[playerIndex].Visible = false;
        fakeCorpse[playerIndex] = new PlayerCorpse(player[playerIndex], -1);
        player[playerIndex].Level.Add<PlayerCorpse>(fakeCorpse[playerIndex]);
      }
    }

    public static void EndFakeDeath(int playerIndex, global::TowerFall.Player self)
    {
      if (isFakingDeath[playerIndex] && !player[playerIndex].Dead)
      {
        self.ArcherData.PurpleParticles = purpleParticle[playerIndex];
        isFakingDeath[playerIndex] = false;
        MyArrowHUD.Show(playerIndex);
        //player[playerIndex].Collidable = true;
        var dynData = DynamicData.For(player[playerIndex]);
        dynData.Set("Collider", collider[playerIndex]);
        dynData.Dispose();
        player[playerIndex].Visible = true;
        if (fakeCorpse[playerIndex] != null && fakeCorpse[playerIndex].Scene != null)
        {
          player[playerIndex].Position = fakeCorpse[playerIndex].Position;
          fakeCorpse[playerIndex].RemoveSelf();
          fakeCorpse[playerIndex] = null;
        }
      }
    }
    private static void UpdateFakeDeath(int playerIndex, global::TowerFall.Player self)
    {
      if (isFakingDeath[playerIndex] && fakeCorpse[playerIndex] != null)
      {
        //fakeCorpse[playerIndex].Position = player[playerIndex].Position;
        //fakeCorpse[playerIndex].Speed = player[playerIndex].Speed;
        player[playerIndex].Position = fakeCorpse[playerIndex].Position; //no movement allowed
        player[playerIndex].Speed = fakeCorpse[playerIndex].Speed; //no movement allowed
        var dynData = DynamicData.For(fakeCorpse[playerIndex]);
        dynData.Set("Facing", player[playerIndex].Facing);
        dynData.Dispose();
      }
    }
  }
}
