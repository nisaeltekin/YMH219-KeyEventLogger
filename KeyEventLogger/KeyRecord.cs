namespace KeyEventLogger
{
    // Olayın türü: tuşa basıldı mı, bırakıldı mı?
    public enum KeyAction
    {
        Down, // KeyDown - tuşa basıldı
        Up    // KeyUp   - tuş bırakıldı
    }

    // Tek bir tuş olayını (kaydını) temsil eden sınıf
    public class KeyRecord
    {
        public DateTime Time { get; }    // Olayın zamanı
        public string KeyName { get; }   // Tuşun adı (örnek: "A", "Ctrl + C", "Enter")
        public KeyAction Action { get; } // Basıldı / Bırakıldı

        public KeyRecord(DateTime time, string keyName, KeyAction action)
        {
            Time = time;
            KeyName = keyName;
            Action = action;
        }

        public string ActionText => Action == KeyAction.Down ? "Basıldı" : "Bırakıldı";

        // ListBox ve dosyada görünecek satır biçimi
        public override string ToString()
        {
            return $"{Time:dd.MM.yyyy HH:mm:ss.fff}   {ActionText,-9}   {KeyName}";
        }
    }
}