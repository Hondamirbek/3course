using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace ArrowPathFinder
{
    public partial class Form1 : Form
    {
        private Bitmap _originalBitmap;
        private Bitmap _resultBitmap;
        private string _currentFilePath;

        public Form1()
        {
            InitializeComponent();
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Открыть BMP-изображение",
                Filter = "Image files (*.bmp;*.png)|*.bmp;*.png|All files (*.*)|*.*"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            _currentFilePath = dlg.FileName;
            try
            {
                _originalBitmap?.Dispose();
                _originalBitmap = new Bitmap(_currentFilePath);
                _resultBitmap = null;
                pictureBoxOriginal.Image = _originalBitmap;
                pictureBoxResult.Image = null;
                btnProcess.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (_originalBitmap == null) return;

            try
            {
                Application.DoEvents();

                var processor = new ImageProcessor(_originalBitmap);
                _resultBitmap = processor.Process();

                pictureBoxResult.Image = _resultBitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message + "\n" + ex.StackTrace, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_resultBitmap == null) { MessageBox.Show("Сначала выполните обработку."); return; }

            using var dlg = new SaveFileDialog
            {
                Title = "Сохранить результат",
                Filter = "BMP (*.bmp)|*.bmp|PNG (*.png)|*.png",
                FileName = "result"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var fmt = dlg.FilterIndex == 1 ? ImageFormat.Bmp : ImageFormat.Png;
            _resultBitmap.Save(dlg.FileName, fmt);
        }

        private void btnShowBinary_Click(object sender, EventArgs e)
        {
            if (_originalBitmap == null) return;
            var proc = new ImageProcessor(_originalBitmap);
            var bin = proc.GetBinaryBitmap();
            pictureBoxResult.Image = bin;
        }

        private void btnShowLabels_Click(object sender, EventArgs e)
        {
            if (_originalBitmap == null) return;
            var proc = new ImageProcessor(_originalBitmap);
            var lbl = proc.GetLabeledBitmap();
            pictureBoxResult.Image = lbl;
        }

    }
}