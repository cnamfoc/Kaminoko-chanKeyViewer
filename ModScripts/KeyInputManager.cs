using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using KaminokoKeyViewer.Component;
using UnityEngine;

namespace KaminokoKeyViewer
{

    public static class KeyInputManager
    {
        public static readonly int[] HandLocation = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 12, 13, 9, 8, 10, 11, 14, 15 };        
        public static readonly int[] LegLocation = new int[] { 0, 1, 2, 3 };
        public static bool Reset;
        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);
        private static bool CheckKey(KeyCode keyCode) => (int)keyCode < 0x1000 ? Input.GetKey(keyCode) : GetAsyncKeyState((int)keyCode - 0x1000) != 0;

        public static void ListenKey()
        {
            try
            {
                Setting setting = Main.setting;
                bool[] keyState = new bool[16];
                List<int> leftPressed = new();
                List<int> rightPressed = new();
                int mainCount = 0;
                scrKaminokoKeyViewer keyViewer = Main.KeyViewer;
                while (Main.IsEnabled)
                {
                    if (Reset)
                    {
                        foreach (Key key in keyViewer.keys) key.enable = 0;
                        foreach (Key fkey in keyViewer.fKeys) fkey.enable = 0;
                        keyState = new bool[16];
                        leftPressed.Clear();
                        rightPressed.Clear();
                        keyViewer.leftHand.sprite = KaminokoBundleManager.Instance.UnpressedKeySprites[0];
                        keyViewer.rightHand.sprite = KaminokoBundleManager.Instance.UnpressedKeySprites[1];
                        keyViewer.leftLeg.sprite = KaminokoBundleManager.Instance.FUnpressedKeySprites[0];
                        keyViewer.rightLeg.sprite = KaminokoBundleManager.Instance.FUnpressedKeySprites[1];
                        mainCount = 0;
                        Reset = false;
                    }
                    KeyCode[] keyCodes = setting.KeyCodes;
                    KeyCode[] FkeyCodes = setting.FKeyCodes;
                    for (int i = 0; i < keyCodes.Length; i++)
                    {
                        bool current = CheckKey(keyCodes[HandLocation[i]]);
                        if (current == keyState[i]) continue;
                        int num = setting.FlipHorizontal ? (i < 8 ? 7 : 23) - i : i;
                        bool left = num < 4 || (num >= 8 && num < 12);
                        Key key = keyViewer.keys[num];
                        keyState[i] = current;
                        key.enable = (sbyte)(current ? 1 : 0);
                        List<int> pressed = left ? leftPressed : rightPressed;
                        if (current)
                        {
                            pressed.Add(num);
                            (left ? keyViewer.leftHand : keyViewer.rightHand).sprite = KaminokoBundleManager.Instance.PressedKeySprites[num];
                        }
                        else
                        {
                            pressed.Remove(num);
                            (left ? keyViewer.leftHand : keyViewer.rightHand).sprite =
                                pressed.Count == 0 ? KaminokoBundleManager.Instance.UnpressedKeySprites[left ? 0 : 1] : KaminokoBundleManager.Instance.PressedKeySprites[pressed[pressed.Count - 1]];
                        }
                        if (i >= 8) continue;
                        if (current) mainCount++;
                        else mainCount--;
                        if (keyViewer.gameResult) continue;
                        if (mainCount < 8)
                        {
                            if (!keyViewer.isSmashing) continue;
                            keyViewer.KaminokoSmash.sprite = keyViewer.KaminokoSmash.image.sprite = KaminokoBundleManager.Instance.KaminokoSmash;
                            keyViewer.Kaminoko.enable = 1;
                            keyViewer.leftHand.enable = 1;
                            keyViewer.rightHand.enable = 1;
                            keyViewer.KaminokoSmash.enable = 0;
                            keyViewer.winkOn = false;
                            keyViewer.isSmashing = false;
                        }
                        else if (!keyViewer.isSmashing)
                        {
                            keyViewer.Kaminoko.enable = 0;
                            keyViewer.leftHand.enable = 0;
                            keyViewer.rightHand.enable = 0;
                            keyViewer.KaminokoSmash.enable = 1;
                            keyViewer.isSmashing = true;
                        }
                    }
                    // Track foot key states
                    bool[] footStates = new bool[4];
                    if (!Main.setting.HideFeet)
                    {
                        for (int i = 0; i < FkeyCodes.Length; i++)
                        {
                            bool current = CheckKey(FkeyCodes[LegLocation[i]]);
                            footStates[i] = current;

                            if (!Main.setting.HideFeetKeyboard)
                            {
                                Key fkey = keyViewer.fKeys[i];
                                fkey.enable = (sbyte)(current ? 1 : 0);
                            }
                        }

                        // LEFT LEG: F2 and F3
                        if (footStates[0] || footStates[1])
                        {
                            keyViewer.leftLeg.sprite = KaminokoBundleManager.Instance.FPressedKeySprites[0];
                        }
                        else
                        {
                            keyViewer.leftLeg.sprite = KaminokoBundleManager.Instance.FUnpressedKeySprites[0];
                        }

                        // RIGHT LEG: F7 and F8
                        if (footStates[2] || footStates[3])
                        {
                            keyViewer.rightLeg.sprite = KaminokoBundleManager.Instance.FPressedKeySprites[1];
                        }
                        else
                        {
                            keyViewer.rightLeg.sprite = KaminokoBundleManager.Instance.FUnpressedKeySprites[1];
                        }
                    }
                }
            }
            catch (ThreadAbortException)
            {
            }
            catch (Exception e)
            {
                Main.Logger.Log($"Issue with KeyInputManager{e.Message}");
            }
        }

        public static void Die()
        {
            scrKaminokoKeyViewer keyViewer = Main.KeyViewer;
            if (keyViewer.gameResult) return;
            keyViewer.gameResult = true;
            keyViewer.isSmashing = false;
            keyViewer.winkOn = false;
            keyViewer.KaminokoClear.sprite = keyViewer.KaminokoClear.image.sprite = KaminokoBundleManager.Instance.KaminokoDie;
            keyViewer.KaminokoClear.enable = 1;
            keyViewer.Kaminoko.enable = 0;
            keyViewer.leftHand.enable = 1;
            keyViewer.rightHand.enable = 1;
            Main.ApplyVisibility();
            keyViewer.KaminokoSmash.enable = 0;
        }
        public static void Clear()
        {
            scrKaminokoKeyViewer keyViewer = Main.KeyViewer;
            if (keyViewer.gameResult) return;
            keyViewer.gameResult = true;
            keyViewer.isSmashing = false;
            keyViewer.winkOn = false;
            keyViewer.Kaminoko.enable = 0;
            keyViewer.leftHand.enable = 0;
            keyViewer.rightHand.enable = 0;
            keyViewer.KaminokoSmash.enable = 0;
            Sprite clearSprite = Main.setting.HideFeet ? KaminokoBundleManager.Instance.KaminokoClearNoLeg : KaminokoBundleManager.Instance.KaminokoClear;
            if (scrController.instance != null && scrController.instance.mistakesManager != null
                && scrController.instance.mistakesManager.IsAllPurePerfect() && UnityEngine.Random.value < 0.7f)
            {
                clearSprite = Main.setting.HideFeet ? KaminokoBundleManager.Instance.KaminokoClearMothNoLeg : KaminokoBundleManager.Instance.KaminokoClearMoth;
            }
            keyViewer.KaminokoClear.sprite = keyViewer.KaminokoClear.image.sprite = clearSprite;
            Main.ApplyVisibility(true);
            keyViewer.KaminokoClear.enable = 1;
        }
        public static void ResetPatch()
        {
            scrKaminokoKeyViewer keyViewer = Main.KeyViewer;
            if (!keyViewer.gameResult)
            {
                keyViewer.Kaminoko.sprite = keyViewer.Kaminoko.image.sprite = keyViewer.isNervous ? KaminokoBundleManager.Instance.KaminokoNervous
                    : KaminokoBundleManager.Instance.KaminokoIdle;
            }
            keyViewer.Kaminoko.enable = 1;
            keyViewer.leftHand.enable = 1;
            keyViewer.rightHand.enable = 1;
            if (keyViewer.KaminokoClear.image.enabled && keyViewer.gameResult)
            {
                keyViewer.Kaminoko.enable = 0;
                keyViewer.KaminokoClear.enable = 1;
            }
            else
            {
                keyViewer.KaminokoClear.enable = 0;
            }
            if (keyViewer.KaminokoSmash.image.enabled && keyViewer.isSmashing)
            {
                keyViewer.Kaminoko.enable = 0;
                keyViewer.leftHand.enable = 0;
                keyViewer.rightHand.enable = 0;
                keyViewer.KaminokoSmash.enable = 1;
            }
            else
            {
                keyViewer.KaminokoSmash.enable = 0;
                keyViewer.KaminokoSmash.image.sprite = KaminokoBundleManager.Instance.KaminokoSmash;
            }
            Main.ApplyVisibility();
            keyViewer.gameResult = false;
        }
    }
}