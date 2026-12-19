using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Rapoznovanie_peshehoda
{
    public partial class MainForm : Form
    {
        // Компоненты
        private TabControl _tabControl;

        // Вкладка обучения
        private TextBox _trainImagesPath;
        private TextBox _trainAnnotationsPath;
        private TextBox _modelOutputPath;
        private Button _btnBrowseTrainImages;
        private Button _btnBrowseTrainAnnotations;
        private Button _btnBrowseModelOutput;
        private Button _btnTrain;
        private ProgressBar _trainProgress;
        private RichTextBox _trainLog;

        // Вкладка детектирования
        private TextBox _detectImagesPath;
        private TextBox _detectModelPath;
        private TextBox _detectOutputPath;
        private Button _btnBrowseDetectImages;
        private Button _btnBrowseDetectModel;
        private Button _btnBrowseDetectOutput;
        private Button _btnDetect;
        private ProgressBar _detectProgress;
        private RichTextBox _detectLog;

        // Вкладка оценки
        private TextBox _evalDetectionsPath;
        private TextBox _evalGroundtruthPath;
        private Button _btnBrowseDetections;
        private Button _btnBrowseGroundtruth;
        private Button _btnEvaluate;
        private Label _lblPrecision;
        private Label _lblRecall;
        private Label _lblF1;

        // Вкладка GUI детектора
        private PictureBox _pictureBox;
        private Button _btnLoadImage;
        private Button _btnLoadModelGui;
        private Button _btnDetectGui;
        private Label _lblThresholdGui;
        private TrackBar _trackThreshold;
        private Label _lblThresholdValue;
        private OpenFileDialog _openImageDialog;
        private OpenFileDialog _openModelDialog;
        private Bitmap _currentImage;
        private SvmClassifier _classifier;

        // Параметры детектирования
        private float detectionThreshold = -0.2f;
        private const int NmsSuppressRadius = 40; // 50% патча = 80/2

        public MainForm()
        {
            InitializeComponent();
            InitializeDialogs();
        }

        private void InitializeComponent()
        {
            this.Text = "Pedestrian Detector v1.0";
            this.Size = new Size(920, 720);
            this.StartPosition = FormStartPosition.CenterScreen;

            _tabControl = new TabControl { Dock = DockStyle.Fill };

            // Вкладка ОБУЧЕНИЕ
            var trainTab = new TabPage("Обучение");

            var lblTrainImages = new Label { Text = "Папка с изображениями:", Location = new Point(20, 22), Size = new Size(200, 25) };
            _trainImagesPath = new TextBox { Location = new Point(225, 20), Size = new Size(390, 25) };
            _btnBrowseTrainImages = new Button { Text = "Обзор", Location = new Point(625, 20), Size = new Size(80, 25) };
            _btnBrowseTrainImages.Click += (s, e) => SelectFolder(_trainImagesPath);

            var lblTrainAnnotations = new Label { Text = "Файл аннотаций:", Location = new Point(20, 57), Size = new Size(200, 25) };
            _trainAnnotationsPath = new TextBox { Location = new Point(225, 55), Size = new Size(390, 25) };
            _btnBrowseTrainAnnotations = new Button { Text = "Обзор", Location = new Point(625, 55), Size = new Size(80, 25) };
            _btnBrowseTrainAnnotations.Click += (s, e) => SelectFile(_trainAnnotationsPath, "txt|*.txt;*.idl");

            var lblModelOutput = new Label { Text = "Сохранить модель:", Location = new Point(20, 92), Size = new Size(200, 25) };
            _modelOutputPath = new TextBox { Text = "model.bin", Location = new Point(225, 90), Size = new Size(390, 25) };
            _btnBrowseModelOutput = new Button { Text = "Обзор", Location = new Point(625, 90), Size = new Size(80, 25) };
            _btnBrowseModelOutput.Click += (s, e) => SaveFile(_modelOutputPath, "bin|*.bin");

            _btnTrain = new Button
            {
                Text = "▶  Начать обучение",
                Location = new Point(225, 130),
                Size = new Size(160, 35),
                BackColor = Color.FromArgb(144, 238, 144),
                FlatStyle = FlatStyle.Flat
            };
            _btnTrain.Click += BtnTrain_Click;

            _trainProgress = new ProgressBar
            {
                Location = new Point(20, 178),
                Size = new Size(840, 18),
                Style = ProgressBarStyle.Marquee,
                Visible = false
            };

            _trainLog = new RichTextBox
            {
                Location = new Point(20, 205),
                Size = new Size(840, 420),
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.LightGreen
            };

            trainTab.Controls.AddRange(new Control[]
            {
                lblTrainImages, _trainImagesPath, _btnBrowseTrainImages,
                lblTrainAnnotations, _trainAnnotationsPath, _btnBrowseTrainAnnotations,
                lblModelOutput, _modelOutputPath, _btnBrowseModelOutput,
                _btnTrain, _trainProgress, _trainLog
            });

            // Вкладка ДЕТЕКТИРОВАНИЕ (пакетное)
            var detectTab = new TabPage("Детектирование");

            var lblDetectImages = new Label { Text = "Папка с изображениями:", Location = new Point(20, 22), Size = new Size(200, 25) };
            _detectImagesPath = new TextBox { Location = new Point(225, 20), Size = new Size(390, 25) };
            _btnBrowseDetectImages = new Button { Text = "Обзор", Location = new Point(625, 20), Size = new Size(80, 25) };
            _btnBrowseDetectImages.Click += (s, e) => SelectFolder(_detectImagesPath);

            var lblDetectModel = new Label { Text = "Файл модели:", Location = new Point(20, 57), Size = new Size(200, 25) };
            _detectModelPath = new TextBox { Location = new Point(225, 55), Size = new Size(390, 25) };
            _btnBrowseDetectModel = new Button { Text = "Обзор", Location = new Point(625, 55), Size = new Size(80, 25) };
            _btnBrowseDetectModel.Click += (s, e) => SelectFile(_detectModelPath, "bin|*.bin");

            var lblDetectOutput = new Label { Text = "Файл результатов:", Location = new Point(20, 92), Size = new Size(200, 25) };
            _detectOutputPath = new TextBox { Text = "detections.txt", Location = new Point(225, 90), Size = new Size(390, 25) };
            _btnBrowseDetectOutput = new Button { Text = "Обзор", Location = new Point(625, 90), Size = new Size(80, 25) };
            _btnBrowseDetectOutput.Click += (s, e) => SaveFile(_detectOutputPath, "txt|*.txt");

            var lblThreshDet = new Label { Text = "Порог score:", Location = new Point(20, 132), Size = new Size(100, 25) };
            var txtThreshDet = new TextBox { Text = detectionThreshold.ToString("F2"), Location = new Point(125, 130), Size = new Size(80, 25) };
            txtThreshDet.TextChanged += (s, e) =>
            {
                if (float.TryParse(txtThreshDet.Text, out float v))
                    detectionThreshold = v;
            };

            _btnDetect = new Button
            {
                Text = "▶  Детектировать папку",
                Location = new Point(225, 128),
                Size = new Size(185, 35),
                BackColor = Color.FromArgb(173, 216, 230),
                FlatStyle = FlatStyle.Flat
            };
            _btnDetect.Click += BtnDetect_Click;

            _detectProgress = new ProgressBar
            {
                Location = new Point(20, 175),
                Size = new Size(840, 18),
                Style = ProgressBarStyle.Marquee,
                Visible = false
            };

            _detectLog = new RichTextBox
            {
                Location = new Point(20, 202),
                Size = new Size(840, 423),
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Cyan
            };

            detectTab.Controls.AddRange(new Control[]
            {
                lblDetectImages, _detectImagesPath, _btnBrowseDetectImages,
                lblDetectModel, _detectModelPath, _btnBrowseDetectModel,
                lblDetectOutput, _detectOutputPath, _btnBrowseDetectOutput,
                lblThreshDet, txtThreshDet, _btnDetect,
                _detectProgress, _detectLog
            });

            // Вкладка ОЦЕНКА

            var evalTab = new TabPage("Оценка качества");

            var lblDetections = new Label { Text = "Файл детекций:", Location = new Point(20, 22), Size = new Size(200, 25) };
            _evalDetectionsPath = new TextBox { Location = new Point(225, 20), Size = new Size(390, 25) };
            _btnBrowseDetections = new Button { Text = "Обзор", Location = new Point(625, 20), Size = new Size(80, 25) };
            _btnBrowseDetections.Click += (s, e) => SelectFile(_evalDetectionsPath, "txt|*.txt");

            var lblGroundtruth = new Label { Text = "GT аннотации:", Location = new Point(20, 57), Size = new Size(200, 25) };
            _evalGroundtruthPath = new TextBox { Location = new Point(225, 55), Size = new Size(390, 25) };
            _btnBrowseGroundtruth = new Button { Text = "Обзор", Location = new Point(625, 55), Size = new Size(80, 25) };
            _btnBrowseGroundtruth.Click += (s, e) => SelectFile(_evalGroundtruthPath, "txt|*.txt;*.idl");

            _btnEvaluate = new Button
            {
                Text = "📊  Вычислить метрики",
                Location = new Point(225, 95),
                Size = new Size(185, 35),
                BackColor = Color.FromArgb(255, 255, 180),
                FlatStyle = FlatStyle.Flat
            };
            _btnEvaluate.Click += BtnEvaluate_Click;

            // Метрики — крупно
            var metricsPanel = new Panel
            {
                Location = new Point(20, 150),
                Size = new Size(840, 160),
                BorderStyle = BorderStyle.FixedSingle
            };

            _lblPrecision = new Label
            {
                Text = "Precision: —",
                Location = new Point(20, 20),
                Size = new Size(380, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.DodgerBlue
            };
            _lblRecall = new Label
            {
                Text = "Recall: —",
                Location = new Point(20, 65),
                Size = new Size(380, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.MediumSeaGreen
            };
            _lblF1 = new Label
            {
                Text = "F1-score: —",
                Location = new Point(20, 110),
                Size = new Size(380, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Tomato
            };
            metricsPanel.Controls.AddRange(new Control[] { _lblPrecision, _lblRecall, _lblF1 });

            evalTab.Controls.AddRange(new Control[]
            {
                lblDetections, _evalDetectionsPath, _btnBrowseDetections,
                lblGroundtruth, _evalGroundtruthPath, _btnBrowseGroundtruth,
                _btnEvaluate, metricsPanel
            });

            // Вкладка GUI ДЕТЕКТОР (одно изображение)
            var guiTab = new TabPage("Детектор (GUI)");

            _btnLoadImage = new Button { Text = "🖼  Загрузить изображение", Location = new Point(10, 10), Size = new Size(180, 30) };
            _btnLoadImage.Click += BtnLoadImage_Click;

            _btnLoadModelGui = new Button { Text = "📂  Загрузить модель", Location = new Point(200, 10), Size = new Size(150, 30) };
            _btnLoadModelGui.Click += BtnLoadModelGui_Click;

            _btnDetectGui = new Button
            {
                Text = "🔍  Найти пешеходов",
                Location = new Point(360, 10),
                Size = new Size(155, 30),
                Enabled = false,
                BackColor = Color.FromArgb(144, 238, 144),
                FlatStyle = FlatStyle.Flat
            };
            _btnDetectGui.Click += BtnDetectGui_Click;

            // Слайдер порога
            _lblThresholdGui = new Label { Text = "Порог:", Location = new Point(530, 14), Size = new Size(50, 22) };
            _trackThreshold = new TrackBar
            {
                Location = new Point(580, 5),
                Size = new Size(200, 40),
                Minimum = -50,
                Maximum = 50,
                Value = (int)(detectionThreshold * 10),
                TickFrequency = 10,
                SmallChange = 1
            };
            _lblThresholdValue = new Label
            {
                Text = detectionThreshold.ToString("F1"),
                Location = new Point(785, 14),
                Size = new Size(60, 22)
            };
            _trackThreshold.ValueChanged += (s, e) =>
            {
                detectionThreshold = _trackThreshold.Value / 10f;
                _lblThresholdValue.Text = detectionThreshold.ToString("F1");
            };

            _pictureBox = new PictureBox
            {
                Location = new Point(10, 50),
                Size = new Size(878, 575),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(40, 40, 40)
            };

            guiTab.Controls.AddRange(new Control[]
            {
                _btnLoadImage, _btnLoadModelGui, _btnDetectGui,
                _lblThresholdGui, _trackThreshold, _lblThresholdValue,
                _pictureBox
            });

            _tabControl.TabPages.Add(trainTab);
            _tabControl.TabPages.Add(detectTab);
            _tabControl.TabPages.Add(evalTab);
            _tabControl.TabPages.Add(guiTab);
            this.Controls.Add(_tabControl);
        }

        private void InitializeDialogs()
        {
            _openImageDialog = new OpenFileDialog { Filter = "Image files|*.png;*.jpg;*.bmp", Title = "Выберите изображение" };
            _openModelDialog = new OpenFileDialog { Filter = "Model files|*.bin", Title = "Выберите модель" };
        }

        // ОБУЧЕНИЕ
        private async void BtnTrain_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_trainImagesPath.Text) || string.IsNullOrEmpty(_trainAnnotationsPath.Text))
            {
                MessageBox.Show("Укажите папку с изображениями и файл аннотаций.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _btnTrain.Enabled = false;
            _trainProgress.Visible = true;
            _trainLog.Clear();

            await System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    AppendLog(_trainLog, "Загрузка аннотаций...");
                    var data = DataLoader.LoadAnnotations(_trainAnnotationsPath.Text);
                    AppendLog(_trainLog, $"Аннотаций загружено: {data.Count}");

                    var positivePatches = new List<float[]>();
                    var negativePatches = new List<float[]>();
                    var hog = new HogFeatureExtractor(200, 80);
                    var random = new Random(42);

                    AppendLog(_trainLog, "Извлечение HOG-признаков...");

                    foreach (var group in data.GroupBy(x => x.FileName))
                    {
                        string imagePath = Path.Combine(_trainImagesPath.Text, group.Key + ".png");
                        if (!File.Exists(imagePath))
                        {
                            AppendLog(_trainLog, $"  [!] Не найден: {imagePath}");
                            continue;
                        }

                        using var img = new Bitmap(imagePath);
                        int imgWidth = img.Width;

                        // Положительные патчи — все пешеходы
                        foreach (var ann in group)
                        {
                            using var patch = CropImage(img, ann.X0, ann.Y0, 80, 200);
                            positivePatches.Add(hog.Compute(patch));
                        }

                        // Отрицательные патчи — случайные, не пересекающиеся с пешеходами
                        var pedXs = group.Select(a => a.X0).ToList();
                        int negAdded = 0;
                        int attempts = 0;
                        while (negAdded < 30 && attempts < 600)
                        {
                            attempts++;
                            int x = random.Next(0, imgWidth - 80);
                            if (pedXs.Any(px => Math.Abs(px - x) <= NmsSuppressRadius))
                                continue;
                            using var patch = CropImage(img, x, 0, 80, 200);
                            negativePatches.Add(hog.Compute(patch));
                            negAdded++;
                        }
                    }

                    AppendLog(_trainLog, $"Положительных: {positivePatches.Count}  |  Отрицательных: {negativePatches.Count}");
                    AppendLog(_trainLog, "Обучение SVM...");

                    var svm = new SvmClassifier();
                    svm.Train(positivePatches, negativePatches);

                    AppendLog(_trainLog, $"Сохранение → {_modelOutputPath.Text}");
                    svm.Save(_modelOutputPath.Text);
                    AppendLog(_trainLog, "✓ Готово!");
                }
                catch (Exception ex)
                {
                    AppendLog(_trainLog, $"ОШИБКА: {ex.Message}");
                    AppendLog(_trainLog, ex.StackTrace);
                }
            });

            _trainProgress.Visible = false;
            _btnTrain.Enabled = true;
            MessageBox.Show("Обучение завершено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        // ПАКЕТНОЕ ДЕТЕКТИРОВАНИЕ
        private async void BtnDetect_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_detectImagesPath.Text) || string.IsNullOrEmpty(_detectModelPath.Text))
            {
                MessageBox.Show("Укажите папку с изображениями и файл модели.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _btnDetect.Enabled = false;
            _detectProgress.Visible = true;
            _detectLog.Clear();

            await System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    AppendLog(_detectLog, $"Загрузка модели...");
                    var svm = SvmClassifier.Load(_detectModelPath.Text);
                    var hog = new HogFeatureExtractor(200, 80);

                    var imageFiles = Directory.GetFiles(_detectImagesPath.Text, "*.png").OrderBy(f => f).ToArray();
                    AppendLog(_detectLog, $"Изображений: {imageFiles.Length}  |  Порог: {detectionThreshold:F2}");

                    var allDetections = new List<Detection>();

                    foreach (var imagePath in imageFiles)
                    {
                        string fileName = Path.GetFileNameWithoutExtension(imagePath);
                        using var img = new Bitmap(imagePath);
                        int width = img.Width;

                        // Собрать все (x, score)
                        var rawScores = new List<(int x, float score)>();
                        for (int x = 0; x <= width - 80; x += 8)
                        {
                            using var patch = CropImage(img, x, 0, 80, 200);
                            float score = svm.PredictScore(hog.Compute(patch));
                            rawScores.Add((x, score));
                        }

                        // NMS
                        var kept = NmsHelper.Apply(rawScores, detectionThreshold, NmsSuppressRadius);

                        foreach (var (x, score) in kept)
                        {
                            allDetections.Add(new Detection
                            {
                                FileName = fileName,
                                X0 = x,
                                Y0 = 0,
                                X1 = x + 80,
                                Y1 = 200,
                                Score = score
                            });
                        }

                        AppendLog(_detectLog, $"  {fileName}: {kept.Count} пешеходов");
                    }

                    DataLoader.SaveDetections(_detectOutputPath.Text, allDetections);
                    AppendLog(_detectLog, $"✓ Всего обнаружений: {allDetections.Count}  →  {_detectOutputPath.Text}");
                }
                catch (Exception ex)
                {
                    AppendLog(_detectLog, $"ОШИБКА: {ex.Message}");
                    AppendLog(_detectLog, ex.StackTrace);
                }
            });

            _detectProgress.Visible = false;
            _btnDetect.Enabled = true;
            MessageBox.Show("Детектирование завершено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ОЦЕНКА КАЧЕСТВА
        private void BtnEvaluate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_evalDetectionsPath.Text) || string.IsNullOrEmpty(_evalGroundtruthPath.Text))
            {
                MessageBox.Show("Укажите файлы детекций и GT.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var detections = DataLoader.LoadDetections(_evalDetectionsPath.Text);
                var groundtruth = DataLoader.LoadAnnotations(_evalGroundtruthPath.Text);

                var evaluation = new Evaluation();
                var (precision, recall) = evaluation.ComputeMetrics(detections, groundtruth);
                float f1 = (precision + recall) > 0
                    ? 2f * precision * recall / (precision + recall)
                    : 0f;

                _lblPrecision.Text = $"Precision:  {precision:P1}";
                _lblRecall.Text = $"Recall:     {recall:P1}";
                _lblF1.Text = $"F1-score:   {f1:P1}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // GUI ДЕТЕКТОР (одно изображение)

        private void BtnLoadImage_Click(object sender, EventArgs e)
        {
            if (_openImageDialog.ShowDialog() != DialogResult.OK) return;
            _currentImage?.Dispose();
            _currentImage = new Bitmap(_openImageDialog.FileName);
            _pictureBox.Image = new Bitmap(_currentImage);
        }

        private void BtnLoadModelGui_Click(object sender, EventArgs e)
        {
            if (_openModelDialog.ShowDialog() != DialogResult.OK) return;
            try
            {
                _classifier = SvmClassifier.Load(_openModelDialog.FileName);
                _btnDetectGui.Enabled = _currentImage != null;
                MessageBox.Show($"Модель загружена: {Path.GetFileName(_openModelDialog.FileName)}",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDetectGui_Click(object sender, EventArgs e)
        {
            if (_currentImage == null || _classifier == null) return;

            var hog = new HogFeatureExtractor(200, 80);
            int width = _currentImage.Width;

            // 1. Скользящее окно → все (x, score)
            var rawScores = new List<(int x, float score)>();
            for (int x = 0; x <= width - 80; x += 8)
            {
                using var patch = CropImage(_currentImage, x, 0, 80, 200);
                float score = _classifier.PredictScore(hog.Compute(patch));
                rawScores.Add((x, score));
            }

            // 2. NMS — убираем дубли
            var kept = NmsHelper.Apply(rawScores, detectionThreshold, NmsSuppressRadius);

            // 3. Рисуем зелёные рамки
            var resultImage = new Bitmap(_currentImage);
            using (var g = Graphics.FromImage(resultImage))
            using (var pen = new Pen(Color.LimeGreen, 3))
            using (var font = new Font("Segoe UI", 9, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.LimeGreen))
            {
                foreach (var (x, score) in kept)
                {
                    int drawHeight = Math.Min(200, resultImage.Height);
                    g.DrawRectangle(pen, x, 0, 80, drawHeight - 1);
                    g.DrawString($"{score:F2}", font, brush, x + 2, 2);
                }
            }

            _pictureBox.Image?.Dispose();
            _pictureBox.Image = resultImage;

            MessageBox.Show($"Найдено пешеходов: {kept.Count}", "Результат",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Вспомогательные методы

        private Bitmap CropImage(Bitmap source, int x, int y, int width, int height)
        {
            var result = new Bitmap(width, height);
            using var g = Graphics.FromImage(result);
            g.DrawImage(source, 0, 0, new Rectangle(x, y, width, height), GraphicsUnit.Pixel);
            return result;
        }

        private void SelectFolder(TextBox tb)
        {
            using var dlg = new FolderBrowserDialog();
            if (dlg.ShowDialog() == DialogResult.OK) tb.Text = dlg.SelectedPath;
        }

        private void SelectFile(TextBox tb, string filter)
        {
            using var dlg = new OpenFileDialog { Filter = filter };
            if (dlg.ShowDialog() == DialogResult.OK) tb.Text = dlg.FileName;
        }

        private void SaveFile(TextBox tb, string filter)
        {
            using var dlg = new SaveFileDialog { Filter = filter };
            if (dlg.ShowDialog() == DialogResult.OK) tb.Text = dlg.FileName;
        }

        private void AppendLog(RichTextBox log, string message)
        {
            if (log.InvokeRequired)
            {
                log.Invoke(new Action(() => AppendLog(log, message)));
                return;
            }
            log.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            log.ScrollToCaret();
        }
    }
}