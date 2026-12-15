namespace EFCore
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
            dgvStudent = new DataGridView();
            bntLoad = new Button();
            bntThem = new Button();
            bntSua = new Button();
            bntXoa = new Button();
            label1 = new Label();
            txtName = new TextBox();
            label2 = new Label();
            txtDiem = new TextBox();
            lblTrangThai = new Label();
            label3 = new Label();
            txtID = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudent).BeginInit();
            SuspendLayout();
            // 
            // dgvStudent
            // 
            dgvStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudent.Location = new Point(12, 147);
            dgvStudent.Name = "dgvStudent";
            dgvStudent.RowHeadersWidth = 62;
            dgvStudent.Size = new Size(578, 306);
            dgvStudent.TabIndex = 0;
            dgvStudent.CellContentClick += dgvStudent_CellContentClick;
            // 
            // bntLoad
            // 
            bntLoad.Location = new Point(679, 147);
            bntLoad.Name = "bntLoad";
            bntLoad.Size = new Size(112, 34);
            bntLoad.TabIndex = 1;
            bntLoad.Text = "Load";
            bntLoad.UseVisualStyleBackColor = true;
            bntLoad.Click += bntLoad_Click;
            // 
            // bntThem
            // 
            bntThem.Location = new Point(679, 221);
            bntThem.Name = "bntThem";
            bntThem.Size = new Size(112, 34);
            bntThem.TabIndex = 2;
            bntThem.Text = "Thêm";
            bntThem.UseVisualStyleBackColor = true;
            bntThem.Click += bntThem_Click;
            // 
            // bntSua
            // 
            bntSua.Location = new Point(679, 311);
            bntSua.Name = "bntSua";
            bntSua.Size = new Size(112, 34);
            bntSua.TabIndex = 3;
            bntSua.Text = "Sửa";
            bntSua.UseVisualStyleBackColor = true;
            bntSua.Click += bntSua_Click;
            // 
            // bntXoa
            // 
            bntXoa.Location = new Point(679, 391);
            bntXoa.Name = "bntXoa";
            bntXoa.Size = new Size(112, 34);
            bntXoa.TabIndex = 4;
            bntXoa.Text = "Xóa";
            bntXoa.UseVisualStyleBackColor = true;
            bntXoa.Click += bntXoa_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 50);
            label1.Name = "label1";
            label1.Size = new Size(93, 25);
            label1.TabIndex = 5;
            label1.Text = "Họ và tên:";
            // 
            // txtName
            // 
            txtName.Location = new Point(133, 50);
            txtName.Name = "txtName";
            txtName.Size = new Size(246, 31);
            txtName.TabIndex = 6;
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(406, 50);
            label2.Name = "label2";
            label2.Size = new Size(80, 25);
            label2.TabIndex = 7;
            label2.Text = "Điểm tb:";
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(492, 50);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(150, 31);
            txtDiem.TabIndex = 8;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(406, 478);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(26, 25);
            lblTrangThai.TabIndex = 9;
            lblTrangThai.Text = "--";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 97);
            label3.Name = "label3";
            label3.Size = new Size(91, 25);
            label3.TabIndex = 10;
            label3.Text = "Mã số SV:";
            // 
            // txtID
            // 
            txtID.Location = new Point(133, 97);
            txtID.Name = "txtID";
            txtID.Size = new Size(246, 31);
            txtID.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 530);
            Controls.Add(txtID);
            Controls.Add(label3);
            Controls.Add(lblTrangThai);
            Controls.Add(txtDiem);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Controls.Add(bntXoa);
            Controls.Add(bntSua);
            Controls.Add(bntThem);
            Controls.Add(bntLoad);
            Controls.Add(dgvStudent);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudent;
        private Button bntLoad;
        private Button bntThem;
        private Button bntSua;
        private Button bntXoa;
        private Label label1;
        private TextBox txtName;
        private Label label2;
        private TextBox txtDiem;
        private Label lblTrangThai;
        private Label label3;
        private TextBox txtID;
    }
}
