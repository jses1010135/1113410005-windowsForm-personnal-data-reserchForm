namespace _1113410005
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            resulttextBox1 = new TextBox();
            SuspendLayout();
            // 
            // resulttextBox1
            // 
            resulttextBox1.Location = new Point(12, 12);
            resulttextBox1.Multiline = true;
            resulttextBox1.Name = "resulttextBox1";
            resulttextBox1.Size = new Size(498, 706);
            resulttextBox1.TabIndex = 0;
            resulttextBox1.TextChanged += resulttextBox1_TextChanged;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(522, 730);
            Controls.Add(resulttextBox1);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox resulttextBox1;
    }
}