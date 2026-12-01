namespace WinFormsApp1
{
    partial class bai01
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
            GetBtn = new Button();
            urlTxt = new TextBox();
            hienthinoidungRichTxt = new RichTextBox();
            SuspendLayout();
            // 
            // GetBtn
            // 
            GetBtn.BackColor = SystemColors.Highlight;
            GetBtn.ForeColor = SystemColors.ControlText;
            GetBtn.Location = new Point(577, 27);
            GetBtn.Name = "GetBtn";
            GetBtn.Size = new Size(112, 34);
            GetBtn.TabIndex = 0;
            GetBtn.Text = "Get";
            GetBtn.UseVisualStyleBackColor = false;
            GetBtn.Click += GetBtn_Click;
            // 
            // urlTxt
            // 
            urlTxt.Location = new Point(98, 30);
            urlTxt.Name = "urlTxt";
            urlTxt.Size = new Size(464, 31);
            urlTxt.TabIndex = 1;
            // 
            // hienthinoidungRichTxt
            // 
            hienthinoidungRichTxt.Location = new Point(98, 107);
            hienthinoidungRichTxt.Name = "hienthinoidungRichTxt";
            hienthinoidungRichTxt.Size = new Size(591, 314);
            hienthinoidungRichTxt.TabIndex = 2;
            hienthinoidungRichTxt.Text = "";
            // 
            // bai01
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(hienthinoidungRichTxt);
            Controls.Add(urlTxt);
            Controls.Add(GetBtn);
            Name = "bai01";
            Text = "Form1";
            Load += bai01_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button GetBtn;
        private TextBox urlTxt;
        private RichTextBox hienthinoidungRichTxt;
    }
}
