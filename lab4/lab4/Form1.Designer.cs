namespace lab4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnCrawl = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.grpPhim = new System.Windows.Forms.GroupBox();
            this.flpMovies = new System.Windows.Forms.FlowLayoutPanel();
            this.grpDatVe = new System.Windows.Forms.GroupBox();
            this.btnDatVe = new System.Windows.Forms.Button();
            this.grpGhe = new System.Windows.Forms.GroupBox();
            this.chkC5 = new System.Windows.Forms.CheckBox();
            this.chkC4 = new System.Windows.Forms.CheckBox();
            this.chkC3 = new System.Windows.Forms.CheckBox();
            this.chkC2 = new System.Windows.Forms.CheckBox();
            this.chkC1 = new System.Windows.Forms.CheckBox();
            this.chkB5 = new System.Windows.Forms.CheckBox();
            this.chkB4 = new System.Windows.Forms.CheckBox();
            this.chkB3 = new System.Windows.Forms.CheckBox();
            this.chkB2 = new System.Windows.Forms.CheckBox();
            this.chkB1 = new System.Windows.Forms.CheckBox();
            this.chkA5 = new System.Windows.Forms.CheckBox();
            this.chkA4 = new System.Windows.Forms.CheckBox();
            this.chkA3 = new System.Windows.Forms.CheckBox();
            this.chkA2 = new System.Windows.Forms.CheckBox();
            this.chkA1 = new System.Windows.Forms.CheckBox();
            this.cbPhong = new System.Windows.Forms.ComboBox();
            this.lblPhong = new System.Windows.Forms.Label();
            this.cbPhim = new System.Windows.Forms.ComboBox();
            this.lblPhim = new System.Windows.Forms.Label();
            this.txtTenKhach = new System.Windows.Forms.TextBox();
            this.lblTenKhach = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.webViewChiTiet = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.grpPhim.SuspendLayout();
            this.grpDatVe.SuspendLayout();
            this.grpGhe.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webViewChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCrawl
            // 
            this.btnCrawl.BackColor = System.Drawing.Color.Red;
            this.btnCrawl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCrawl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCrawl.ForeColor = System.Drawing.Color.White;
            this.btnCrawl.Location = new System.Drawing.Point(14, 14);
            this.btnCrawl.Margin = new System.Windows.Forms.Padding(4);
            this.btnCrawl.Name = "btnCrawl";
            this.btnCrawl.Size = new System.Drawing.Size(175, 37);
            this.btnCrawl.TabIndex = 0;
            this.btnCrawl.Text = "Lấy dữ liệu phim";
            this.btnCrawl.UseVisualStyleBackColor = false;
            this.btnCrawl.Click += new System.EventHandler(this.btnCrawl_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(199, 16);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(4);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(374, 32);
            this.progressBar1.TabIndex = 1;
            // 
            // grpPhim
            // 
            this.grpPhim.Controls.Add(this.flpMovies);
            this.grpPhim.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpPhim.Location = new System.Drawing.Point(14, 60);
            this.grpPhim.Margin = new System.Windows.Forms.Padding(4);
            this.grpPhim.Name = "grpPhim";
            this.grpPhim.Padding = new System.Windows.Forms.Padding(4);
            this.grpPhim.Size = new System.Drawing.Size(557, 346);
            this.grpPhim.TabIndex = 2;
            this.grpPhim.TabStop = false;
            this.grpPhim.Text = "Phim Đang Chiếu";
            // 
            // flpMovies
            // 
            this.flpMovies.AutoScroll = true;
            this.flpMovies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMovies.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMovies.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.flpMovies.Location = new System.Drawing.Point(4, 22);
            this.flpMovies.Margin = new System.Windows.Forms.Padding(4);
            this.flpMovies.Name = "flpMovies";
            this.flpMovies.Size = new System.Drawing.Size(549, 320);
            this.flpMovies.TabIndex = 0;
            this.flpMovies.WrapContents = false;
            // 
            // grpDatVe
            // 
            this.grpDatVe.Controls.Add(this.btnDatVe);
            this.grpDatVe.Controls.Add(this.grpGhe);
            this.grpDatVe.Controls.Add(this.cbPhong);
            this.grpDatVe.Controls.Add(this.lblPhong);
            this.grpDatVe.Controls.Add(this.cbPhim);
            this.grpDatVe.Controls.Add(this.lblPhim);
            this.grpDatVe.Controls.Add(this.txtTenKhach);
            this.grpDatVe.Controls.Add(this.lblTenKhach);
            this.grpDatVe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpDatVe.Location = new System.Drawing.Point(14, 415);
            this.grpDatVe.Margin = new System.Windows.Forms.Padding(4);
            this.grpDatVe.Name = "grpDatVe";
            this.grpDatVe.Padding = new System.Windows.Forms.Padding(4);
            this.grpDatVe.Size = new System.Drawing.Size(557, 358);
            this.grpDatVe.TabIndex = 3;
            this.grpDatVe.TabStop = false;
            this.grpDatVe.Text = "Quản lý Đặt vé";
            // 
            // btnDatVe
            // 
            this.btnDatVe.BackColor = System.Drawing.Color.SeaGreen;
            this.btnDatVe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDatVe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDatVe.ForeColor = System.Drawing.Color.White;
            this.btnDatVe.Location = new System.Drawing.Point(18, 302);
            this.btnDatVe.Margin = new System.Windows.Forms.Padding(4);
            this.btnDatVe.Name = "btnDatVe";
            this.btnDatVe.Size = new System.Drawing.Size(522, 41);
            this.btnDatVe.TabIndex = 7;
            this.btnDatVe.Text = "ĐẶT VÉ VÀ THANH TOÁN";
            this.btnDatVe.UseVisualStyleBackColor = false;
            this.btnDatVe.Click += new System.EventHandler(this.btnDatVe_Click);
            // 
            // grpGhe
            // 
            this.grpGhe.Controls.Add(this.chkC5);
            this.grpGhe.Controls.Add(this.chkC4);
            this.grpGhe.Controls.Add(this.chkC3);
            this.grpGhe.Controls.Add(this.chkC2);
            this.grpGhe.Controls.Add(this.chkC1);
            this.grpGhe.Controls.Add(this.chkB5);
            this.grpGhe.Controls.Add(this.chkB4);
            this.grpGhe.Controls.Add(this.chkB3);
            this.grpGhe.Controls.Add(this.chkB2);
            this.grpGhe.Controls.Add(this.chkB1);
            this.grpGhe.Controls.Add(this.chkA5);
            this.grpGhe.Controls.Add(this.chkA4);
            this.grpGhe.Controls.Add(this.chkA3);
            this.grpGhe.Controls.Add(this.chkA2);
            this.grpGhe.Controls.Add(this.chkA1);
            this.grpGhe.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.grpGhe.Location = new System.Drawing.Point(18, 136);
            this.grpGhe.Margin = new System.Windows.Forms.Padding(4);
            this.grpGhe.Name = "grpGhe";
            this.grpGhe.Padding = new System.Windows.Forms.Padding(4);
            this.grpGhe.Size = new System.Drawing.Size(522, 157);
            this.grpGhe.TabIndex = 6;
            this.grpGhe.TabStop = false;
            this.grpGhe.Text = "Chọn ghế (Góc A/C: Vớt 25% | Giữa B: VIP 200% | Còn lại: Thường 100%)";
            // 
            // chkC5
            // 
            this.chkC5.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkC5.Location = new System.Drawing.Point(402, 109);
            this.chkC5.Margin = new System.Windows.Forms.Padding(4);
            this.chkC5.Name = "chkC5";
            this.chkC5.Size = new System.Drawing.Size(81, 35);
            this.chkC5.TabIndex = 0;
            this.chkC5.Text = "C5";
            this.chkC5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkC5.UseVisualStyleBackColor = true;
            // 
            // chkC4
            // 
            this.chkC4.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkC4.Location = new System.Drawing.Point(312, 109);
            this.chkC4.Margin = new System.Windows.Forms.Padding(4);
            this.chkC4.Name = "chkC4";
            this.chkC4.Size = new System.Drawing.Size(81, 35);
            this.chkC4.TabIndex = 1;
            this.chkC4.Text = "C4";
            this.chkC4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkC4.UseVisualStyleBackColor = true;
            // 
            // chkC3
            // 
            this.chkC3.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkC3.Location = new System.Drawing.Point(220, 109);
            this.chkC3.Margin = new System.Windows.Forms.Padding(4);
            this.chkC3.Name = "chkC3";
            this.chkC3.Size = new System.Drawing.Size(81, 35);
            this.chkC3.TabIndex = 2;
            this.chkC3.Text = "C3";
            this.chkC3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkC3.UseVisualStyleBackColor = true;
            // 
            // chkC2
            // 
            this.chkC2.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkC2.Location = new System.Drawing.Point(130, 109);
            this.chkC2.Margin = new System.Windows.Forms.Padding(4);
            this.chkC2.Name = "chkC2";
            this.chkC2.Size = new System.Drawing.Size(81, 35);
            this.chkC2.TabIndex = 3;
            this.chkC2.Text = "C2";
            this.chkC2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkC2.UseVisualStyleBackColor = true;
            // 
            // chkC1
            // 
            this.chkC1.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkC1.Location = new System.Drawing.Point(38, 109);
            this.chkC1.Margin = new System.Windows.Forms.Padding(4);
            this.chkC1.Name = "chkC1";
            this.chkC1.Size = new System.Drawing.Size(81, 35);
            this.chkC1.TabIndex = 4;
            this.chkC1.Text = "C1";
            this.chkC1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkC1.UseVisualStyleBackColor = true;
            // 
            // chkB5
            // 
            this.chkB5.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkB5.Location = new System.Drawing.Point(402, 67);
            this.chkB5.Margin = new System.Windows.Forms.Padding(4);
            this.chkB5.Name = "chkB5";
            this.chkB5.Size = new System.Drawing.Size(81, 35);
            this.chkB5.TabIndex = 5;
            this.chkB5.Text = "B5";
            this.chkB5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkB5.UseVisualStyleBackColor = true;
            // 
            // chkB4
            // 
            this.chkB4.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkB4.Location = new System.Drawing.Point(312, 67);
            this.chkB4.Margin = new System.Windows.Forms.Padding(4);
            this.chkB4.Name = "chkB4";
            this.chkB4.Size = new System.Drawing.Size(81, 35);
            this.chkB4.TabIndex = 6;
            this.chkB4.Text = "B4";
            this.chkB4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkB4.UseVisualStyleBackColor = true;
            // 
            // chkB3
            // 
            this.chkB3.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkB3.Location = new System.Drawing.Point(220, 67);
            this.chkB3.Margin = new System.Windows.Forms.Padding(4);
            this.chkB3.Name = "chkB3";
            this.chkB3.Size = new System.Drawing.Size(81, 35);
            this.chkB3.TabIndex = 7;
            this.chkB3.Text = "B3";
            this.chkB3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkB3.UseVisualStyleBackColor = true;
            // 
            // chkB2
            // 
            this.chkB2.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkB2.Location = new System.Drawing.Point(130, 67);
            this.chkB2.Margin = new System.Windows.Forms.Padding(4);
            this.chkB2.Name = "chkB2";
            this.chkB2.Size = new System.Drawing.Size(81, 35);
            this.chkB2.TabIndex = 8;
            this.chkB2.Text = "B2";
            this.chkB2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkB2.UseVisualStyleBackColor = true;
            // 
            // chkB1
            // 
            this.chkB1.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkB1.Location = new System.Drawing.Point(38, 67);
            this.chkB1.Margin = new System.Windows.Forms.Padding(4);
            this.chkB1.Name = "chkB1";
            this.chkB1.Size = new System.Drawing.Size(81, 35);
            this.chkB1.TabIndex = 9;
            this.chkB1.Text = "B1";
            this.chkB1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkB1.UseVisualStyleBackColor = true;
            // 
            // chkA5
            // 
            this.chkA5.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkA5.Location = new System.Drawing.Point(402, 25);
            this.chkA5.Margin = new System.Windows.Forms.Padding(4);
            this.chkA5.Name = "chkA5";
            this.chkA5.Size = new System.Drawing.Size(81, 35);
            this.chkA5.TabIndex = 10;
            this.chkA5.Text = "A5";
            this.chkA5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkA5.UseVisualStyleBackColor = true;
            // 
            // chkA4
            // 
            this.chkA4.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkA4.Location = new System.Drawing.Point(312, 25);
            this.chkA4.Margin = new System.Windows.Forms.Padding(4);
            this.chkA4.Name = "chkA4";
            this.chkA4.Size = new System.Drawing.Size(81, 35);
            this.chkA4.TabIndex = 11;
            this.chkA4.Text = "A4";
            this.chkA4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkA4.UseVisualStyleBackColor = true;
            // 
            // chkA3
            // 
            this.chkA3.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkA3.Location = new System.Drawing.Point(220, 25);
            this.chkA3.Margin = new System.Windows.Forms.Padding(4);
            this.chkA3.Name = "chkA3";
            this.chkA3.Size = new System.Drawing.Size(81, 35);
            this.chkA3.TabIndex = 12;
            this.chkA3.Text = "A3";
            this.chkA3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkA3.UseVisualStyleBackColor = true;
            // 
            // chkA2
            // 
            this.chkA2.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkA2.Location = new System.Drawing.Point(130, 25);
            this.chkA2.Margin = new System.Windows.Forms.Padding(4);
            this.chkA2.Name = "chkA2";
            this.chkA2.Size = new System.Drawing.Size(81, 35);
            this.chkA2.TabIndex = 13;
            this.chkA2.Text = "A2";
            this.chkA2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkA2.UseVisualStyleBackColor = true;
            // 
            // chkA1
            // 
            this.chkA1.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkA1.Location = new System.Drawing.Point(38, 25);
            this.chkA1.Margin = new System.Windows.Forms.Padding(4);
            this.chkA1.Name = "chkA1";
            this.chkA1.Size = new System.Drawing.Size(81, 35);
            this.chkA1.TabIndex = 14;
            this.chkA1.Text = "A1";
            this.chkA1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkA1.UseVisualStyleBackColor = true;
            // 
            // cbPhong
            // 
            this.cbPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPhong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbPhong.FormattingEnabled = true;
            this.cbPhong.Items.AddRange(new object[] {
            "Phòng 1",
            "Phòng 2",
            "Phòng 3"});
            this.cbPhong.Location = new System.Drawing.Point(129, 99);
            this.cbPhong.Margin = new System.Windows.Forms.Padding(4);
            this.cbPhong.Name = "cbPhong";
            this.cbPhong.Size = new System.Drawing.Size(410, 25);
            this.cbPhong.TabIndex = 5;
            // 
            // lblPhong
            // 
            this.lblPhong.AutoSize = true;
            this.lblPhong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhong.Location = new System.Drawing.Point(18, 103);
            this.lblPhong.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Size = new System.Drawing.Size(82, 17);
            this.lblPhong.TabIndex = 4;
            this.lblPhong.Text = "Phòng chiếu:";
            // 
            // cbPhim
            // 
            this.cbPhim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPhim.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbPhim.FormattingEnabled = true;
            this.cbPhim.Location = new System.Drawing.Point(129, 65);
            this.cbPhim.Margin = new System.Windows.Forms.Padding(4);
            this.cbPhim.Name = "cbPhim";
            this.cbPhim.Size = new System.Drawing.Size(410, 25);
            this.cbPhim.TabIndex = 3;
            // 
            // lblPhim
            // 
            this.lblPhim.AutoSize = true;
            this.lblPhim.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhim.Location = new System.Drawing.Point(18, 68);
            this.lblPhim.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPhim.Name = "lblPhim";
            this.lblPhim.Size = new System.Drawing.Size(74, 17);
            this.lblPhim.TabIndex = 2;
            this.lblPhim.Text = "Chọn phim:";
            // 
            // txtTenKhach
            // 
            this.txtTenKhach.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenKhach.Location = new System.Drawing.Point(129, 30);
            this.txtTenKhach.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenKhach.Name = "txtTenKhach";
            this.txtTenKhach.Size = new System.Drawing.Size(410, 24);
            this.txtTenKhach.TabIndex = 1;
            // 
            // lblTenKhach
            // 
            this.lblTenKhach.AutoSize = true;
            this.lblTenKhach.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTenKhach.Location = new System.Drawing.Point(18, 34);
            this.lblTenKhach.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenKhach.Name = "lblTenKhach";
            this.lblTenKhach.Size = new System.Drawing.Size(79, 17);
            this.lblTenKhach.TabIndex = 0;
            this.lblTenKhach.Text = "Khách hàng:";
            // 
            // pnlRight
            // 
            this.pnlRight.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRight.Controls.Add(this.webViewChiTiet);
            this.pnlRight.Location = new System.Drawing.Point(584, 14);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(4);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(783, 759);
            this.pnlRight.TabIndex = 4;
            // 
            // webViewChiTiet
            // 
            this.webViewChiTiet.AllowExternalDrop = true;
            this.webViewChiTiet.CreationProperties = null;
            this.webViewChiTiet.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webViewChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webViewChiTiet.Location = new System.Drawing.Point(0, 0);
            this.webViewChiTiet.Margin = new System.Windows.Forms.Padding(4);
            this.webViewChiTiet.Name = "webViewChiTiet";
            this.webViewChiTiet.Size = new System.Drawing.Size(781, 757);
            this.webViewChiTiet.TabIndex = 0;
            this.webViewChiTiet.ZoomFactor = 1D;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 786);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.grpDatVe);
            this.Controls.Add(this.grpPhim);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.btnCrawl);
            this.Font = new System.Drawing.Font("Times New Roman", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bài 4 - Quản lý phòng vé ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpPhim.ResumeLayout(false);
            this.grpDatVe.ResumeLayout(false);
            this.grpDatVe.PerformLayout();
            this.grpGhe.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.webViewChiTiet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCrawl;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.GroupBox grpPhim;
        private System.Windows.Forms.FlowLayoutPanel flpMovies;
        private System.Windows.Forms.GroupBox grpDatVe;
        private System.Windows.Forms.Label lblTenKhach;
        private System.Windows.Forms.TextBox txtTenKhach;
        private System.Windows.Forms.Label lblPhim;
        private System.Windows.Forms.ComboBox cbPhim;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.ComboBox cbPhong;
        private System.Windows.Forms.GroupBox grpGhe;
        private System.Windows.Forms.CheckBox chkA1;
        private System.Windows.Forms.CheckBox chkA2;
        private System.Windows.Forms.CheckBox chkA3;
        private System.Windows.Forms.CheckBox chkA4;
        private System.Windows.Forms.CheckBox chkA5;
        private System.Windows.Forms.CheckBox chkB1;
        private System.Windows.Forms.CheckBox chkB2;
        private System.Windows.Forms.CheckBox chkB3;
        private System.Windows.Forms.CheckBox chkB4;
        private System.Windows.Forms.CheckBox chkB5;
        private System.Windows.Forms.CheckBox chkC1;
        private System.Windows.Forms.CheckBox chkC2;
        private System.Windows.Forms.CheckBox chkC3;
        private System.Windows.Forms.CheckBox chkC4;
        private System.Windows.Forms.CheckBox chkC5;
        private System.Windows.Forms.Button btnDatVe;
        private System.Windows.Forms.Panel pnlRight;
        private Microsoft.Web.WebView2.WinForms.WebView2 webViewChiTiet;
    }
}