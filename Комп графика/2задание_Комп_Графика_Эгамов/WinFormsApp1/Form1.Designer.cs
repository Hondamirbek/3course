namespace ArrowPathFinder
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox pictureBoxOriginal;
        private System.Windows.Forms.PictureBox pictureBoxResult;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnShowBinary;
        private System.Windows.Forms.Button btnShowLabels;
        private System.Windows.Forms.Label lblOriginal;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Panel panelButtons;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pictureBoxOriginal = new PictureBox();
            pictureBoxResult = new PictureBox();
            btnLoad = new Button();
            btnProcess = new Button();
            btnSave = new Button();
            btnShowBinary = new Button();
            btnShowLabels = new Button();
            lblOriginal = new Label();
            lblResult = new Label();
            panelButtons = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxResult).BeginInit();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBoxOriginal
            // 
            pictureBoxOriginal.BackColor = Color.RosyBrown;
            pictureBoxOriginal.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxOriginal.Location = new Point(6, 70);
            pictureBoxOriginal.Name = "pictureBoxOriginal";
            pictureBoxOriginal.Size = new Size(560, 460);
            pictureBoxOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxOriginal.TabIndex = 2;
            pictureBoxOriginal.TabStop = false;
            // 
            // pictureBoxResult
            // 
            pictureBoxResult.BackColor = Color.RosyBrown;
            pictureBoxResult.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxResult.Location = new Point(578, 70);
            pictureBoxResult.Name = "pictureBoxResult";
            pictureBoxResult.Size = new Size(560, 460);
            pictureBoxResult.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxResult.TabIndex = 4;
            pictureBoxResult.TabStop = false;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.ControlLightLight;
            btnLoad.Location = new Point(6, 8);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(141, 33);
            btnLoad.TabIndex = 0;
            btnLoad.Text = "📂 Загрузить BMP";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnProcess
            // 
            btnProcess.BackColor = Color.Lime;
            btnProcess.Enabled = false;
            btnProcess.Location = new Point(205, 8);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(173, 36);
            btnProcess.TabIndex = 1;
            btnProcess.Text = "▶ Найти путь к кладу";
            btnProcess.UseVisualStyleBackColor = false;
            btnProcess.Click += btnProcess_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.MenuHighlight;
            btnSave.Location = new Point(469, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(169, 33);
            btnSave.TabIndex = 2;
            btnSave.Text = "💾 Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnShowBinary
            // 
            btnShowBinary.BackColor = SystemColors.AppWorkspace;
            btnShowBinary.Location = new Point(738, 10);
            btnShowBinary.Name = "btnShowBinary";
            btnShowBinary.Size = new Size(145, 33);
            btnShowBinary.TabIndex = 3;
            btnShowBinary.Text = "Бинарная маска";
            btnShowBinary.UseVisualStyleBackColor = false;
            btnShowBinary.Click += btnShowBinary_Click;
            // 
            // btnShowLabels
            // 
            btnShowLabels.BackColor = SystemColors.Info;
            btnShowLabels.Location = new Point(950, 8);
            btnShowLabels.Name = "btnShowLabels";
            btnShowLabels.Size = new Size(142, 33);
            btnShowLabels.TabIndex = 4;
            btnShowLabels.Text = "Связные области";
            btnShowLabels.UseVisualStyleBackColor = false;
            btnShowLabels.Click += btnShowLabels_Click;
            // 
            // lblOriginal
            // 
            lblOriginal.AutoSize = true;
            lblOriginal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOriginal.Location = new Point(159, 47);
            lblOriginal.Name = "lblOriginal";
            lblOriginal.Size = new Size(182, 20);
            lblOriginal.TabIndex = 1;
            lblOriginal.Text = "Исходное изображение";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResult.Location = new Point(804, 47);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(79, 20);
            lblResult.TabIndex = 3;
            lblResult.Text = "Результат";
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnLoad);
            panelButtons.Controls.Add(btnProcess);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Controls.Add(btnShowBinary);
            panelButtons.Controls.Add(btnShowLabels);
            panelButtons.Dock = DockStyle.Top;
            panelButtons.Location = new Point(0, 0);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(1155, 44);
            panelButtons.TabIndex = 0;
            // 
            // Form1
            // 
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(1155, 570);
            Controls.Add(panelButtons);
            Controls.Add(lblOriginal);
            Controls.Add(pictureBoxOriginal);
            Controls.Add(lblResult);
            Controls.Add(pictureBoxResult);
            MinimumSize = new Size(900, 600);
            Name = "Form1";
            Text = "Arrow Path Finder — Задание №2";
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxResult).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}