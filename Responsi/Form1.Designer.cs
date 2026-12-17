namespace Responsi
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            cmbStatus = new ComboBox();
            cmbProyek = new ComboBox();
            txtNama = new TextBox();
            txtBug = new TextBox();
            txtFitur = new TextBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            button3 = new Button();
            dgvData = new DataGridView();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            pictureBox1 = new PictureBox();
            groupBox3 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(218, 16);
            label1.Name = "label1";
            label1.Size = new Size(225, 37);
            label1.TabIndex = 0;
            label1.Text = "Developer Track";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(208, 58);
            label2.Name = "label2";
            label2.Size = new Size(256, 20);
            label2.TabIndex = 1;
            label2.Text = "Developer Team Performance Tracker";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 33);
            label3.Name = "label3";
            label3.Size = new Size(107, 15);
            label3.TabIndex = 2;
            label3.Text = "Nama Developer   :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 62);
            label4.Name = "label4";
            label4.Size = new Size(105, 15);
            label4.TabIndex = 3;
            label4.Text = "Pilih Proyek           :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 91);
            label5.Name = "label5";
            label5.Size = new Size(104, 15);
            label5.TabIndex = 4;
            label5.Text = "Status Kontrak      :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(277, 71);
            label6.Name = "label6";
            label6.Size = new Size(166, 15);
            label6.TabIndex = 5;
            label6.Text = "(Jumlah bug yang ditemukan)";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(277, 34);
            label7.Name = "label7";
            label7.Size = new Size(173, 15);
            label7.TabIndex = 6;
            label7.Text = "(Jumlah fitur yang diselesaikan)";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 34);
            label8.Name = "label8";
            label8.Size = new Size(102, 15);
            label8.TabIndex = 7;
            label8.Text = "Fitur Selesai          :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(27, 68);
            label9.Name = "label9";
            label9.Size = new Size(102, 15);
            label9.TabIndex = 8;
            label9.Text = "Jumlah Bug          :";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(140, 88);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(121, 23);
            cmbStatus.TabIndex = 9;
            // 
            // cmbProyek
            // 
            cmbProyek.FormattingEnabled = true;
            cmbProyek.Location = new Point(140, 59);
            cmbProyek.Name = "cmbProyek";
            cmbProyek.Size = new Size(121, 23);
            cmbProyek.TabIndex = 10;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(140, 30);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(121, 23);
            txtNama.TabIndex = 11;
            // 
            // txtBug
            // 
            txtBug.Location = new Point(140, 68);
            txtBug.Name = "txtBug";
            txtBug.Size = new Size(121, 23);
            txtBug.TabIndex = 12;
            // 
            // txtFitur
            // 
            txtFitur.Location = new Point(140, 31);
            txtFitur.Name = "txtFitur";
            txtFitur.Size = new Size(121, 23);
            txtFitur.TabIndex = 13;
            // 
            // btnInsert
            // 
            btnInsert.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsert.Location = new Point(68, 336);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(138, 34);
            btnInsert.TabIndex = 14;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(241, 336);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(131, 34);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(418, 336);
            button3.Name = "button3";
            button3.Size = new Size(134, 32);
            button3.TabIndex = 16;
            button3.Text = "DELETE";
            button3.UseVisualStyleBackColor = true;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(6, 22);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(465, 150);
            dgvData.TabIndex = 17;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbStatus);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtNama);
            groupBox1.Controls.Add(cmbProyek);
            groupBox1.Location = new Point(68, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(484, 128);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "DATA DEVELOPER";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtBug);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtFitur);
            groupBox2.Location = new Point(68, 218);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(484, 110);
            groupBox2.TabIndex = 19;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATA KINERJA";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(68, 16);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(91, 62);
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvData);
            groupBox3.Location = new Point(68, 376);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(484, 179);
            groupBox3.TabIndex = 21;
            groupBox3.TabStop = false;
            groupBox3.Text = "DAFTAR PERFORMA TIM";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 613);
            Controls.Add(pictureBox1);
            Controls.Add(button3);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private ComboBox cmbStatus;
        private ComboBox cmbProyek;
        private TextBox txtNama;
        private TextBox txtBug;
        private TextBox txtFitur;
        private Button btnInsert;
        private Button btnUpdate;
        private Button button3;
        private DataGridView dgvData;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private PictureBox pictureBox1;
        private GroupBox groupBox3;
    }
}
