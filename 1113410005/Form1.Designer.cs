namespace _1113410005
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
            Namelabel = new Label();
            NameInput = new TextBox();
            GenderLabel = new Label();
            genderGroupBox = new GroupBox();
            declineCheckBox = new CheckBox();
            nonBinaryCheckBox = new CheckBox();
            femaleCheckBox = new CheckBox();
            maleCheckBox = new CheckBox();
            bDateLabel = new Label();
            bDatePicker = new DateTimePicker();
            indateTimePicker = new DateTimePicker();
            inDateLabel = new Label();
            interestCheckedListBox = new CheckedListBox();
            Interestlabel = new Label();
            Nationalitylabel = new Label();
            nationalityComboBox = new ComboBox();
            addrInput = new TextBox();
            addrlabel = new Label();
            phoneInput = new TextBox();
            phonelabel = new Label();
            mailInput = new TextBox();
            maillabel = new Label();
            noteInput = new TextBox();
            notelabel = new Label();
            submitButton = new Button();
            genderGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 9);
            label1.Name = "label1";
            label1.Size = new Size(761, 128);
            label1.TabIndex = 0;
            label1.Text = "個人資料調查表";
            // 
            // Namelabel
            // 
            Namelabel.AutoSize = true;
            Namelabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Namelabel.Location = new Point(12, 137);
            Namelabel.Name = "Namelabel";
            Namelabel.Size = new Size(128, 65);
            Namelabel.TabIndex = 1;
            Namelabel.Text = "姓名";
            // 
            // NameInput
            // 
            NameInput.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NameInput.Location = new Point(181, 149);
            NameInput.Name = "NameInput";
            NameInput.Size = new Size(182, 50);
            NameInput.TabIndex = 2;
            // 
            // GenderLabel
            // 
            GenderLabel.AutoSize = true;
            GenderLabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GenderLabel.Location = new Point(421, 137);
            GenderLabel.Name = "GenderLabel";
            GenderLabel.Size = new Size(178, 65);
            GenderLabel.TabIndex = 3;
            GenderLabel.Text = "性別：";
            // 
            // genderGroupBox
            // 
            genderGroupBox.Controls.Add(declineCheckBox);
            genderGroupBox.Controls.Add(nonBinaryCheckBox);
            genderGroupBox.Controls.Add(femaleCheckBox);
            genderGroupBox.Controls.Add(maleCheckBox);
            genderGroupBox.Location = new Point(592, 137);
            genderGroupBox.Name = "genderGroupBox";
            genderGroupBox.Size = new Size(619, 78);
            genderGroupBox.TabIndex = 4;
            genderGroupBox.TabStop = false;
            genderGroupBox.Text = "groupBox1";
            // 
            // Decline
            // 
            declineCheckBox.AutoSize = true;
            declineCheckBox.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            declineCheckBox.Location = new Point(346, 23);
            declineCheckBox.Name = "Decline";
            declineCheckBox.Size = new Size(151, 49);
            declineCheckBox.TabIndex = 22;
            declineCheckBox.Text = "Decline";
            declineCheckBox.UseVisualStyleBackColor = true;
            // 
            // nonbinary
            // 
            nonBinaryCheckBox.AutoSize = true;
            nonBinaryCheckBox.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nonBinaryCheckBox.Location = new Point(153, 23);
            nonBinaryCheckBox.Name = "nonbinary";
            nonBinaryCheckBox.Size = new Size(196, 49);
            nonBinaryCheckBox.TabIndex = 2;
            nonBinaryCheckBox.Text = "checkBox3";
            nonBinaryCheckBox.UseVisualStyleBackColor = true;
            // 
            // female
            // 
            femaleCheckBox.AutoSize = true;
            femaleCheckBox.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            femaleCheckBox.Location = new Point(80, 23);
            femaleCheckBox.Name = "female";
            femaleCheckBox.Size = new Size(196, 49);
            femaleCheckBox.TabIndex = 1;
            femaleCheckBox.Text = "checkBox2";
            femaleCheckBox.UseVisualStyleBackColor = true;
            // 
            // male
            // 
            maleCheckBox.AutoSize = true;
            maleCheckBox.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            maleCheckBox.Location = new Point(6, 23);
            maleCheckBox.Name = "male";
            maleCheckBox.Size = new Size(196, 49);
            maleCheckBox.TabIndex = 0;
            maleCheckBox.Text = "checkBox1";
            maleCheckBox.UseVisualStyleBackColor = true;
            // 
            // bDateLabel
            // 
            bDateLabel.AutoSize = true;
            bDateLabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bDateLabel.Location = new Point(11, 235);
            bDateLabel.Name = "bDateLabel";
            bDateLabel.Size = new Size(278, 65);
            bDateLabel.TabIndex = 5;
            bDateLabel.Text = "出生年月日";
            // 
            // bDatePicker
            // 
            bDatePicker.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bDatePicker.Location = new Point(345, 235);
            bDatePicker.Name = "bDatePicker";
            bDatePicker.Size = new Size(640, 71);
            bDatePicker.TabIndex = 6;
            bDatePicker.ValueChanged += CheckDatePicker;
            // 
            // indateTimePicker
            // 
            indateTimePicker.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            indateTimePicker.Location = new Point(345, 339);
            indateTimePicker.Name = "indateTimePicker";
            indateTimePicker.Size = new Size(640, 71);
            indateTimePicker.TabIndex = 8;
            // 
            // inDateLabel
            // 
            inDateLabel.AutoSize = true;
            inDateLabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inDateLabel.Location = new Point(11, 339);
            inDateLabel.Name = "inDateLabel";
            inDateLabel.Size = new Size(228, 65);
            inDateLabel.TabIndex = 7;
            inDateLabel.Text = "入職日期";
            // 
            // InterestcheckedListBox
            // 
            interestCheckedListBox.FormattingEnabled = true;
            interestCheckedListBox.Location = new Point(181, 781);
            interestCheckedListBox.Name = "InterestcheckedListBox";
            interestCheckedListBox.Size = new Size(168, 284);
            interestCheckedListBox.TabIndex = 9;
            // 
            // Interestlabel
            // 
            Interestlabel.AutoSize = true;
            Interestlabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Interestlabel.Location = new Point(12, 781);
            Interestlabel.Name = "Interestlabel";
            Interestlabel.Size = new Size(128, 65);
            Interestlabel.TabIndex = 10;
            Interestlabel.Text = "興趣";
            // 
            // Nationalitylabel
            // 
            Nationalitylabel.AutoSize = true;
            Nationalitylabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Nationalitylabel.Location = new Point(12, 460);
            Nationalitylabel.Name = "Nationalitylabel";
            Nationalitylabel.Size = new Size(128, 65);
            Nationalitylabel.TabIndex = 11;
            Nationalitylabel.Text = "國籍";
            // 
            // NationalitycomboBox
            // 
            nationalityComboBox.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nationalityComboBox.FormattingEnabled = true;
            nationalityComboBox.Location = new Point(196, 472);
            nationalityComboBox.Name = "NationalitycomboBox";
            nationalityComboBox.Size = new Size(182, 53);
            nationalityComboBox.TabIndex = 12;
            // 
            // addrInput
            // 
            addrInput.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addrInput.Location = new Point(268, 681);
            addrInput.Name = "addrInput";
            addrInput.Size = new Size(690, 50);
            addrInput.TabIndex = 14;
            // 
            // addrlabel
            // 
            addrlabel.AutoSize = true;
            addrlabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addrlabel.Location = new Point(12, 666);
            addrlabel.Name = "addrlabel";
            addrlabel.Size = new Size(228, 65);
            addrlabel.TabIndex = 13;
            addrlabel.Text = "通訊地址";
            // 
            // phoneInput
            // 
            phoneInput.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            phoneInput.Location = new Point(721, 473);
            phoneInput.Name = "phoneInput";
            phoneInput.Size = new Size(265, 50);
            phoneInput.TabIndex = 16;
            // 
            // phonelabel
            // 
            phonelabel.AutoSize = true;
            phonelabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            phonelabel.Location = new Point(465, 460);
            phonelabel.Name = "phonelabel";
            phonelabel.Size = new Size(228, 65);
            phonelabel.TabIndex = 15;
            phonelabel.Text = "電話號碼";
            // 
            // mailInput
            // 
            mailInput.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            mailInput.Location = new Point(268, 577);
            mailInput.Name = "mailInput";
            mailInput.Size = new Size(265, 50);
            mailInput.TabIndex = 18;
            // 
            // maillabel
            // 
            maillabel.AutoSize = true;
            maillabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            maillabel.Location = new Point(12, 564);
            maillabel.Name = "maillabel";
            maillabel.Size = new Size(228, 65);
            maillabel.TabIndex = 17;
            maillabel.Text = "電子郵件";
            // 
            // noteInput
            // 
            noteInput.Location = new Point(599, 781);
            noteInput.Multiline = true;
            noteInput.Name = "noteInput";
            noteInput.Size = new Size(196, 284);
            noteInput.TabIndex = 20;
            // 
            // notelabel
            // 
            notelabel.AutoSize = true;
            notelabel.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            notelabel.Location = new Point(405, 781);
            notelabel.Name = "notelabel";
            notelabel.Size = new Size(128, 65);
            notelabel.TabIndex = 19;
            notelabel.Text = "備註";
            // 
            // Outputbutton
            // 
            submitButton.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            submitButton.Location = new Point(345, 1177);
            submitButton.Name = "Outputbutton";
            submitButton.Size = new Size(200, 100);
            submitButton.TabIndex = 21;
            submitButton.Text = "送出";
            submitButton.UseVisualStyleBackColor = true;
            submitButton.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1219, 1372);
            Controls.Add(submitButton);
            Controls.Add(noteInput);
            Controls.Add(notelabel);
            Controls.Add(mailInput);
            Controls.Add(maillabel);
            Controls.Add(phoneInput);
            Controls.Add(phonelabel);
            Controls.Add(addrInput);
            Controls.Add(addrlabel);
            Controls.Add(nationalityComboBox);
            Controls.Add(Nationalitylabel);
            Controls.Add(Interestlabel);
            Controls.Add(interestCheckedListBox);
            Controls.Add(indateTimePicker);
            Controls.Add(inDateLabel);
            Controls.Add(bDatePicker);
            Controls.Add(bDateLabel);
            Controls.Add(genderGroupBox);
            Controls.Add(GenderLabel);
            Controls.Add(NameInput);
            Controls.Add(Namelabel);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += CheckDatePicker;
            genderGroupBox.ResumeLayout(false);
            genderGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label Namelabel;
        private TextBox NameInput;
        private Label GenderLabel;
        private GroupBox genderGroupBox;
        private CheckBox maleCheckBox;
        private CheckBox femaleCheckBox;
        private CheckBox nonBinaryCheckBox;
        private CheckBox declineCheckBox;
        private Label bDateLabel;
        private DateTimePicker bDatePicker;
        private DateTimePicker indateTimePicker;
        private Label inDateLabel;
        private CheckedListBox interestCheckedListBox;
        private Label Interestlabel;
        private Label Nationalitylabel;
        private ComboBox nationalityComboBox;
        private TextBox addrInput;
        private Label addrlabel;
        private TextBox phoneInput;
        private Label phonelabel;
        private TextBox mailInput;
        private Label maillabel;
        private TextBox noteInput;
        private Label notelabel;
        private Button submitButton;
    }
}
