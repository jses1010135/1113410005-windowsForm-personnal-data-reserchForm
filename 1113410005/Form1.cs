namespace _1113410005
{
    public partial class Form1 : Form
    {
        private const string AddInterestItemText = "＋自行新增...";

        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }

        // 確保不是先入職再出生
        private void CheckDatePicker(object sender, EventArgs e)
        {
            indateTimePicker.MinDate = bDatePicker.Value.Date;

            if (indateTimePicker.Value.Date < bDatePicker.Value.Date)
            {
                indateTimePicker.Value = bDatePicker.Value.Date;
            }
        }
        // 提交按鈕事件
        private void button1_Click(object sender, EventArgs e)
        {
            var isFormValid = ValidateRequiredFields(out var missingFields);
            if (!isFormValid)
            {
                var msg = "未填寫完成，請補齊以下欄位：\n- " + string.Join("\n- ", missingFields);
                MessageBox.Show(msg, "欄位未完成", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FocusMissingField(missingFields);
                return;
            }

            var result = BuildSurveyResult();
            using var form2 = new Form2(result);
            form2.ShowDialog();
        }

        // 興趣選項變更事件
        private void CheckListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedText = string.Empty;

            if (interestCheckedListBox.SelectedItem != null)
            {
                selectedText = interestCheckedListBox.SelectedItem.ToString();
            }

            if (selectedText == AddInterestItemText)
            {
                AddCustomInterest();
                interestCheckedListBox.SelectedIndex = -1;
                return;
            }

            Text = $"Form1（已選興趣 {interestCheckedListBox.CheckedItems.Count} 項）";
        }

        // 勾選檢測
        private void interestCheckedListBox_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            var item = interestCheckedListBox.Items[e.Index];
            if (item == null)
            {
                return;
            }

            var selectedItemText = item.ToString();
            if (selectedItemText == AddInterestItemText)
            {
                e.NewValue = CheckState.Unchecked;
            }
        }

        // 新增自訂興趣
        private void AddCustomInterest()
        {
            var input = Microsoft.VisualBasic.Interaction.InputBox(
                "請輸入你要新增的興趣：",
                "新增興趣",
                "");

            var interest = string.Empty;
            if (input != null)
            {
                interest = input.Trim();
            }

            if (string.IsNullOrWhiteSpace(interest))
            {
                return;
            }

            if (InterestExists(interest))
            {
                MessageBox.Show("此興趣已存在。", "提醒", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var insertIndex = interestCheckedListBox.Items.Count - 1;
            if (insertIndex < 0)
            {
                insertIndex = 0;
            }

            interestCheckedListBox.Items.Insert(insertIndex, interest);
            interestCheckedListBox.SetItemChecked(insertIndex, true);
        }
        // 檢查興趣是否已存在
        private bool InterestExists(string interest)
        {
            foreach (var item in interestCheckedListBox.Items)
            {
                if (item == null)
                {
                    continue;
                }

                var text = item.ToString();
                if (string.Equals(text, interest, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        // 設定 label、事件、選單與日期範圍
        private void InitializeForm()
        {
            InitializeLabels();
            BindEvents();
            InitializeSelectionOptions();
            InitializeDatePickers();
        }
        // 初始化標籤文字
        private void InitializeLabels()
        {
            maleCheckBox.Text = "男";
            femaleCheckBox.Text = "女";
            nonBinaryCheckBox.Text = "非二元";
            declineCheckBox.Text = "不透露";
            genderGroupBox.Text = "性別";
        }
        // 綁定事件
        private void BindEvents()
        {
            interestCheckedListBox.SelectedIndexChanged -= CheckListBox1_SelectedIndexChanged;// 避免重複綁定事件
            interestCheckedListBox.SelectedIndexChanged += CheckListBox1_SelectedIndexChanged;

            interestCheckedListBox.ItemCheck -= interestCheckedListBox_ItemCheck;
            interestCheckedListBox.ItemCheck += interestCheckedListBox_ItemCheck;

            maleCheckBox.CheckedChanged -= Gender_CheckChanged;
            femaleCheckBox.CheckedChanged -= Gender_CheckChanged;
            nonBinaryCheckBox.CheckedChanged -= Gender_CheckChanged;
            declineCheckBox.CheckedChanged -= Gender_CheckChanged;

            maleCheckBox.CheckedChanged += Gender_CheckChanged;
            femaleCheckBox.CheckedChanged += Gender_CheckChanged;
            nonBinaryCheckBox.CheckedChanged += Gender_CheckChanged;
            declineCheckBox.CheckedChanged += Gender_CheckChanged;
        }
        // 初始化選項內容
        private void InitializeSelectionOptions()
        {
            if (nationalityComboBox.Items.Count == 0)
            {
                nationalityComboBox.Items.AddRange(new object[] { "本國籍", "外國籍" });
                nationalityComboBox.SelectedIndex = -1;
            }

            if (interestCheckedListBox.Items.Count == 0)
            {
                interestCheckedListBox.Items.AddRange(new object[]
                {
                    "打球", "上網", "打遊戲", AddInterestItemText
                });
            }
        }
        // 設定日期選擇器的範圍
        private void InitializeDatePickers()
        {
            bDatePicker.MaxDate = DateTime.Today;
            indateTimePicker.MaxDate = DateTime.Today;
            indateTimePicker.MinDate = bDatePicker.Value.Date;
        }

        // 檢查必填欄位
        private bool ValidateRequiredFields(out List<string> missingFields)
        {
            missingFields = new List<string>();
            ResetErrorStyle();

            ValidateTextRequired(NameInput, "姓名", missingFields);
            ValidateGenderRequired(missingFields);
            ValidateNationalityRequired(missingFields);
            ValidateTextRequired(phoneInput, "電話號碼", missingFields);
            ValidateTextRequired(mailInput, "電子郵件", missingFields);
            ValidateTextRequired(addrInput, "通訊地址", missingFields);
            ValidateInterestsRequired(missingFields);

            return missingFields.Count == 0;
        }
        // 確保文字欄位有填寫
        private void ValidateTextRequired(TextBox textBox, string fieldName, List<string> missingFields)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                missingFields.Add(fieldName);
                textBox.BackColor = Color.MistyRose;
            }
        }
        // 確保性別有選擇
        private void ValidateGenderRequired(List<string> missingFields)
        {
            if (GetSelectGender() == "未選擇")
            {
                missingFields.Add("性別");
                genderGroupBox.BackColor = Color.MistyRose;
            }
        }
        // 確保國籍有選擇
        private void ValidateNationalityRequired(List<string> missingFields)
        {
            if (nationalityComboBox.SelectedIndex < 0 || string.IsNullOrWhiteSpace(nationalityComboBox.Text))
            {
                missingFields.Add("國籍");
                nationalityComboBox.BackColor = Color.MistyRose;
            }
        }
        // 確保至少勾選一個興趣
        private void ValidateInterestsRequired(List<string> missingFields)
        {
            if (!GetCheckInterests().Any())
            {
                missingFields.Add("興趣");
                interestCheckedListBox.BackColor = Color.MistyRose;
            }
        }

        // 取得興趣勾選
        private List<string> GetCheckInterests()
        {
            var interests = new List<string>();

            foreach (var item in interestCheckedListBox.CheckedItems)
            {
                if (item == null)
                {
                    continue;
                }

                var text = item.ToString();
                if (string.IsNullOrWhiteSpace(text))
                {
                    continue;
                }

                if (text == AddInterestItemText)
                {
                    continue;
                }

                interests.Add(text);
            }

            return interests;
        }
        // 組合調查結果字串
        private string BuildSurveyResult()
        {
            var interests = GetCheckInterests();

            return $"""
            === 個人資料調查表結果 ===
            姓名：{NameInput.Text.Trim()}
            性別：{GetSelectGender()}
            出生年月日：{bDatePicker.Value:yyyy/MM/dd}
            入職日期：{indateTimePicker.Value:yyyy/MM/dd}
            國籍：{nationalityComboBox.Text}
            電話號碼：{phoneInput.Text.Trim()}
            電子郵件：{mailInput.Text.Trim()}
            通訊地址：{addrInput.Text.Trim()}
            興趣：{string.Join("、", interests)}
            備註：{noteInput.Text.Trim()}
            """;
        }

        // 清除錯誤提示顏色
        private void ResetErrorStyle()
        {
            NameInput.BackColor = SystemColors.Window;
            phoneInput.BackColor = SystemColors.Window;
            mailInput.BackColor = SystemColors.Window;
            addrInput.BackColor = SystemColors.Window;
            noteInput.BackColor = SystemColors.Window;
            interestCheckedListBox.BackColor = SystemColors.Window;
            genderGroupBox.BackColor = SystemColors.Window;
            nationalityComboBox.BackColor = SystemColors.Window;

            GenderLabel.ForeColor = SystemColors.ControlText;
            Nationalitylabel.ForeColor = SystemColors.ControlText;
            Interestlabel.ForeColor = SystemColors.ControlText;
        }

        // 將缺少的欄位聚焦
        private void FocusMissingField(List<string> missingFields)
        {
            if (missingFields.Count == 0)
            {
                return;
            }

            switch (missingFields[0])
            {
                case "姓名":
                    NameInput.Focus();
                    break;
                case "性別":
                    maleCheckBox.Focus();
                    break;
                case "國籍":
                    nationalityComboBox.Focus();
                    break;
                case "電話號碼":
                    phoneInput.Focus();
                    break;
                case "電子郵件":
                    mailInput.Focus();
                    break;
                case "通訊地址":
                    addrInput.Focus();
                    break;
                case "興趣":
                    interestCheckedListBox.Focus();
                    break;
                case "備註":
                    noteInput.Focus();
                    break;
            }
        }

        // 確保只能勾選一個選項
        private void Gender_CheckChanged(object? sender, EventArgs e)
        {
            if (sender is not CheckBox changed)
            {
                return;
            }

            if (changed.Checked==false)
            {
                return;
            }

            foreach (var cb in new[] { maleCheckBox, femaleCheckBox, nonBinaryCheckBox, declineCheckBox })
            {
                if (ReferenceEquals(cb, changed)==false)
                {
                    cb.Checked = false;
                }
            }
        }

        // 回傳勾選內容
        private string GetSelectGender()
        {
            if (maleCheckBox.Checked)
            {
                return maleCheckBox.Text;
            }

            if (femaleCheckBox.Checked)
            {
                return femaleCheckBox.Text;
            }

            if (nonBinaryCheckBox.Checked)
            {
                return nonBinaryCheckBox.Text;
            }

            if (declineCheckBox.Checked)
            {
                return declineCheckBox.Text;
            }

            return "未選擇";
        }
    }
}