using System;

namespace KaminokoKeyViewer
{
    internal static class VkNames
    {
        private static readonly string[] Names = new string[256]
        {
            "None", "LButton", "RButton", "Cancel", "MButton", "XButton1", "XButton2", "LButton, XButton2",
            "Back", "Tab", "LineFeed", "LButton, LineFeed", "Clear", "Return", "RButton, Clear", "RButton, Return",
            "ShiftKey", "ControlKey", "Menu", "Pause", "Capital", "KanaMode", "RButton, Capital", "JunjaMode",
            "FinalMode", "HanjaMode", "RButton, FinalMode", "Escape", "IMEConvert", "IMENonconvert", "IMEAceept", "IMEModeChange",
            "Space", "PageUp", "Next", "End", "Home", "Left", "Up", "Right",
            "Down", "Select", "Print", "Execute", "PrintScreen", "Insert", "Delete", "Help",
            "D0", "D1", "D2", "D3", "D4", "D5", "D6", "D7",
            "D8", "D9", "RButton, D8", "RButton, D9", "MButton, D8", "MButton, D9", "XButton2, D8", "XButton2, D9",
            "64", "A", "B", "C", "D", "E", "F", "G",
            "H", "I", "J", "K", "L", "M", "N", "O",
            "P", "Q", "R", "S", "T", "U", "V", "W",
            "X", "Y", "Z", "LWin", "RWin", "Apps", "RButton, RWin", "Sleep",
            "NumPad0", "NumPad1", "NumPad2", "NumPad3", "NumPad4", "NumPad5", "NumPad6", "NumPad7",
            "NumPad8", "NumPad9", "Multiply", "Add", "Separator", "Subtract", "Decimal", "Divide",
            "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8",
            "F9", "F10", "F11", "F12", "F13", "F14", "F15", "F16",
            "F17", "F18", "F19", "F20", "F21", "F22", "F23", "F24",
            "Back, F17", "Back, F18", "Back, F19", "Back, F20", "Back, F21", "Back, F22", "Back, F23", "Back, F24",
            "NumLock", "Scroll", "RButton, NumLock", "RButton, Scroll", "MButton, NumLock", "MButton, Scroll", "XButton2, NumLock", "XButton2, Scroll",
            "Back, NumLock", "Back, Scroll", "LineFeed, NumLock", "LineFeed, Scroll", "Clear, NumLock", "Clear, Scroll", "RButton, Clear, NumLock", "RButton, Clear, Scroll",
            "LShiftKey", "RShiftKey", "LControlKey", "RControlKey", "LMenu", "RMenu", "BrowserBack", "BrowserForward",
            "BrowserRefresh", "BrowserStop", "BrowserSearch", "BrowserFavorites", "BrowserHome", "VolumeMute", "VolumeDown", "VolumeUp",
            "MediaNextTrack", "MediaPreviousTrack", "MediaStop", "MediaPlayPause", "LaunchMail", "SelectMedia", "LaunchApplication1", "LaunchApplication2",
            "Back, MediaNextTrack", "Back, MediaPreviousTrack", "Oem1", "Oemplus", "Oemcomma", "OemMinus", "OemPeriod", "OemQuestion",
            "Oemtilde", "LButton, Oemtilde", "RButton, Oemtilde", "Cancel, Oemtilde", "MButton, Oemtilde", "XButton1, Oemtilde", "XButton2, Oemtilde", "LButton, XButton2, Oemtilde",
            "Back, Oemtilde", "Tab, Oemtilde", "LineFeed, Oemtilde", "LButton, LineFeed, Oemtilde", "Clear, Oemtilde", "Return, Oemtilde", "RButton, Clear, Oemtilde", "RButton, Return, Oemtilde",
            "ShiftKey, Oemtilde", "ControlKey, Oemtilde", "Menu, Oemtilde", "Pause, Oemtilde", "Capital, Oemtilde", "KanaMode, Oemtilde", "RButton, Capital, Oemtilde", "JunjaMode, Oemtilde",
            "FinalMode, Oemtilde", "HanjaMode, Oemtilde", "RButton, FinalMode, Oemtilde", "OemOpenBrackets", "Oem5", "Oem6", "Oem7", "Oem8",
            "Space, Oemtilde", "PageUp, Oemtilde", "OemBackslash", "LButton, OemBackslash", "Home, Oemtilde", "ProcessKey", "MButton, OemBackslash", "Packet",
            "Down, Oemtilde", "Select, Oemtilde", "Back, OemBackslash", "Tab, OemBackslash", "PrintScreen, Oemtilde", "Back, ProcessKey", "Clear, OemBackslash", "Back, Packet",
            "D0, Oemtilde", "D1, Oemtilde", "ShiftKey, OemBackslash", "ControlKey, OemBackslash", "D4, Oemtilde", "ShiftKey, ProcessKey", "Attn", "Crsel",
            "Exsel", "EraseEof", "Play", "Zoom", "NoName", "Pa1", "OemClear", "LButton, OemClear",
        };

        public static string Get(int vk) => Names[vk & 0xFF];
    }
}
