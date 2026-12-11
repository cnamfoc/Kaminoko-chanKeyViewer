using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using UnityModManagerNet;

namespace KaminokoKeyViewer
{
    public class Setting : UnityModManager.ModSettings
    {
        public readonly Dictionary<string, Dictionary<SystemLanguage, string>> Localization = new()
        {
            {
                "kkv.size", new()
                {
                    { SystemLanguage.English, "Size" },
                    { SystemLanguage.German, "Größe" },
                    { SystemLanguage.Korean, "크기" },
                    { SystemLanguage.ChineseSimplified, "大小" },
                    { SystemLanguage.ChineseTraditional, "大小" },
                }
            },
            {
                "kkv.posx", new()
                {
                    { SystemLanguage.English, "X Location" },
                    { SystemLanguage.German, "X-Position" },
                    { SystemLanguage.Korean, "X 위치" },
                    { SystemLanguage.ChineseSimplified, "X 位置" },
                    { SystemLanguage.ChineseTraditional, "X 位置" },
                }
            },
            {
                "kkv.posy", new()
                {
                    { SystemLanguage.English, "Y Location" },
                    { SystemLanguage.German, "Y-Position" },
                    { SystemLanguage.Korean, "Y 위치" },
                    { SystemLanguage.ChineseSimplified, "Y 位置" },
                    { SystemLanguage.ChineseTraditional, "Y 位置" },
                }
            },
            {
                "kkv.nervousbpm", new()
                {
                    { SystemLanguage.English, "Kaminoko-chan is nervous if current BPM exceeds" },
                    { SystemLanguage.German, "Kaminoko-chan wird nervös, wenn dieses BPM übersteigt" },
                    { SystemLanguage.Korean, "카미노코짱이 힘들어하는 체감 BPM 값" },
                    { SystemLanguage.ChineseSimplified, "当前BPM超过此值时Kaminoko-chan会紧张" },
                    { SystemLanguage.ChineseTraditional, "當前BPM超過此值時Kaminoko-chan會緊張" },
                }
            },
            {
                "kkv.fliphorizontal", new()
                {
                    { SystemLanguage.English, "Flip Horizontal" },
                    { SystemLanguage.German, "Horizontal spiegeln" },
                    { SystemLanguage.Korean, "수평 반전" },
                    { SystemLanguage.ChineseSimplified, "水平翻转" },
                    { SystemLanguage.ChineseTraditional, "水平翻轉" },
                }
            },
            {
                "kkv.pressakey", new()
                {
                    { SystemLanguage.English, "Press a key" },
                    { SystemLanguage.German, "Drücken Sie eine Taste" },
                    { SystemLanguage.Korean, "키를 누르세요" },
                    { SystemLanguage.ChineseSimplified, "请按一个键" },
                    { SystemLanguage.ChineseTraditional, "請按一個鍵" },
                }
            },
            {
                "kkv.settingslabel", new()
                {
                    { SystemLanguage.English, "Key Viewer Settings" },
                    { SystemLanguage.German, "Tastenanzeige-Einstellungen" },
                    { SystemLanguage.Korean, "키뷰어 설정" },
                    { SystemLanguage.ChineseSimplified, "按键显示设置" },
                    { SystemLanguage.ChineseTraditional, "按鍵顯示設定" },
                }
            },
            {
                "kkv.hidelegs", new()
                {
                    { SystemLanguage.English, "Hide Legs" },
                    { SystemLanguage.German, "Beine ausblenden" },
                    { SystemLanguage.Korean, "다리 숨기기" },
                    { SystemLanguage.ChineseSimplified, "隐藏腿" },
                    { SystemLanguage.ChineseTraditional, "隱藏腿" },
                }
            },
            {
                "kkv.hidefeetkeyboard", new()
                {
                    { SystemLanguage.English, "Hide Feet Keyboard" },
                    { SystemLanguage.German, "Fußtastatur ausblenden" },
                    { SystemLanguage.Korean, "발 키보드 숨기기" },
                    { SystemLanguage.ChineseSimplified, "隐藏脚键键盘" },
                    { SystemLanguage.ChineseTraditional, "隱藏腳鍵鍵盤" },
                }
            },
            {
                "kkv.toprow", new()
                {
                    { SystemLanguage.English, "Top Row" },
                    { SystemLanguage.German, "Obere Reihe" },
                    { SystemLanguage.Korean, "상단 줄" },
                    { SystemLanguage.ChineseSimplified, "上排" },
                    { SystemLanguage.ChineseTraditional, "上排" },
                }
            },
            {
                "kkv.bottomrow", new()
                {
                    { SystemLanguage.English, "Bottom Row" },
                    { SystemLanguage.German, "Untere Reihe" },
                    { SystemLanguage.Korean, "하단 줄" },
                    { SystemLanguage.ChineseSimplified, "下排" },
                    { SystemLanguage.ChineseTraditional, "下排" },
                }
            },
            {
                "kkv.feetkeyboard", new()
                {
                    { SystemLanguage.English, "Feet Keyboard" },
                    { SystemLanguage.German, "Fußtastatur" },
                    { SystemLanguage.Korean, "발 키보드" },
                    { SystemLanguage.ChineseSimplified, "脚键键盘" },
                    { SystemLanguage.ChineseTraditional, "腳鍵鍵盤" },
                }
            }
        };
        public float Size = 1;
        public float LocationX = 0;
        public float LocationY = 1;
        public float NervousBPM = 300f;
        public bool FlipHorizontal = false;
        public bool HideFeet = false;
        public bool HideFeetKeyboard = false;
        public bool ShareJipperResourcePack = true;

        [JsonIgnore]
        public bool KeyCodeJipperResourcePack = false;

        public KeyCode[] KeyCodes = new KeyCode[]
        {
            KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.F,
            KeyCode.J, KeyCode.K, KeyCode.L, KeyCode.Semicolon,
            KeyCode.Z, KeyCode.X, KeyCode.C, KeyCode.V,
            KeyCode.N, KeyCode.M, KeyCode.Comma, KeyCode.Period
        };

        public KeyCode[] FKeyCodes = new KeyCode[]
        {
            KeyCode.F2, KeyCode.F3, KeyCode.F7, KeyCode.F8
        };

        public string GetLocalized(string key)
        {
            if (Localization.TryGetValue(key, out var langDict) &&
                langDict.TryGetValue(RDString.language, out var localizedText))
            {
                return localizedText;
            }

            return langDict?.TryGetValue(SystemLanguage.English, out var fallback) == true ? fallback : key;
        }

#if !BEPINEX
        public override void Save(UnityModManager.ModEntry modEntry)
        {
            try
            {
                var filepath = GetPath(modEntry);
                var settings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented
                };
                var json = JsonConvert.SerializeObject(this, settings);
                File.WriteAllText(filepath, json);
            }
            catch (Exception e)
            {
                Main.Logger?.Log($"[Setting.Save] Exception: {e}");
            }
        }

        public override string GetPath(UnityModManager.ModEntry modEntry)
        {
            return Path.Combine(modEntry.Path, GetType().Name + ".json");
        }

        public static Setting Load(UnityModManager.ModEntry modEntry)
        {
            var filepath = Path.Combine(modEntry.Path, typeof(Setting).Name + ".json");

            if (!File.Exists(filepath))
            {
                return new Setting();
            }

            try
            {
                var settings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    ObjectCreationHandling = ObjectCreationHandling.Replace
                };

                var json = File.ReadAllText(filepath);
                var setting = JsonConvert.DeserializeObject<Setting>(json, settings) ?? new Setting();

                // Optional external call
                //JipperResourcePackAPI.CheckJipperResourcePack(); // Remove or replace if needed

                return setting;
            }
            catch (Exception e)
            {
                Main.Logger?.Log($"[Setting.Load] Failed to load settings: {e}");
                return new Setting();
            }
        }
#endif
        //public void ShareJipperKeyCode(bool enable)
        //{
        //    if (enable)
        //    {
        //        KeyCodes = JipperResourcePackAPI.GetKey16(); // External call
        //        KeyCodeJipperResourcePack = true;
        //    }
        //    else
        //    {
        //        var keyCodes = new KeyCode[16];
        //        Array.Copy(KeyCodes, keyCodes, 16);
        //        KeyCodes = keyCodes;
        //        KeyCodeJipperResourcePack = false;
        //    }
        //}
    }
}