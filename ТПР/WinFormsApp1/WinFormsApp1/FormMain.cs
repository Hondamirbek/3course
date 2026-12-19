
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FormMain : Form
    {
        private string _goal = "";
        private List<string> _alts = new List<string>();
        private List<Criterion> _criteria = new List<Criterion>();
        private double[] _wTop;

        private TabControl _tabs;
        private TabPage _tabSetup, _tabCriteria, _tabMatrices, _tabResults;
        private PictureBox _pbDiagram;

        private TextBox _txtGoal;
        private TextBox[] _txtAlts = new TextBox[3];

        private TextBox[] _txtCrit = new TextBox[3];
        private CheckBox[] _chkCrit = new CheckBox[3];
        private Panel[] _subPanels = new Panel[3];
        private TextBox[,] _txtSubs = new TextBox[3, 3];
        private CheckBox[,] _chkSubs = new CheckBox[3, 3];
        private TreeView _treeHierarchy;

        private Panel _matPanel;
        private Dictionary<string, double[,]> _storedMatrices = new Dictionary<string, double[,]>();
        private RichTextBox _rtbResults;

        public FormMain()
        {
            InitializeComponent();
            Text = "Метод Анализа Иерархий (МАИ)";
            Width = 720;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);
            MinimumSize = new Size(680, 560);
            BuildTabs();
        }

        private void BuildTabs()
        {
            _tabs = new TabControl { Dock = DockStyle.Fill };
            Controls.Add(_tabs);

            _tabSetup = new TabPage("1. Цель и альтернативы");
            _tabCriteria = new TabPage("2. Критерии");
            _tabMatrices = new TabPage("3. Матрицы сравнений");
            _tabResults = new TabPage("4. Результаты");

            _tabs.TabPages.AddRange(new[] { _tabSetup, _tabCriteria, _tabMatrices, _tabResults });

            BuildSetupTab();
            BuildCriteriaTab();
            BuildMatricesTab();
            BuildResultsTab();
        }

        private void BuildSetupTab()
        {
            var p = new Panel { Dock = DockStyle.Fill };
            _tabSetup.Controls.Add(p);

            int y = 16;
            AddLabel(p, "Цель выбора:", 16, y); y += 24;

            _txtGoal = new TextBox { Left = 16, Top = y, Width = 640, Font = new Font("Segoe UI", 10f) };
            p.Controls.Add(_txtGoal);
            y += 40;

            AddLabel(p, "Альтернативы (минимум 2, максимум 3):", 16, y); y += 26;

            string[] hints = { "Альтернатива 1 (обязательно):", "Альтернатива 2 (обязательно):", "Альтернатива 3 (необязательно):" };
            for (int i = 0; i < 3; i++)
            {
                AddLabel(p, hints[i], 16, y);
                _txtAlts[i] = new TextBox { Left = 260, Top = y - 2, Width = 400 };
                p.Controls.Add(_txtAlts[i]);
                y += 34;
            }
            y += 16;

            var btn = MakeButton("Далее →", 520, y, true);
            btn.Click += (s, e) =>
            {
                _goal = _txtGoal.Text.Trim();
                _alts.Clear();
                for (int i = 0; i < 3; i++)
                {
                    var t = _txtAlts[i].Text.Trim();
                    if (!string.IsNullOrEmpty(t)) _alts.Add(t);
                }
                if (string.IsNullOrEmpty(_goal)) { Warn("Введите цель выбора."); return; }
                if (_alts.Count < 2) { Warn("Введите минимум 2 альтернативы."); return; }
                _tabs.SelectedTab = _tabCriteria;
            };
            p.Controls.Add(btn);
        }

        private void BuildCriteriaTab()
        {
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 380
            };
            _tabCriteria.Controls.Add(split);

            var pLeft = new Panel { Dock = DockStyle.Fill };
            split.Panel1.Controls.Add(pLeft);

            int y = 12;
            AddLabel(pLeft, "Критерии первого уровня (2–3):", 12, y); y += 28;

            string[] critHints = { "Критерий 1:", "Критерий 2:", "Критерий 3 (необязательно):" };

            for (int ci = 0; ci < 3; ci++)
            {
                AddLabel(pLeft, critHints[ci], 12, y);
                _txtCrit[ci] = new TextBox { Left = 170, Top = y - 2, Width = 190 };
                pLeft.Controls.Add(_txtCrit[ci]);
                _txtCrit[ci].TextChanged += (s, e) => RefreshTree();

                int ciFix = ci;
                _chkCrit[ci] = new CheckBox { Text = "Разбить на подкритерии", Left = 12, Top = y + 28, Width = 210 };
                pLeft.Controls.Add(_chkCrit[ci]);

                _subPanels[ci] = new Panel
                {
                    Left = 24,
                    Top = y + 56,
                    Width = 340,
                    Height = 0,
                    BackColor = Color.FromArgb(245, 245, 255)
                };
                pLeft.Controls.Add(_subPanels[ci]);

                int sy = 4;
                AddLabel(_subPanels[ci], $"Подкритерии к критерию {ci + 1}:", 4, sy); sy += 24;
                for (int si = 0; si < 3; si++)
                {
                    _chkSubs[ci, si] = new CheckBox { Text = $"Подкритерий {si + 1}:", Left = 4, Top = sy, Width = 140 };
                    _txtSubs[ci, si] = new TextBox { Left = 148, Top = sy - 2, Width = 180, Enabled = false };
                    int cii = ci, sii = si;
                    _chkSubs[ci, si].CheckedChanged += (s, e) =>
                    {
                        _txtSubs[cii, sii].Enabled = _chkSubs[cii, sii].Checked;
                        RefreshTree();
                    };
                    _txtSubs[ci, si].TextChanged += (s, e) => RefreshTree();
                    _subPanels[ci].Controls.Add(_chkSubs[ci, si]);
                    _subPanels[ci].Controls.Add(_txtSubs[ci, si]);
                    sy += 30;
                }
                int subHFix = sy + 6;

                _chkCrit[ci].CheckedChanged += (s, e) =>
                {
                    _subPanels[ciFix].Height = _chkCrit[ciFix].Checked ? subHFix : 0;
                    RefreshTree();
                    pLeft.Refresh();
                };

                y += 56 + subHFix + 10;
            }

            var btnBack = MakeButton("← Назад", 12, y + 10, false);
            btnBack.Click += (s, e) => _tabs.SelectedTab = _tabSetup;
            pLeft.Controls.Add(btnBack);

            var btnNext = MakeButton("Далее →", 200, y + 10, true);
            btnNext.Click += BtnCriteriaNext_Click;
            pLeft.Controls.Add(btnNext);

            var pRight = new Panel { Dock = DockStyle.Fill };
            split.Panel2.Controls.Add(pRight);
            AddLabel(pRight, "Дерево иерархии:", 8, 8);

            _treeHierarchy = new TreeView
            {
                Left = 8,
                Top = 30,
                Width = 270,
                Height = 460,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9f)
            };
            pRight.Controls.Add(_treeHierarchy);
        }

        private void BtnCriteriaNext_Click(object sender, EventArgs e)
        {
            _criteria.Clear();
            for (int ci = 0; ci < 3; ci++)
            {
                var name = _txtCrit[ci].Text.Trim();
                if (string.IsNullOrEmpty(name)) continue;
                var crit = new Criterion { Name = name };
                if (_chkCrit[ci].Checked)
                {
                    for (int si = 0; si < 3; si++)
                    {
                        if (_chkSubs[ci, si].Checked)
                        {
                            var sn = _txtSubs[ci, si].Text.Trim();
                            if (!string.IsNullOrEmpty(sn)) crit.SubCriteria.Add(sn);
                        }
                    }
                }
                _criteria.Add(crit);
            }
            if (_criteria.Count < 2) { Warn("Введите минимум 2 критерия с названиями."); return; }
            RefreshTree();
            BuildMatricesUI();
            _tabs.SelectedTab = _tabMatrices;
        }

        private void RefreshTree()
        {
            if (_treeHierarchy == null) return;
            _treeHierarchy.Nodes.Clear();
            var root = _treeHierarchy.Nodes.Add("Цель: " + (_goal.Length > 0 ? _goal : "(не задана)"));
            root.NodeFont = new Font("Segoe UI", 9f, FontStyle.Bold);

            for (int ci = 0; ci < 3; ci++)
            {
                var name = _txtCrit[ci]?.Text.Trim();
                if (string.IsNullOrEmpty(name)) continue;
                var critNode = root.Nodes.Add("[К] " + name);

                bool hasSubs = _chkCrit[ci].Checked;
                bool addedSub = false;
                if (hasSubs)
                {
                    for (int si = 0; si < 3; si++)
                    {
                        if (_chkSubs[ci, si] != null && _chkSubs[ci, si].Checked)
                        {
                            var sn = _txtSubs[ci, si].Text.Trim();
                            var subNode = critNode.Nodes.Add("[П] " + (sn.Length > 0 ? sn : $"Подкритерий {si + 1}"));
                            foreach (var a in _alts) subNode.Nodes.Add("[А] " + a);
                            addedSub = true;
                        }
                    }
                }
                if (!hasSubs || !addedSub)
                    foreach (var a in _alts) critNode.Nodes.Add("[А] " + a);
            }
            _treeHierarchy.ExpandAll();
        }

        private void BuildMatricesTab()
        {
            var outer = new Panel { Dock = DockStyle.Fill };
            _tabMatrices.Controls.Add(outer);

            var btnBar = new Panel { Dock = DockStyle.Bottom, Height = 46 };
            outer.Controls.Add(btnBar);

            var btnBack = MakeButton("← Назад", 8, 7, false);
            btnBack.Click += (s, e) => _tabs.SelectedTab = _tabCriteria;
            btnBar.Controls.Add(btnBack);

            var btnCalc = MakeButton("Рассчитать →", 310, 7, true);
            btnCalc.Click += BtnCalculate_Click;
            btnBar.Controls.Add(btnCalc);

            _matPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            outer.Controls.Add(_matPanel);
        }

        private void BuildMatricesUI()
        {
            _matPanel.Controls.Clear();
            _storedMatrices.Clear();

            int y = 8;

            void AddRow(string title, string[] items, string key)
            {
                var lbl = new Label
                {
                    Text = title,
                    Left = 8,
                    Top = y,
                    Width = 470,
                    Height = 22,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
                };
                _matPanel.Controls.Add(lbl);

                var status = new Label
                {
                    Text = "[ не заполнена ]",
                    Left = 8,
                    Top = y + 22,
                    Width = 400,
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 8.5f)
                };
                _matPanel.Controls.Add(status);

                var btn = new Button
                {
                    Text = "Заполнить",
                    Left = 490,
                    Top = y + 14,
                    Width = 120,
                    Height = 30,
                    FlatStyle = FlatStyle.Flat
                };
                btn.FlatAppearance.BorderColor = Color.SteelBlue;
                btn.ForeColor = Color.SteelBlue;
                _matPanel.Controls.Add(btn);

                string keyCopy = key;
                string[] itemsCopy = items;
                string titleCopy = title;
                Label statusRef = status;
                Button btnRef = btn;

                btn.Click += (s, e) =>
                {
                    var frm = new FormMatrix(titleCopy, itemsCopy);
                    if (frm.ShowDialog(this) == DialogResult.OK)
                    {
                        _storedMatrices[keyCopy] = frm.Matrix;
                        var w = AHPEngine.ComputeWeights(frm.Matrix, itemsCopy.Length);
                        var (cr, _, _) = AHPEngine.CheckConsistency(frm.Matrix, itemsCopy.Length, w);
                        statusRef.Text = $"✓ Заполнена  |  ОС = {cr:F3}";
                        statusRef.ForeColor = cr <= 0.10 ? Color.DarkGreen : Color.Crimson;
                        btnRef.Text = "Изменить";
                    }
                };

                y += 58;
            }

            AddRow("Веса критериев первого уровня", _criteria.ConvertAll(c => c.Name).ToArray(), "top");

            for (int ci = 0; ci < _criteria.Count; ci++)
            {
                var crit = _criteria[ci];
                if (crit.HasSubs && crit.SubCriteria.Count >= 2)
                    AddRow($"Подкритерии «{crit.Name}»", crit.SubCriteria.ToArray(), $"sub_{ci}");
            }

            for (int ci = 0; ci < _criteria.Count; ci++)
            {
                var crit = _criteria[ci];
                if (crit.HasSubs && crit.SubCriteria.Count > 0)
                {
                    for (int si = 0; si < crit.SubCriteria.Count; si++)
                        AddRow($"Альтернативы по «{crit.SubCriteria[si]}»", _alts.ToArray(), $"alt_{ci}_{si}");
                }
                else
                {
                    AddRow($"Альтернативы по «{crit.Name}»", _alts.ToArray(), $"alt_{ci}");
                }
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            var required = new List<string> { "top" };
            for (int ci = 0; ci < _criteria.Count; ci++)
            {
                var crit = _criteria[ci];
                if (crit.HasSubs && crit.SubCriteria.Count >= 2) required.Add($"sub_{ci}");
                if (crit.HasSubs && crit.SubCriteria.Count > 0)
                    for (int si = 0; si < crit.SubCriteria.Count; si++) required.Add($"alt_{ci}_{si}");
                else
                    required.Add($"alt_{ci}");
            }
            foreach (var k in required)
            {
                if (!_storedMatrices.ContainsKey(k))
                { Warn("Заполните все матрицы перед расчётом."); return; }
            }
            Calculate();
            _tabs.SelectedTab = _tabResults;
        }

        private void Calculate()
        {
            int na = _alts.Count;
            int nc = _criteria.Count;
            _wTop = AHPEngine.ComputeWeights(_storedMatrices["top"], nc);

            double[] scores = new double[na];

            for (int ci = 0; ci < nc; ci++)
            {
                var crit = _criteria[ci];
                double critW = _wTop[ci];

                if (crit.HasSubs && crit.SubCriteria.Count > 0)
                {
                    int ns = crit.SubCriteria.Count;
                    double[] subW;
                    if (ns >= 2 && _storedMatrices.ContainsKey($"sub_{ci}"))
                        subW = AHPEngine.ComputeWeights(_storedMatrices[$"sub_{ci}"], ns);
                    else
                    { subW = new double[ns]; if (ns == 1) subW[0] = 1.0; }

                    for (int si = 0; si < ns; si++)
                    {
                        var altW = AHPEngine.ComputeWeights(_storedMatrices[$"alt_{ci}_{si}"], na);
                        for (int ai = 0; ai < na; ai++)
                            scores[ai] += critW * subW[si] * altW[ai];
                    }
                }
                else
                {
                    var altW = AHPEngine.ComputeWeights(_storedMatrices[$"alt_{ci}"], na);
                    for (int ai = 0; ai < na; ai++)
                        scores[ai] += critW * altW[ai];
                }
            }

            ShowResults(scores);
        }

        private void BuildResultsTab()
        {
            // Делаем вкладку прокручиваемой, так как контента будет много
            _tabResults.AutoScroll = true;

            // 1. Текстовый результат (сверху)
            _rtbResults = new RichTextBox
            {
                Left = 10,
                Top = 10,
                Width = 680,
                Height = 200, // Высота 200 под текст
                ReadOnly = true,
                Font = new Font("Consolas", 10f),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // 2. Графический рисунок (под текстом)
            _pbDiagram = new PictureBox
            {
                Left = 10,
                Top = 220,
                Width = 800,
                Height = 450, // Высота под схему
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            _tabResults.Controls.Add(_rtbResults);
            _tabResults.Controls.Add(_pbDiagram);
        }

        private void ShowResults(double[] scores)
        {
            // --- ЧАСТЬ 1: ТЕКСТОВЫЙ РЕЗУЛЬТАТ ---
            _rtbResults.Clear();
            AppendBold(_rtbResults, "ИТОГОВЫЙ РЕЙТИНГ:\n");
            for (int i = 0; i < _alts.Count; i++)
            {
                _rtbResults.AppendText($"{i + 1}. {_alts[i],-15} : {scores[i]:F4} ({scores[i] * 100:F1}%)\n");
            }

            // --- ЧАСТЬ 2: РИСОВАНИЕ СХЕМЫ (Рис. 11) ---
            Bitmap bmp = new Bitmap(_pbDiagram.Width, _pbDiagram.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Font font = new Font("Arial", 8);
                Pen pen = new Pen(Color.Black, 1);
                Brush brushText = Brushes.Black;

                // Координаты
                int centerX = _pbDiagram.Width / 2;

                // 1. Рисуем ЦЕЛЬ (самый верх)
                Rectangle goalRect = new Rectangle(centerX - 75, 10, 150, 40);
                g.DrawRectangle(pen, goalRect);
                g.DrawString("Выбор:\n" + _goal, font, brushText, goalRect, new StringFormat { Alignment = StringAlignment.Center });

                // 2. Рисуем КРИТЕРИИ (L1)
                int critY = 90;
                int critWidth = 140;
                int totalWidth = _criteria.Count * 200;
                int startX = centerX - totalWidth / 2;

                for (int i = 0; i < _criteria.Count; i++)
                {
                    Rectangle cRect = new Rectangle(startX + (i * 200), critY, critWidth, 40);
                    g.DrawRectangle(pen, cRect);
                    g.DrawString($"{_criteria[i].Name}\n({_wTop[i]:F2})", font, brushText, cRect, new StringFormat { Alignment = StringAlignment.Center });

                    // Линия от цели к критерию
                    g.DrawLine(pen, centerX, 50, cRect.X + critWidth / 2, critY);
                }

                // 3. Рисуем ИТОГОВЫЕ РАСЧЕТЫ (Нижние рамки с формулами)
                int resY = 250;
                int resWidth = 240;
                int resStartX = centerX - (_alts.Count * 260) / 2;

                for (int ai = 0; ai < _alts.Count; ai++)
                {
                    // Собираем формулу как в методичке: 0.17 * 0.129 + ...
                    string formula = "";
                    for (int ci = 0; ci < _criteria.Count; ci++)
                    {
                        double altValUnderCrit = 0;
                        if (_criteria[ci].HasSubs)
                        {
                            double[] sW = AHPEngine.ComputeWeights(_storedMatrices[$"sub_{ci}"], _criteria[ci].SubCriteria.Count);
                            for (int si = 0; si < sW.Length; si++)
                            {
                                double[] aW = AHPEngine.ComputeWeights(_storedMatrices[$"alt_{ci}_{si}"], _alts.Count);
                                altValUnderCrit += sW[si] * aW[ai];
                            }
                        }
                        else
                        {
                            double[] aW = AHPEngine.ComputeWeights(_storedMatrices[$"alt_{ci}"], _alts.Count);
                            altValUnderCrit = aW[ai];
                        }
                        formula += $"{_wTop[ci]:F2} * {altValUnderCrit:F3}";
                        if (ci < _criteria.Count - 1) formula += " + ";
                    }

                    Rectangle rRect = new Rectangle(resStartX + (ai * 260), resY, resWidth, 50);
                    g.DrawRectangle(pen, rRect);
                    g.DrawString($"{formula} = {scores[ai]:F4}\n{_alts[ai]}", font, Brushes.DarkBlue, rRect, new StringFormat { Alignment = StringAlignment.Center });

                    // Пунктирные линии к результатам
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    for (int ci = 0; ci < _criteria.Count; ci++)
                        g.DrawLine(pen, startX + (ci * 200) + critWidth / 2, critY + 40, rRect.X + resWidth / 2, resY);
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
                }
            }
            _pbDiagram.Image = bmp;
        }

        private void AppendBold(RichTextBox rtb, string text)
        {
            rtb.SelectionFont = new Font("Consolas", 10f, FontStyle.Bold);
            rtb.AppendText(text);
            rtb.SelectionFont = new Font("Consolas", 10f);
        }

        private Label AddLabel(Control parent, string text, int x, int y)
        {
            var lbl = new Label { Text = text, Left = x, Top = y, AutoSize = true };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private Button MakeButton(string text, int x, int y, bool primary)
        {
            var btn = new Button
            {
                Text = text,
                Left = x,
                Top = y,
                Width = 160,
                Height = 32,
                FlatStyle = FlatStyle.Flat
            };
            if (primary)
            {
                btn.BackColor = Color.SteelBlue;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Color.SteelBlue;
            }
            else
            {
                btn.FlatAppearance.BorderColor = Color.Gray;
            }
            return btn;
        }

        private void Warn(string msg) =>
            MessageBox.Show(msg, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}