
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FormMatrix : Form
    {
        private string[] _items;
        private int _n;
        private DataGridView _grid;
        private Label _lblConsistency;
        private Button _btnOk;
        private Button _btnCancel;
        public double[,] Matrix { get; private set; }

        public FormMatrix(string title, string[] items)
        {
            _items = items;
            _n = items.Length;
            Text = "Матрица парных сравнений: " + title;
            Width = Math.Max(500, 120 + _n * 90);
            Height = 420;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            BuildUI();
            FillDefaults();
        }

        private void BuildUI()
        {
            var info = new Label
            {
                Text = "Шкала: 1=равны, 3=слабое превосходство, 5=существенное, 7=значительное, 9=абсолютное.\r\n" +
                       "Вводите значения только в белые ячейки. Обратные значения рассчитываются автоматически.",
                Left = 10,
                Top = 8,
                Width = Width - 30,
                Height = 40,
                Font = new Font("Segoe UI", 8.5f)
            };

            _grid = new DataGridView
            {
                Left = 10,
                Top = 55,
                Width = Width - 30,
                Height = 240,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersWidth = 100,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 30,
                Font = new Font("Segoe UI", 9f),
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                MultiSelect = false
            };

            for (int j = 0; j < _n; j++)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    HeaderText = _items[j],
                    Width = 80,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                };
                _grid.Columns.Add(col);
            }
            for (int i = 0; i < _n; i++)
            {
                _grid.Rows.Add();
                _grid.Rows[i].HeaderCell.Value = _items[i];
            }

            _grid.CellEndEdit += OnCellEdit;
            _grid.CellBeginEdit += (s, e) =>
            {
                int i = e.RowIndex, j = e.ColumnIndex;
                if (i == j || i > j) e.Cancel = true;
            };

            _lblConsistency = new Label
            {
                Left = 10,
                Top = 305,
                Width = Width - 30,
                Height = 22,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Text = "Заполните матрицу"
            };

            _btnOk = new Button
            {
                Text = "Принять",
                Left = Width - 210,
                Top = 335,
                Width = 90,
                Height = 32,
                DialogResult = DialogResult.None
            };
            _btnOk.Click += BtnOk_Click;

            _btnCancel = new Button
            {
                Text = "Отмена",
                Left = Width - 110,
                Top = 335,
                Width = 90,
                Height = 32,
                DialogResult = DialogResult.Cancel
            };

            Controls.AddRange(new Control[] { info, _grid, _lblConsistency, _btnOk, _btnCancel });
        }

        private void FillDefaults()
        {
            for (int i = 0; i < _n; i++)
                for (int j = 0; j < _n; j++)
                    _grid.Rows[i].Cells[j].Value = i == j ? "1" : (i < j ? "1" : "");

            StyleCells();
            UpdateConsistency();
        }

        private void StyleCells()
        {
            for (int i = 0; i < _n; i++)
                for (int j = 0; j < _n; j++)
                {
                    var cell = _grid.Rows[i].Cells[j];
                    if (i == j)
                    {
                        cell.Style.BackColor = Color.LightGray;
                        cell.ReadOnly = true;
                    }
                    else if (i > j)
                    {
                        cell.Style.BackColor = Color.FromArgb(220, 230, 241);
                        cell.Style.ForeColor = Color.DimGray;
                        cell.ReadOnly = true;
                    }
                    else
                    {
                        cell.Style.BackColor = Color.White;
                    }
                }
        }

        private void OnCellEdit(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex, j = e.ColumnIndex;
            if (i < 0 || j < 0 || i >= j) return;

            var raw = _grid.Rows[i].Cells[j].Value?.ToString() ?? "1";
            if (!TryParseValue(raw, out double val) || val <= 0)
            {
                _grid.Rows[i].Cells[j].Value = "1";
                val = 1;
            }

            // показываем обратное значение красиво: если val=3, пишем "0.333"
            double inv = 1.0 / val;
            _grid.Rows[j].Cells[i].Value = inv.ToString("F3");
            UpdateConsistency();
        }

        private bool TryParseValue(string s, out double val)
        {
            val = 1;
            if (string.IsNullOrWhiteSpace(s)) return false;
            s = s.Trim().Replace(',', '.');

            // поддержка формата "1/3", "1/5" и т.д.
            if (s.Contains('/'))
            {
                var parts = s.Split('/');
                if (parts.Length == 2 &&
                    double.TryParse(parts[0].Trim(), System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double num) &&
                    double.TryParse(parts[1].Trim(), System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double den) &&
                    den != 0)
                {
                    val = num / den;
                    return true;
                }
                return false;
            }

            return double.TryParse(s, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out val);
        }

        private double[,] ReadMatrix()
        {
            var m = new double[_n, _n];
            for (int i = 0; i < _n; i++)
                for (int j = 0; j < _n; j++)
                {
                    var raw = _grid.Rows[i].Cells[j].Value?.ToString() ?? "1";
                    TryParseValue(raw, out double v);
                    m[i, j] = v <= 0 ? 1 : v;
                }
            return m;
        }

        private void UpdateConsistency()
        {
            if (_n < 2) return;
            var m = ReadMatrix();
            var w = AHPEngine.ComputeWeights(m, _n);
            var (cr, ci, lmax) = AHPEngine.CheckConsistency(m, _n, w);

            if (_n == 2)
            {
                _lblConsistency.Text = "OC: матрица 2x2 всегда согласована [OK]";
                _lblConsistency.ForeColor = Color.DarkGreen;
            }
            else if (cr <= 0.10)
            {
                _lblConsistency.Text = $"OC = {cr:F3}  [OK]  Согласована  (lmax={lmax:F3}, ИС={ci:F3})";
                _lblConsistency.ForeColor = Color.DarkGreen;
            }
            else
            {
                _lblConsistency.Text = $"OC = {cr:F3}  [!]  Несогласована, нужно <= 0.10  (lmax={lmax:F3}, ИС={ci:F3})";
                _lblConsistency.ForeColor = Color.Crimson;
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            _grid.EndEdit();
            var m = ReadMatrix();
            var w = AHPEngine.ComputeWeights(m, _n);
            var (cr, _, _) = AHPEngine.CheckConsistency(m, _n, w);

            if (_n > 2 && cr > 0.10)
            {
                MessageBox.Show(
                    $"Матрица несогласована (ОС = {cr:F3}).\nОтношение согласованности должно быть ≤ 0.10.\nПересмотрите оценки.",
                    "Ошибка согласованности", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Matrix = m;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}