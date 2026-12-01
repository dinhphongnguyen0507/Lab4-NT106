namespace bai2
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
            txturl = new TextBox();
            txtfile = new TextBox();
            btndownload = new Button();
            rtbhtml = new RichTextBox();
            SuspendLayout();
            // 
            // txturl
            // 
            txturl.Location = new Point(44, 57);
            txturl.Name = "txturl";
            txturl.Size = new Size(313, 27);
            txturl.TabIndex = 0;
            // 
            // txtfile
            // 
            txtfile.Location = new Point(44, 108);
            txtfile.Name = "txtfile";
            txtfile.Size = new Size(313, 27);
            txtfile.TabIndex = 1;
            // 
            // btndownload
            // 
            btndownload.Location = new Point(434, 57);
            btndownload.Name = "btndownload";
            btndownload.Size = new Size(124, 45);
            btndownload.TabIndex = 3;
            btndownload.Text = "download";
            btndownload.UseVisualStyleBackColor = true;
            btndownload.Click += btndownload_Click;
            // 
            // rtbhtml
            // 
            rtbhtml.Location = new Point(44, 182);
            rtbhtml.Name = "rtbhtml";
            rtbhtml.Size = new Size(514, 260);
            rtbhtml.TabIndex = 4;
            rtbhtml.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(619, 454);
            Controls.Add(rtbhtml);
            Controls.Add(btndownload);
            Controls.Add(txtfile);
            Controls.Add(txturl);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txturl;
        private TextBox txtfile;
        private Button btndownload;
        private RichTextBox rtbhtml;
    }
}
