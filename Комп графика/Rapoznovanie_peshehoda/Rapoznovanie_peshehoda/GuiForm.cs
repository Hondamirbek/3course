using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Rapoznovanie_peshehoda
{
    public class GuiForm
    {
        private Form _form;
        private PictureBox _pictureBox;
        private Button _loadImageBtn;
        private Button _loadModelBtn;
        private Button _detectBtn;
        private OpenFileDialog _imageDialog;
        private OpenFileDialog _modelDialog;
        private Label _statusLabel;

        private Bitmap _currentImage;
        private SvmClassifier _classifier;
        private HogFeatureExtractor _hog;

        public void Run()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            _form = new Form
            {
                Text = "Pedestrian Detector",
                Size = new Size(900, 700),
                StartPosition = FormStartPosition.CenterScreen
            };

            _pictureBox = new PictureBox
            {
                Location = new Point(10, 50),
                Size = new Size(860, 500),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            _loadImageBtn = new Button
            {
                Text = "Load Image",
                Location = new Point(10, 10),
                Size = new Size(100, 30)
            };
            _loadImageBtn.Click += LoadImage_Click;

            _loadModelBtn = new Button
            {
                Text = "Load Model",
                Location = new Point(120, 10),
                Size = new Size(100, 30)
            };
            _loadModelBtn.Click += LoadModel_Click;

            _detectBtn = new Button
            {
                Text = "Detect",
                Location = new Point(230, 10),
                Size = new Size(100, 30),
                Enabled = false
            };
            _detectBtn.Click += Detect_Click;

            _statusLabel = new Label
            {
                Text = "Ready",
                Location = new Point(10, 560),
                Size = new Size(860, 30)
            };

            _imageDialog = new OpenFileDialog
            {
                Filter = "Image files|*.png;*.jpg;*.bmp",
                Title = "Select Image"
            };

            _modelDialog = new OpenFileDialog
            {
                Filter = "Model files|*.bin",
                Title = "Select Model"
            };

            _form.Controls.Add(_pictureBox);
            _form.Controls.Add(_loadImageBtn);
            _form.Controls.Add(_loadModelBtn);
            _form.Controls.Add(_detectBtn);
            _form.Controls.Add(_statusLabel);

            _hog = new HogFeatureExtractor(200, 80);

            Application.Run(_form);
        }

        private void LoadImage_Click(object sender, EventArgs e)
        {
            if (_imageDialog.ShowDialog() == DialogResult.OK)
            {
                _currentImage?.Dispose();
                _currentImage = new Bitmap(_imageDialog.FileName);
                _pictureBox.Image = new Bitmap(_currentImage);
                _statusLabel.Text = $"Loaded: {Path.GetFileName(_imageDialog.FileName)}";
            }
        }

        private void LoadModel_Click(object sender, EventArgs e)
        {
            if (_modelDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _classifier = SvmClassifier.Load(_modelDialog.FileName);
                    _detectBtn.Enabled = true;
                    _statusLabel.Text = $"Loaded model: {Path.GetFileName(_modelDialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading model: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Detect_Click(object sender, EventArgs e)
        {
            if (_currentImage == null || _classifier == null) return;

            _statusLabel.Text = "Detecting pedestrians...";
            Application.DoEvents();

            var resultImage = new Bitmap(_currentImage);
            using var g = Graphics.FromImage(resultImage);

            int width = _currentImage.Width;
            var detections = new List<Rectangle>();

            for (int x = 0; x <= width - 80; x += 8)
            {
                var patch = CropImage(_currentImage, x, 0, 80, 200);
                var features = _hog.Compute(patch);
                float score = _classifier.PredictScore(features);

                if (score > 0)
                {
                    detections.Add(new Rectangle(x, 0, 80, 200));
                }
                patch.Dispose();
            }

            // Рисуем зеленые рамки
            using var pen = new Pen(Color.Green, 3);
            foreach (var rect in detections)
            {
                g.DrawRectangle(pen, rect);
            }

            _pictureBox.Image?.Dispose();
            _pictureBox.Image = resultImage;

            _statusLabel.Text = $"Detection completed. Found {detections.Count} pedestrians.";
        }

        private Bitmap CropImage(Bitmap source, int x, int y, int width, int height)
        {
            var result = new Bitmap(width, height);
            using var g = Graphics.FromImage(result);
            g.DrawImage(source, 0, 0, new Rectangle(x, y, width, height), GraphicsUnit.Pixel);
            return result;
        }
    }
}