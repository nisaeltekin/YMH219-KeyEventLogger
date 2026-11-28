using System.Globalization;
using System.Runtime.InteropServices;

namespace KeyEventLogger
{
    // Tuş kodlarını okunabilir isimlere çeviren yardımcı sınıf
    public static class KeyNameHelper
    {
        private const uint MapVkToChar = 2;
        private static readonly CultureInfo Turkish = new CultureInfo("tr-TR");

        // Windows'un klavye düzenine göre tuşun karakterini veren fonksiyon
        // (Türkçe klavyedeki Ö, Ç, Ş, Ğ, Ü gibi tuşların adını doğru göstermek için)
        [DllImport("user32.dll", EntryPoint = "MapVirtualKeyW")]
        private static extern uint MapVirtualKey(uint code, uint mapType);

        // Örnek çıktı: "A", "Ctrl + C", "Shift + 1", "Enter"
        public static string GetDisplayName(KeyEventArgs e)
        {
            string keyName = GetKeyName(e.KeyCode);

            if (IsModifier(e.KeyCode))
            {
                return keyName; // Ctrl, Shift, Alt tek başına basıldıysa sadece adı
            }

            List<string> parts = new List<string>();
            if (e.Control) parts.Add("Ctrl");
            if (e.Alt) parts.Add("Alt");
            if (e.Shift) parts.Add("Shift");
            parts.Add(keyName);

            return string.Join(" + ", parts);
        }

        public static bool IsModifier(Keys key)
        {
            return key is Keys.ControlKey or Keys.LControlKey or Keys.RControlKey
                       or Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey
                       or Keys.Menu or Keys.LMenu or Keys.RMenu;
        }

        private static string GetKeyName(Keys key)
        {
            switch (key)
            {
                case >= Keys.D0 and <= Keys.D9:
                    return ((int)(key - Keys.D0)).ToString();
                case >= Keys.NumPad0 and <= Keys.NumPad9:
                    return "Num " + (int)(key - Keys.NumPad0);
                case Keys.ControlKey or Keys.LControlKey or Keys.RControlKey:
                    return "Ctrl";
                case Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey:
                    return "Shift";
                case Keys.Menu or Keys.LMenu or Keys.RMenu:
                    return "Alt";
                case Keys.LWin or Keys.RWin:
                    return "Windows";
                case Keys.Return: return "Enter";
                case Keys.Space: return "Space";
                case Keys.Back: return "Backspace";
                case Keys.Escape: return "Esc";
                case Keys.Capital: return "CapsLock";
                case Keys.Tab: return "Tab";
                case Keys.Delete: return "Delete";
                case Keys.Insert: return "Insert";
                case Keys.Home: return "Home";
                case Keys.End: return "End";
                case Keys.PageUp: return "PageUp";
                case Keys.PageDown: return "PageDown";
                case Keys.Left: return "Sol Ok";
                case Keys.Right: return "Sağ Ok";
                case Keys.Up: return "Yukarı Ok";
                case Keys.Down: return "Aşağı Ok";
                case Keys.Multiply: return "Num *";
                case Keys.Add: return "Num +";
                case Keys.Subtract: return "Num -";
                case Keys.Divide: return "Num /";
                case Keys.Decimal: return "Num ,";
            }

            // Noktalama ve Türkçe harf tuşları (Oem...) için klavyedeki gerçek karakteri bul
            if (key.ToString().StartsWith("Oem"))
            {
                uint value = MapVirtualKey((uint)key, MapVkToChar) & 0xFFFF;
                if (value != 0)
                {
                    return ((char)value).ToString().ToUpper(Turkish);
                }
            }

            return key.ToString(); // Diğer tuşlar: A, B, F1, F2 ...
        }
    }
}