using System;
using System.Windows.Forms;

namespace _1113410005
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(string v) : this()
        {
            resulttextBox1.ReadOnly = true;
            resulttextBox1.ScrollBars = ScrollBars.Vertical;
            resulttextBox1.Text = v;
            Text = "填寫結果";
        }

        private void resulttextBox1_TextChanged(object sender, EventArgs e)
        {
            // 保留空白即可
        }
    }
}
