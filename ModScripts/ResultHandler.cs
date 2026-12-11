using HarmonyLib;
using MonsterLove.StateMachine;
using System;
using KaminokoKeyViewer.Component;

namespace KaminokoKeyViewer
{
    public static class Patch
    {
        [HarmonyPatch(typeof(StateBehaviour), nameof(StateBehaviour.ChangeState), new Type[] { typeof(Enum) })]
        static class ChangeStatePatch
        {
            static void Postfix(Enum newState)
            {
                switch ((States)newState)
                {
                    case States.Fail:
                    case States.Fail2:
                        KeyInputManager.Die();
                        break;
                    case States.Won:
                        if (scrController.instance.noFail && scrController.instance.playerOne.marginTracker.GetDeaths() != 0) 
                            KeyInputManager.Die();
                        else KeyInputManager.Clear();
                        break;
                    default:
                        KeyInputManager.ResetPatch();
                        break;
                }
            }
        }

        [HarmonyPatch(typeof(scrUIController), "WipeToBlack")]
        public static class WipeToBlackPatch
        {
            public static void Postfix()
            {
                Main.KeyViewer.isNervous = false;
                KeyInputManager.ResetPatch();
            }
        }
        [HarmonyPatch(typeof(scnEditor), "ResetScene")]
        public static class ResetScenePatch
        {
            public static void Postfix()
            {
                Main.KeyViewer.isNervous = false;
                KeyInputManager.ResetPatch();
            }
        }
        [HarmonyPatch(typeof(scnEditor), "SwitchToEditMode")]
        public static class SwitchToEditModePatch
        {
            public static void Postfix()
            {
                Main.KeyViewer.isNervous = false;
                KeyInputManager.ResetPatch();
            }
        }

        [HarmonyPatch(typeof(scrPlanet), "MoveToNextFloor")]
        public static class MoveToNextFloorPatch
        {
            static float bpm = 0f;
            static float pitch = 1f;
            public static void Postfix(scrPlanet __instance)
            {
                double speed = __instance.controller.currFloor != null ? __instance.controller.currFloor.speed : 1.0;
                pitch = ADOBase.conductor.song.pitch;
                bpm = ADOBase.conductor.bpm * pitch;
                //double floorBPM = getRealBPM(floor, bpm) * pitch;
                if ((bpm * speed) >= Main.setting.NervousBPM)
                {
                    Main.KeyViewer.isNervous = true;
                }
                else
                {
                    Main.KeyViewer.isNervous = false;
                }
                scrKaminokoKeyViewer keyViewer = Main.KeyViewer;
                keyViewer.Kaminoko.sprite = keyViewer.Kaminoko.image.sprite = keyViewer.isNervous ? KaminokoBundleManager.Instance.KaminokoNervous
                    : KaminokoBundleManager.Instance.KaminokoIdle;
            }
            public static double getRealBPM(scrFloor floor, float bpm)
            {
                if (floor == null)
                    return bpm;
                if (floor.nextfloor == null)
                    return (ADOBase.controller.currFloor != null ? ADOBase.controller.currFloor.speed : 1f) * bpm;
                return 60.0 / (floor.nextfloor.entryTime - floor.entryTime);
            }
        }
        [HarmonyPatch(typeof(scrController), "StartLoadingScene")]
        public static class StartLoadingScenePatch
        {
            public static void Postfix()
            {
                Main.KeyViewer.isNervous = false;
                KeyInputManager.ResetPatch();
            }
        }
    }
}