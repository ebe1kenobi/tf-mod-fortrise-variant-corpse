using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FortRise;
using HarmonyLib;
using Microsoft.Xna.Framework.Input;
using Monocle;
using TowerFall;
using static TowerFall.Player;

namespace TFModFortRiseVariantCorpse
{
  internal class MyXGamepadInput : IHookable
  {
    public static Dictionary<int, bool> ShoulderCheck = new Dictionary<int, bool>(8);

    public static void Load(IHarmony harmony)
    {
      harmony.Patch(
          AccessTools.DeclaredConstructor(typeof(XGamepadInput), [
            typeof(int),
          ]),
          prefix: new HarmonyMethod(ctor_patch)
      );
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(XGamepadInput), nameof(XGamepadInput.GetState)),
          postfix: new HarmonyMethod(GetState_patch)
      );
    }

    public static void ctor_patch(XGamepadInput __instance, int xGamepadID) {
      ShoulderCheck[xGamepadID] = false;
    }

    // __result DOIT etre passe par ref : InputState est une struct, donc sans "ref"
    // la reaffectation ci-dessous serait faite sur une copie locale et la valeur
    // reellement retournee par GetState resterait inchangee (patch sans effet).
    public static void GetState_patch(XGamepadInput __instance, ref InputState __result)
    {

      if (!TFModFortRiseVariantCorpseModule.activated(__instance.XGamepadIndex)) return;

      MInput.XGamepadData xgamepad = __instance.XGamepad;
      ShoulderCheck[__instance.XGamepadIndex] = xgamepad.Check(Buttons.LeftShoulder) || xgamepad.Check(Buttons.RightShoulder);

      __result = new InputState
      {
        MoveX = __result.MoveX,
        MoveY = __result.MoveY,
        AimAxis = __result.AimAxis,
        JumpCheck = __result.JumpCheck,
        JumpPressed = __result.JumpPressed,
        ShootCheck = __result.ShootCheck,
        ShootPressed = __result.ShootPressed,
        AltShootCheck = __result.AltShootCheck,
        AltShootPressed = __result.AltShootPressed,

        //DodgeCheck = (xgamepad.Check(Buttons.LeftShoulder) || xgamepad.Check(Buttons.RightShoulder) || xgamepad.LeftTriggerCheck(0.1f) || xgamepad.RightTriggerCheck(0.1f)),
        //DodgePressed = (xgamepad.Pressed(Buttons.LeftShoulder) || xgamepad.Pressed(Buttons.RightShoulder) || xgamepad.LeftTriggerPressed(0.1f) || xgamepad.RightTriggerPressed(0.1f)),
        
        //desactivate dodge on shoulder
        DodgeCheck = xgamepad.LeftTriggerCheck(0.1f) || xgamepad.RightTriggerCheck(0.1f),
        DodgePressed = xgamepad.LeftTriggerPressed(0.1f) || xgamepad.RightTriggerPressed(0.1f),

        //ShoulderCheck = xgamepad.Check(Buttons.LeftShoulder) || xgamepad.Check(Buttons.RightShoulder),
        //ShoulderPressed = xgamepad.Pressed(Buttons.LeftShoulder) || xgamepad.Pressed(Buttons.RightShoulder),
        //ShoulderReleased = xgamepad.Released(Buttons.LeftShoulder) || xgamepad.Released(Buttons.RightShoulder),

        ArrowsPressed = __result.ArrowsPressed
      };
    }
  }
}
