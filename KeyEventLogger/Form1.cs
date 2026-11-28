namespace KeyEventLogger
{
    public partial class Form1 : Form
    {
        // Renkler
        private static readonly Color HeaderColor = Color.FromArgb(45, 52, 54);
        private static readonly Color BackgroundColor = Color.FromArgb(245, 246, 250);
        private static readonly Color GreenColor = Color.FromArgb(39, 174, 96);
        private static readonly Color RedColor = Color.FromArgb(231, 76, 60);
        private static readonly Color BlueColor = Color.FromArgb(41, 128, 185);
        private static readonly Color GrayColor = Color.FromArgb(127, 140, 141);
        private static readonly Color OrangeColor = Color.FromArgb(230, 126, 34);

        private readonly KeyLogger _logger = new KeyLogger();
        private bool _isFiltered; // Ekranda filtrelenmiş liste mi gösteriliyor?

        // Üst bölüm
        private readonly Panel pnlHeader = new Panel();
        private readonly Label lblTitle = new Label();
        private readonly Label lblSubtitle = new Label();
        private readonly Label lblDot = new Label();
        private readonly Label lblState = new Label();
        private readonly Label lblFocus = new Label();
        private readonly System.Windows.Forms.Timer blinkTimer = new System.Windows.Forms.Timer();

        // Düğmeler
        private readonly FlowLayoutPanel pnlButtons = new FlowLayoutPanel();
        private readonly Button btnStart = new Button();
        private readonly Button btnStop = new Button();
        private readonly Button btnClear = new Button();
        private readonly Button btnSave = new Button();
        private readonly CheckBox chkKeyUp = new CheckBox();

        // Kayıt listesi
        private readonly Panel pnlCenter = new Panel();
        private readonly ListBox lstLog = new ListBox();

        // Sağ bölüm: istatistik ve filtre
        private readonly Panel pnlRight = new Panel();
        private readonly GroupBox grpStats = new GroupBox();
        private readonly Label lblTotal = new Label();
        private readonly Label lblTopTitle = new Label();
        private readonly ListBox lstTopKeys = new ListBox();
        private readonly GroupBox grpFilter = new GroupBox();
        private readonly DateTimePicker dtpFrom = new DateTimePicker();
        private readonly DateTimePicker dtpTo = new DateTimePicker();
        private readonly Button btnFilter = new Button();
        private readonly Button btnShowAll = new Button();
        private readonly Label lblFilterInfo = new Label();

        // Alt durum çubuğu
        private readonly StatusStrip statusStrip = new StatusStrip();
        private readonly ToolStripStatusLabel lblStatus = new ToolStripStatusLabel();

        public Form1()
        {
            InitializeComponent();
            SetupForm();
            CreateHeader();
            CreateButtons();
            CreateLogList();
            CreateRightPanel();
            CreateStatusBar();

            // Yerleşim sırası önemli: önce ortadaki liste, en son kenarlar eklenir
            Controls.Add(pnlCenter);
            Controls.Add(pnlRight);
            Controls.Add(pnlButtons);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip);

            ConnectEvents();
            UpdateUi();
            UpdateStatistics();
        }

        // ---------------- ARAYÜZÜN OLUŞTURULMASI ----------------

        private void SetupForm()
        {
            Font = new Font("Segoe UI", 10); // Önce yazı tipi, sonra boyut (boyut kaymasın)
            Text = "Key Event Logger - Eğitsel Tuş Olayı Kaydedici";
            ClientSize = new Size(960, 620);
            MinimumSize = new Size(900, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BackgroundColor;
            KeyPreview = true; // Tuş olaylarını önce form yakalasın
        }

        private void CreateHeader()
        {
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.BackColor = HeaderColor;

            lblTitle.Text = "Key Event Logger";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI Semibold", 18);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(18, 6);

            lblSubtitle.Text = "Eğitsel amaçlıdır - yalnızca bu pencere aktifken tuş olaylarını yakalar";
            lblSubtitle.ForeColor = Color.Silver;
            lblSubtitle.Font = new Font("Segoe UI", 9);
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(22, 44);

            lblDot.Text = "●";
            lblDot.Font = new Font("Segoe UI", 20);
            lblDot.AutoSize = true;
            lblDot.Location = new Point(560, 12);

            lblState.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblState.AutoSize = true;
            lblState.Location = new Point(595, 13);

            lblFocus.Font = new Font("Segoe UI", 9);
            lblFocus.AutoSize = true;
            lblFocus.Location = new Point(597, 42);

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblDot);
            pnlHeader.Controls.Add(lblState);
            pnlHeader.Controls.Add(lblFocus);

            blinkTimer.Interval = 500; // Kayıt sırasında kırmızı nokta yanıp söner
        }

        private void CreateButtons()
        {
            pnlButtons.Dock = DockStyle.Top;
            pnlButtons.Height = 64;
            pnlButtons.Padding = new Padding(12, 12, 12, 0);

            StyleButton(btnStart, "Başlat", GreenColor);
            StyleButton(btnStop, "Durdur", RedColor);
            StyleButton(btnClear, "Temizle", GrayColor);
            StyleButton(btnSave, "Kaydet (.txt)", BlueColor);
            btnSave.Width = 170;

            chkKeyUp.Text = "KeyUp (bırakma) olaylarını da kaydet";
            chkKeyUp.AutoSize = true;
            chkKeyUp.Margin = new Padding(16, 11, 0, 0);
            chkKeyUp.TabStop = false;

            pnlButtons.Controls.Add(btnStart);
            pnlButtons.Controls.Add(btnStop);
            pnlButtons.Controls.Add(btnClear);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(chkKeyUp);
        }

        private static void StyleButton(Button button, string text, Color color)
        {
            button.Text = text;
            button.Size = new Size(140, 40);
            button.Margin = new Padding(0, 0, 10, 0);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.Tag = color; // Asıl rengi saklıyoruz (pasif olunca griye dönüp geri gelebilsin)
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 10);
            button.Cursor = Cursors.Hand;
            button.TabStop = false;
        }

        private void CreateLogList()
        {
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Padding = new Padding(12, 8, 6, 12);

            lstLog.Dock = DockStyle.Fill;
            lstLog.Font = new Font("Consolas", 11);
            lstLog.IntegralHeight = false;
            lstLog.HorizontalScrollbar = true;
            lstLog.SelectionMode = SelectionMode.None;
            lstLog.BorderStyle = BorderStyle.FixedSingle;
            lstLog.TabStop = false;

            pnlCenter.Controls.Add(lstLog);
        }

        private void CreateRightPanel()
        {
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Width = 300;
            pnlRight.Padding = new Padding(6, 8, 12, 12);

            // İstatistik kutusu
            grpStats.Text = "İstatistik";
            grpStats.Bounds = new Rectangle(6, 4, 280, 205);

            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTotal.Location = new Point(12, 26);

            lblTopTitle.Text = "En sık kullanılan 5 tuş:";
            lblTopTitle.AutoSize = true;
            lblTopTitle.Location = new Point(12, 54);

            lstTopKeys.Bounds = new Rectangle(12, 78, 255, 115);
            lstTopKeys.Font = new Font("Consolas", 10);
            lstTopKeys.SelectionMode = SelectionMode.None;
            lstTopKeys.TabStop = false;

            grpStats.Controls.Add(lblTotal);
            grpStats.Controls.Add(lblTopTitle);
            grpStats.Controls.Add(lstTopKeys);

            // Filtre kutusu
            grpFilter.Text = "Zaman Aralığına Göre Filtre";
            grpFilter.Bounds = new Rectangle(6, 216, 280, 230);

            Label lblFrom = new Label { Text = "Başlangıç:", AutoSize = true, Location = new Point(12, 26) };
            Label lblTo = new Label { Text = "Bitiş:", AutoSize = true, Location = new Point(12, 80) };

            SetupDatePicker(dtpFrom, new Point(12, 46));
            SetupDatePicker(dtpTo, new Point(12, 100));

            StyleButton(btnFilter, "Filtrele", BlueColor);
            btnFilter.Bounds = new Rectangle(12, 140, 122, 36);
            StyleButton(btnShowAll, "Tümünü Göster", GrayColor);
            btnShowAll.Bounds = new Rectangle(145, 140, 122, 36);

            lblFilterInfo.AutoSize = false;
            lblFilterInfo.Bounds = new Rectangle(12, 184, 255, 40);
            lblFilterInfo.ForeColor = GrayColor;
            lblFilterInfo.Font = new Font("Segoe UI", 9);

            grpFilter.Controls.Add(lblFrom);
            grpFilter.Controls.Add(dtpFrom);
            grpFilter.Controls.Add(lblTo);
            grpFilter.Controls.Add(dtpTo);
            grpFilter.Controls.Add(btnFilter);
            grpFilter.Controls.Add(btnShowAll);
            grpFilter.Controls.Add(lblFilterInfo);

            pnlRight.Controls.Add(grpStats);
            pnlRight.Controls.Add(grpFilter);
        }

        private static void SetupDatePicker(DateTimePicker picker, Point location)
        {
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "dd.MM.yyyy  HH:mm:ss";
            picker.ShowUpDown = true;
            picker.Bounds = new Rectangle(location, new Size(255, 28));
        }

        private void CreateStatusBar()
        {
            lblStatus.Text = "Hazır. Kayda başlamak için Başlat düğmesine bas.";
            statusStrip.Items.Add(lblStatus);
            statusStrip.SizingGrip = false;
        }

        // ---------------- OLAYLAR ----------------

        private void ConnectEvents()
        {
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            Activated += (s, e) => UpdateFocusLabel(true);
            Deactivate += Form1_Deactivate;
            FormClosing += Form1_FormClosing;

            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
            btnClear.Click += BtnClear_Click;
            btnSave.Click += BtnSave_Click;
            btnFilter.Click += BtnFilter_Click;
            btnShowAll.Click += (s, e) => ShowAllRecords();
            chkKeyUp.CheckedChanged += (s, e) => _logger.RecordKeyUp = chkKeyUp.Checked;
            blinkTimer.Tick += (s, e) => lblDot.Visible = !lblDot.Visible;
        }

        // KeyDown: bir tuşa basıldığında çalışır (KeyPreview sayesinde hangi kontrol seçili olursa olsun)
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!_logger.IsRecording)
            {
                return;
            }

            // Kayıt sırasında tuşlar düğmelere gitmesin (örneğin SPACE seçili düğmeye basmasın).
            // Alt+F4 ile pencere yine de kapatılabilsin.
            if (!(e.Alt && e.KeyCode == Keys.F4))
            {
                e.SuppressKeyPress = true;
            }

            KeyRecord? record = _logger.RegisterKeyDown(e);
            if (record != null)
            {
                AddRecordToList(record);
                UpdateStatistics();
            }
        }

        // KeyUp: tuş bırakıldığında çalışır
        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            KeyRecord? record = _logger.RegisterKeyUp(e);
            if (record != null)
            {
                AddRecordToList(record);
            }

            if (_logger.IsRecording)
            {
                e.Handled = true;
            }
        }

        // Tab ve ok tuşları normalde kontroller arasında gezinmek için kullanılır ve KeyDown'a ulaşmaz.
        // Kayıt sırasında bunların da kaydedilebilmesi için gezinmeyi kapatıyoruz.
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (_logger.IsRecording)
            {
                return false;
            }
            return base.ProcessDialogKey(keyData);
        }

        private void Form1_Deactivate(object? sender, EventArgs e)
        {
            _logger.ReleaseAllKeys();
            UpdateFocusLabel(false);
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            if (_isFiltered)
            {
                ShowAllRecords(); // Yeni kayıtlar tam listeye eklensin
            }

            _logger.Start();
            ActiveControl = null;
            UpdateUi();
            SetStatus("Kayıt başladı. Bu pencere aktifken bastığın tuşlar listeye eklenecek.");
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            _logger.Stop();
            ResetFilterDates();
            UpdateUi();
            SetStatus($"Kayıt durduruldu. Toplam {_logger.Records.Count} kayıt var.");
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            if (_logger.HasUnsavedChanges)
            {
                DialogResult answer = MessageBox.Show(
                    "Kaydedilmemiş kayıtlar silinecek. Devam etmek istiyor musun?",
                    "Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes)
                {
                    return;
                }
            }

            _logger.Clear();
            lstLog.Items.Clear();
            _isFiltered = false;
            lblFilterInfo.Text = "";
            UpdateStatistics();
            UpdateUi();
            SetStatus("Ekrandaki kayıtlar temizlendi.");
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Kayıtları Kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"tus_kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                List<KeyRecord> visibleRecords = lstLog.Items.Cast<KeyRecord>().ToList();
                LogFileWriter.Save(dialog.FileName, visibleRecords);

                if (!_isFiltered)
                {
                    _logger.MarkSaved();
                }

                SetStatus($"{visibleRecords.Count} kayıt kaydedildi: {dialog.FileName}");
                MessageBox.Show("Kayıtlar başarıyla kaydedildi.", "Kaydedildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFilter_Click(object? sender, EventArgs e)
        {
            if (dtpFrom.Value > dtpTo.Value)
            {
                MessageBox.Show("Başlangıç zamanı bitiş zamanından sonra olamaz.", "Geçersiz aralık",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<KeyRecord> filtered = _logger.Filter(dtpFrom.Value, dtpTo.Value);
            FillLogList(filtered);
            _isFiltered = true;
            lblFilterInfo.Text = $"{filtered.Count} / {_logger.Records.Count} kayıt gösteriliyor.";
            UpdateUi();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_logger.HasUnsavedChanges)
            {
                DialogResult answer = MessageBox.Show(
                    "Kaydedilmemiş kayıtlar var. Yine de çıkmak istiyor musun?",
                    "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }

        // ---------------- YARDIMCI METOTLAR ----------------

        private void AddRecordToList(KeyRecord record)
        {
            lstLog.Items.Add(record);
            lstLog.TopIndex = lstLog.Items.Count - 1; // Listeyi en alta kaydır
            UpdateUi();
        }

        private void FillLogList(IEnumerable<KeyRecord> records)
        {
            lstLog.BeginUpdate();
            lstLog.Items.Clear();
            foreach (KeyRecord record in records)
            {
                lstLog.Items.Add(record);
            }
            lstLog.EndUpdate();
        }

        private void ShowAllRecords()
        {
            FillLogList(_logger.Records);
            _isFiltered = false;
            lblFilterInfo.Text = "";
            if (lstLog.Items.Count > 0)
            {
                lstLog.TopIndex = lstLog.Items.Count - 1;
            }
            UpdateUi();
        }

        // Filtre tarihlerini ilk ve son kaydın zamanına ayarlar
        private void ResetFilterDates()
        {
            if (_logger.Records.Count == 0)
            {
                return;
            }

            dtpFrom.Value = _logger.Records[0].Time;
            dtpTo.Value = _logger.Records[^1].Time;
        }

        private void UpdateStatistics()
        {
            lblTotal.Text = $"Toplam tuş basımı: {_logger.TotalKeyPresses}";

            lstTopKeys.BeginUpdate();
            lstTopKeys.Items.Clear();
            int rank = 1;
            foreach (KeyValuePair<string, int> pair in _logger.GetTopKeys(5))
            {
                lstTopKeys.Items.Add($"{rank}. {pair.Key,-14} {pair.Value,4}");
                rank++;
            }
            lstTopKeys.EndUpdate();
        }

        // Düğmelerin aktif/pasif durumu ve kayıt göstergesi
        private void UpdateUi()
        {
            bool recording = _logger.IsRecording;
            bool hasRecords = _logger.Records.Count > 0;

            btnStart.Enabled = !recording;
            btnStop.Enabled = recording;
            btnClear.Enabled = !recording && hasRecords;
            btnSave.Enabled = !recording && lstLog.Items.Count > 0;
            chkKeyUp.Enabled = !recording;
            grpFilter.Enabled = !recording && hasRecords;
            btnShowAll.Enabled = _isFiltered;

            // Pasif düğmeler gri görünsün, aktif olanlar kendi renginde
            foreach (Button button in new[] { btnStart, btnStop, btnClear, btnSave, btnFilter, btnShowAll })
            {
                bool active = button.Enabled && button.Parent!.Enabled;
                button.BackColor = active ? (Color)button.Tag! : Color.FromArgb(205, 210, 214);
            }

            if (recording)
            {
                lblDot.ForeColor = RedColor;
                lblState.ForeColor = RedColor;
                lblState.Text = "KAYIT YAPILIYOR";
                blinkTimer.Start();
            }
            else
            {
                blinkTimer.Stop();
                lblDot.Visible = true;
                lblDot.ForeColor = GrayColor;
                lblState.ForeColor = Color.Gainsboro;
                lblState.Text = "KAYIT DURDURULDU";
            }
        }

        private void UpdateFocusLabel(bool active)
        {
            if (active)
            {
                lblFocus.Text = "Pencere aktif - tuşlar yakalanabilir";
                lblFocus.ForeColor = Color.FromArgb(130, 220, 160);
            }
            else
            {
                lblFocus.Text = "Pencere aktif değil - tuşlar YAKALANMIYOR";
                lblFocus.ForeColor = OrangeColor;
            }
        }

        private void SetStatus(string text)
        {
            lblStatus.Text = text;
        }
    }
}