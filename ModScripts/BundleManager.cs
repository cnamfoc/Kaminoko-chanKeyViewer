using UnityEngine;
using Object = UnityEngine.Object;

namespace KaminokoKeyViewer
{
    public class KaminokoBundleManager
    {
        public static KaminokoBundleManager Instance;
        public readonly AssetBundle Bundle;
        public Sprite[] PressedKeySprites;
        public Sprite[] UnpressedKeySprites;
        public Sprite[] FPressedKeySprites;
        public Sprite[] FUnpressedKeySprites;
        public Sprite KaminokoIdle;
        public Sprite KaminokoIdleWink;
        public Sprite Table;
        public Sprite KaminokoDie;
        public Sprite KaminokoClear;
        public Sprite KaminokoNervous;
        public Sprite KaminokoSmash;
        public Sprite KaminokoClearNoLeg;
        public Sprite KaminokoClearMoth;
        public Sprite KaminokoClearMothNoLeg;
        public GameObject KeyViewerObject;

        public KaminokoBundleManager()
        {
            Bundle = AssetBundle.LoadFromFile(FilesUtility.GetAssetBundlePath("kkv_assets.bundle"));
            PressedKeySprites = new Sprite[16];
            UnpressedKeySprites = new Sprite[2];
            FPressedKeySprites = new Sprite[2];
            FUnpressedKeySprites = new Sprite[2];
            foreach (Object asset in Bundle.LoadAllAssets())
            {
                if (asset is GameObject gameObject && ((GameObject)asset).name == "KaminokoKeyViewer")
                {
                    KeyViewerObject = gameObject;
                    continue;
                }
                if (asset is not Sprite sprite) continue;
                else if (asset.name.StartsWith("pressed_key")) PressedKeySprites[int.Parse(asset.name.Substring(11)) - 1] = sprite;
                else switch (asset.name)
                    {
                        case "idle":
                            KaminokoIdle = sprite;
                            break;
                        case "wink":
                            KaminokoIdleWink = sprite;
                            break;
                        case "smash":
                            KaminokoSmash = sprite;
                            break;
                        case "desk":
                            Table = sprite;
                            break;
                        case "unpressed_left":
                            UnpressedKeySprites[0] = sprite;
                            break;
                        case "unpressed_right":
                            UnpressedKeySprites[1] = sprite;
                            break;
                        case "clear":
                            KaminokoClear = sprite;
                            break;
                        case "clear_noleg":
                            KaminokoClearNoLeg = sprite;
                            break;
                        case "clear_moth":
                            KaminokoClearMoth = sprite;
                            break;
                        case "clear_moth_noleg":
                            KaminokoClearMothNoLeg = sprite;
                            break;
                        case "nervous":
                            KaminokoNervous = sprite;
                            break;
                        case "fail":
                            KaminokoDie = sprite;
                            break;
                        case "leg_left":
                            FUnpressedKeySprites[0] = sprite;
                            break;
                        case "leg_right":
                            FUnpressedKeySprites[1] = sprite;
                            break;
                        case "pressed_leg_left":
                            FPressedKeySprites[0] = sprite;
                            break;
                        case "pressed_leg_right":
                            FPressedKeySprites[1] = sprite;
                            break;
                    }
            }
        }

        public void Dispose()
        {
            Bundle.Unload(true);
            Instance = null;
        }
    }
}