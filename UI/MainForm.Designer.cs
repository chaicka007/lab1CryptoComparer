namespace CryptoComparer.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpFile = new GroupBox();
            txtFilePath = new TextBox();
            btnBrowse = new Button();
            lblFileSize = new Label();
            btnRun = new Button();
            btnCancel = new Button();
            btnExport = new Button();
            progressBar = new ProgressBar();
            lblProgress = new Label();
            tabControl = new TabControl();
            tabTable = new TabPage();
            dgvResults = new DataGridView();
            tabChart = new TabPage();
            pnlChart = new Panel();
            grpFile.SuspendLayout();
            tabControl.SuspendLayout();
            tabTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            tabChart.SuspendLayout();
            SuspendLayout();
            // 
            // grpFile
            // 
            grpFile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpFile.Controls.Add(txtFilePath);
            grpFile.Controls.Add(btnBrowse);
            grpFile.Controls.Add(lblFileSize);
            grpFile.Location = new Point(12, 559);
            grpFile.Name = "grpFile";
            grpFile.Size = new Size(829, 61);
            grpFile.TabIndex = 0;
            grpFile.TabStop = false;
            grpFile.Text = "Файл для тестирования";
            // 
            // txtFilePath
            // 
            txtFilePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFilePath.Location = new Point(12, 26);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(659, 23);
            txtFilePath.TabIndex = 0;
            // 
            // btnBrowse
            // 
            btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowse.Location = new Point(677, 11);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(146, 40);
            btnBrowse.TabIndex = 1;
            btnBrowse.Text = "Обзор…";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += BtnBrowse_Click;
            // 
            // lblFileSize
            // 
            lblFileSize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFileSize.AutoSize = true;
            lblFileSize.ForeColor = Color.Gray;
            lblFileSize.Location = new Point(769, 29);
            lblFileSize.Name = "lblFileSize";
            lblFileSize.Size = new Size(0, 15);
            lblFileSize.TabIndex = 2;
            // 
            // btnRun
            // 
            btnRun.Enabled = false;
            btnRun.Location = new Point(862, 627);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(160, 34);
            btnRun.TabIndex = 1;
            btnRun.Text = "▶  Запустить тест";
            btnRun.UseVisualStyleBackColor = true;
            btnRun.Click += BtnRun_Click;
            // 
            // btnCancel
            // 
            btnCancel.Enabled = false;
            btnCancel.Location = new Point(862, 587);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(160, 34);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "⏹  Остановить";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // btnExport
            // 
            btnExport.Enabled = false;
            btnExport.Location = new Point(862, 547);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(160, 34);
            btnExport.TabIndex = 3;
            btnExport.Text = "💾  Экспорт CSV";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += BtnExport_Click;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(12, 641);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(844, 20);
            progressBar.TabIndex = 4;
            // 
            // lblProgress
            // 
            lblProgress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProgress.AutoSize = true;
            lblProgress.Location = new Point(12, 623);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(132, 15);
            lblProgress.TabIndex = 5;
            lblProgress.Text = "Готов к тестированию.";
            // 
            // tabControl
            // 
            tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl.Controls.Add(tabTable);
            tabControl.Controls.Add(tabChart);
            tabControl.Location = new Point(12, 12);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1010, 529);
            tabControl.TabIndex = 6;
            // 
            // tabTable
            // 
            tabTable.Controls.Add(dgvResults);
            tabTable.Location = new Point(4, 24);
            tabTable.Name = "tabTable";
            tabTable.Size = new Size(1002, 501);
            tabTable.TabIndex = 0;
            tabTable.Text = "Таблица результатов";
            tabTable.UseVisualStyleBackColor = true;
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.BackgroundColor = SystemColors.Window;
            dgvResults.BorderStyle = BorderStyle.None;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Dock = DockStyle.Fill;
            dgvResults.Location = new Point(0, 0);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.Size = new Size(1002, 501);
            dgvResults.TabIndex = 0;
            // 
            // tabChart
            // 
            tabChart.Controls.Add(pnlChart);
            tabChart.Location = new Point(4, 24);
            tabChart.Name = "tabChart";
            tabChart.Size = new Size(1002, 501);
            tabChart.TabIndex = 1;
            tabChart.Text = "Диаграмма (время, мс)";
            tabChart.UseVisualStyleBackColor = true;
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.White;
            pnlChart.Dock = DockStyle.Fill;
            pnlChart.Location = new Point(0, 0);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(1002, 501);
            pnlChart.TabIndex = 0;
            pnlChart.Paint += PnlChart_Paint;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 682);
            Controls.Add(grpFile);
            Controls.Add(btnRun);
            Controls.Add(btnCancel);
            Controls.Add(btnExport);
            Controls.Add(progressBar);
            Controls.Add(lblProgress);
            Controls.Add(tabControl);
            MinimumSize = new Size(900, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сравнение алгоритмов шифрования";
            Load += MainForm_Load;
            grpFile.ResumeLayout(false);
            grpFile.PerformLayout();
            tabControl.ResumeLayout(false);
            tabTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            tabChart.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpFile;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblFileSize;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabTable;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.TabPage tabChart;
        private System.Windows.Forms.Panel pnlChart;
    }
}
