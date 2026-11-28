using System.Text;

namespace KeyEventLogger
{
    // Kayıtları .txt dosyasına yazan sınıf
    public static class LogFileWriter
    {
        // Hata olursa (dosya kilitli, izin yok vb.) istisna fırlatır; Form bunu yakalayıp kullanıcıya gösterir
        public static void Save(string path, IReadOnlyCollection<KeyRecord> records)
        {
            using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);

            writer.WriteLine("KEY EVENT LOGGER - TUŞ KAYITLARI");
            writer.WriteLine($"Dosya oluşturma zamanı: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine($"Kayıt sayısı: {records.Count}");
            writer.WriteLine(new string('-', 60));

            foreach (KeyRecord record in records)
            {
                writer.WriteLine(record.ToString());
            }

            // Kaydedilen satırlara göre istatistik
            List<KeyRecord> presses = records.Where(r => r.Action == KeyAction.Down).ToList();

            writer.WriteLine(new string('-', 60));
            writer.WriteLine($"Toplam tuş basımı: {presses.Count}");
            writer.WriteLine("En sık kullanılan tuşlar:");

            var topKeys = presses
                .GroupBy(r => r.KeyName)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .Take(5);

            foreach (var group in topKeys)
            {
                writer.WriteLine($"  {group.Key}: {group.Count()}");
            }
        }
    }
}