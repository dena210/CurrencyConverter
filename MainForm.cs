using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class MainForm : Form
    {
        private Panel sidePanel;
        private Panel contentPanel;
        private Label lblTitle;
        private Button btnMenu;

        public MainForm()
        {
            this.Text = "Currency Converter";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            sidePanel = new Panel();
            sidePanel.Dock = DockStyle.Right;
            sidePanel.Width = 220;
            sidePanel.BackColor = Color.FromArgb(40, 55, 75);

            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.WhiteSmoke;

            btnMenu = new Button();
            btnMenu.Text = "☰";
            btnMenu.Dock = DockStyle.Top;
            btnMenu.Height = 45;
            btnMenu.Click += BtnMenu_Click;

            AddMenuButton("الرئيسية", 55);
            AddMenuButton("أسعار العملات", 105);
            AddMenuButton("تحويل العملات", 155);
            AddMenuButton("المفضلة", 205);
            AddMenuButton("التحليل التاريخي", 255);
            AddMenuButton("تسجيل الخروج", 305);

            lblTitle = new Label();
            lblTitle.Text = "مرحباً بك في محول العملات";
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 100;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Font = new Font("Arial", 20, FontStyle.Bold);

            contentPanel.Controls.Add(lblTitle);

            this.Controls.Add(contentPanel);
            this.Controls.Add(sidePanel);
            sidePanel.Controls.Add(btnMenu);
        }

        private void AddMenuButton(string text, int top)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = 220;
            btn.Height = 45;
            btn.Top = top;
            btn.Left = 0;
            btn.FlatStyle = FlatStyle.Flat;
            btn.ForeColor = Color.White;
            btn.BackColor = Color.FromArgb(40, 55, 75);
            btn.Click += MenuButton_Click;

            sidePanel.Controls.Add(btn);
            btn.BringToFront();
        }

        private void BtnMenu_Click(object sender, EventArgs e)
        {
            sidePanel.Width = sidePanel.Width == 220 ? 60 : 220;
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Text == "تسجيل الخروج")
            {
                Application.Restart();
                return;
            }

            lblTitle.Text = btn.Text;
        }
    }
}
