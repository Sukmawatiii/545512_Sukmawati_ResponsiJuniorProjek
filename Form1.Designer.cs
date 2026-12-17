namespace responsiJunpro
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblGajiKu = new Label();
            label2 = new Label();
            lblPilihProyek = new Label();
            btnInsert = new Button();
            btnFiturSelesai = new Button();
            lblNamaDev = new Label();
            lblStatus = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btnNamaDev = new Button();
            lblFiturSelesai = new Label();
            lblJumlahBug = new Label();
            btnPilihProyek = new Button();
            btnStatusProyek = new Button();
            button5 = new Button();
            lblKet1 = new Label();
            lblKet2 = new Label();
            btnUpdate = new Button();
            btnDelete = new Button();
            groupBox3 = new GroupBox();
            dataGridView1 = new DataGridView();
            btnLogo = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblGajiKu
            // 
            lblGajiKu.AutoSize = true;
            lblGajiKu.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGajiKu.Location = new Point(360, 22);
            lblGajiKu.Name = "lblGajiKu";
            lblGajiKu.Size = new Size(90, 32);
            lblGajiKu.TabIndex = 0;
            lblGajiKu.Text = "GajiKu";
            lblGajiKu.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(283, 54);
            label2.Name = "label2";
            label2.Size = new Size(249, 20);
            label2.TabIndex = 1;
            label2.Text = "Developer Team Performance Tracker";
            // 
            // lblPilihProyek
            // 
            lblPilihProyek.AutoSize = true;
            lblPilihProyek.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPilihProyek.Location = new Point(6, 49);
            lblPilihProyek.Name = "lblPilihProyek";
            lblPilihProyek.Size = new Size(69, 15);
            lblPilihProyek.TabIndex = 2;
            lblPilihProyek.Text = "Pilih Proyek";
            // 
            // btnInsert
            // 
            btnInsert.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsert.Location = new Point(21, 300);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(153, 32);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnFiturSelesai
            // 
            btnFiturSelesai.Location = new Point(152, 25);
            btnFiturSelesai.Name = "btnFiturSelesai";
            btnFiturSelesai.Size = new Size(69, 23);
            btnFiturSelesai.TabIndex = 5;
            btnFiturSelesai.UseVisualStyleBackColor = true;
            // 
            // lblNamaDev
            // 
            lblNamaDev.AutoSize = true;
            lblNamaDev.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNamaDev.Location = new Point(6, 25);
            lblNamaDev.Name = "lblNamaDev";
            lblNamaDev.Size = new Size(95, 15);
            lblNamaDev.TabIndex = 6;
            lblNamaDev.Text = "Nama Developer";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(6, 73);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(83, 15);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status Kontrak";
            lblStatus.Click += label4_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnStatusProyek);
            groupBox1.Controls.Add(btnPilihProyek);
            groupBox1.Controls.Add(lblNamaDev);
            groupBox1.Controls.Add(lblPilihProyek);
            groupBox1.Controls.Add(lblStatus);
            groupBox1.Controls.Add(btnNamaDev);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(21, 95);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(756, 100);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "DATA DEVELOPER";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblKet2);
            groupBox2.Controls.Add(lblKet1);
            groupBox2.Controls.Add(button5);
            groupBox2.Controls.Add(lblFiturSelesai);
            groupBox2.Controls.Add(lblJumlahBug);
            groupBox2.Controls.Add(btnFiturSelesai);
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(21, 211);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(756, 83);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATA KINERJA";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // btnNamaDev
            // 
            btnNamaDev.Location = new Point(152, 25);
            btnNamaDev.Name = "btnNamaDev";
            btnNamaDev.Size = new Size(233, 23);
            btnNamaDev.TabIndex = 3;
            btnNamaDev.UseVisualStyleBackColor = true;
            // 
            // lblFiturSelesai
            // 
            lblFiturSelesai.AutoSize = true;
            lblFiturSelesai.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFiturSelesai.Location = new Point(6, 25);
            lblFiturSelesai.Name = "lblFiturSelesai";
            lblFiturSelesai.Size = new Size(69, 15);
            lblFiturSelesai.TabIndex = 10;
            lblFiturSelesai.Text = "Fitur Selesai";
            // 
            // lblJumlahBug
            // 
            lblJumlahBug.AutoSize = true;
            lblJumlahBug.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJumlahBug.Location = new Point(6, 49);
            lblJumlahBug.Name = "lblJumlahBug";
            lblJumlahBug.Size = new Size(69, 15);
            lblJumlahBug.TabIndex = 11;
            lblJumlahBug.Text = "Jumlah Bug";
            lblJumlahBug.Click += lblJumlahBug_Click;
            // 
            // btnPilihProyek
            // 
            btnPilihProyek.Location = new Point(152, 49);
            btnPilihProyek.Name = "btnPilihProyek";
            btnPilihProyek.Size = new Size(233, 23);
            btnPilihProyek.TabIndex = 8;
            btnPilihProyek.UseVisualStyleBackColor = true;
            // 
            // btnStatusProyek
            // 
            btnStatusProyek.Location = new Point(152, 73);
            btnStatusProyek.Name = "btnStatusProyek";
            btnStatusProyek.Size = new Size(233, 23);
            btnStatusProyek.TabIndex = 9;
            btnStatusProyek.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(152, 49);
            button5.Name = "button5";
            button5.Size = new Size(69, 23);
            button5.TabIndex = 12;
            button5.UseVisualStyleBackColor = true;
            // 
            // lblKet1
            // 
            lblKet1.AutoSize = true;
            lblKet1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKet1.Location = new Point(249, 25);
            lblKet1.Name = "lblKet1";
            lblKet1.Size = new Size(167, 15);
            lblKet1.TabIndex = 13;
            lblKet1.Text = "(Jumlah fitur  yang dikerjakan)";
            // 
            // lblKet2
            // 
            lblKet2.AutoSize = true;
            lblKet2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKet2.Location = new Point(249, 49);
            lblKet2.Name = "lblKet2";
            lblKet2.Size = new Size(166, 15);
            lblKet2.TabIndex = 14;
            lblKet2.Text = "(Jumlah bug yang ditemukan)";
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(323, 300);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(153, 32);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(624, 300);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(153, 32);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView1);
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(21, 338);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(756, 100);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            groupBox3.Text = "DAFTAR PERFORMA TIM";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 25);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(744, 69);
            dataGridView1.TabIndex = 0;
            // 
            // btnLogo
            // 
            btnLogo.BackColor = SystemColors.Info;
            btnLogo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogo.Location = new Point(27, 22);
            btnLogo.Name = "btnLogo";
            btnLogo.Size = new Size(95, 43);
            btnLogo.TabIndex = 1;
            btnLogo.Text = "LogoKu";
            btnLogo.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogo);
            Controls.Add(groupBox3);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(lblGajiKu);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGajiKu;
        private Label label2;
        private Label lblPilihProyek;
        private Button btnInsert;
        private Button btnFiturSelesai;
        private Label lblNamaDev;
        private Label lblStatus;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnNamaDev;
        private Label lblFiturSelesai;
        private Label lblJumlahBug;
        private Button btnStatusProyek;
        private Button btnPilihProyek;
        private Button button5;
        private Label lblKet2;
        private Label lblKet1;
        private Button btnUpdate;
        private Button btnDelete;
        private GroupBox groupBox3;
        private DataGridView dataGridView1;
        private Button btnLogo;
    }
}
