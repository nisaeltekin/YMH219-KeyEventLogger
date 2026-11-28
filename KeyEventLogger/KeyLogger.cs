namespace KeyEventLogger
{
    // Kayıt durumunu, kayıtları ve istatistikleri yöneten sınıf
    public class KeyLogger
    {
        private readonly List<KeyRecord> _records = new List<KeyRecord>();
        private readonly Dictionary<string, int> _keyCounts = new Dictionary<string, int>();
        private readonly HashSet<Keys> _pressedKeys = new HashSet<Keys>(); // Şu an basılı olan tuşlar

        public bool IsRecording { get; private set; }       // Kayıt açık mı?
        public bool RecordKeyUp { get; set; }               // KeyUp olayları da kaydedilsin mi?
        public int TotalKeyPresses { get; private set; }    // Toplam tuş basımı
        public bool HasUnsavedChanges { get; private set; } // Kaydedilmemiş kayıt var mı?
        public IReadOnlyList<KeyRecord> Records => _records;

        public void Start()
        {
            _pressedKeys.Clear();
            IsRecording = true;
        }

        public void Stop()
        {
            IsRecording = false;
            _pressedKeys.Clear();
        }

        public void Clear()
        {
            _records.Clear();
            _keyCounts.Clear();
            _pressedKeys.Clear();
            TotalKeyPresses = 0;
            HasUnsavedChanges = false;
        }

        // Pencere odağı kaybedince çağrılır: basılı tuş bilgisi sıfırlanır
        public void ReleaseAllKeys()
        {
            _pressedKeys.Clear();
        }

        // KeyDown olayını işler; kayıt kapalıysa veya tuş basılı tutuluyorsa null döner
        public KeyRecord? RegisterKeyDown(KeyEventArgs e)
        {
            if (!IsRecording)
            {
                return null;
            }

            // Tuş basılı tutulunca Windows KeyDown'ı tekrar tekrar gönderir; tekrarları saymıyoruz
            if (!_pressedKeys.Add(e.KeyCode))
            {
                return null;
            }

            KeyRecord record = new KeyRecord(DateTime.Now, KeyNameHelper.GetDisplayName(e), KeyAction.Down);
            TotalKeyPresses++;
            _keyCounts[record.KeyName] = _keyCounts.GetValueOrDefault(record.KeyName) + 1;
            AddRecord(record);
            return record;
        }

        // KeyUp olayını işler; KeyUp kaydı kapalıysa null döner
        public KeyRecord? RegisterKeyUp(KeyEventArgs e)
        {
            bool wasPressed = _pressedKeys.Remove(e.KeyCode);

            if (!IsRecording || !RecordKeyUp || !wasPressed)
            {
                return null;
            }

            KeyRecord record = new KeyRecord(DateTime.Now, KeyNameHelper.GetDisplayName(e), KeyAction.Up);
            AddRecord(record);
            return record;
        }

        // En sık basılan tuşlar (çoktan aza)
        public List<KeyValuePair<string, int>> GetTopKeys(int count)
        {
            return _keyCounts
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key)
                .Take(count)
                .ToList();
        }

        // Verilen zaman aralığındaki kayıtlar (saniye hassasiyetinde, iki uç dahil)
        public List<KeyRecord> Filter(DateTime from, DateTime to)
        {
            DateTime start = TrimToSeconds(from);
            DateTime end = TrimToSeconds(to).AddSeconds(1);
            return _records.Where(r => r.Time >= start && r.Time < end).ToList();
        }

        public void MarkSaved()
        {
            HasUnsavedChanges = false;
        }

        private void AddRecord(KeyRecord record)
        {
            _records.Add(record);
            HasUnsavedChanges = true;
        }

        private static DateTime TrimToSeconds(DateTime value)
        {
            return new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second);
        }
    }
}