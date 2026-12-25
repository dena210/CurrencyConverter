using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class ConvertForm : Form
    {
        private CurrencyService service;
        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private TextBox txtAmount;
        private TextBox txtResult;
        private Button btnLoad;
        private Button btnConvert;
        private Button btnSwap;
        private Label lblDate;

        public ConvertForm()
        {
            service = new CurrencyService();

            Text = "تحويل العملات";
            Size = new Size(600, 430);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            Label title = new Label();
            title.Text = "محول العملات";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.Location = new Point(180, 20);
            title.Size = new Size(220, 40);

            btnLoad = new Button();
            btnLoad.Text = "تحميل أسعار العملات";
            btnLoad.Location = new Point(190, 75);
            btnLoad.Size = new Size(200, 35);
            btnLoad.Click += BtnLoad_Click;

            lblDate = new Label();
            lblDate.Text = "لم يتم تحميل الأسعار";
            lblDate.Location = new Point(150, 120);
            lblDate.Size = new Size(300, 25);

            Label lblAmount = new Label();
            lblAmount.Text = "المبلغ:";
            lblAmount.Location = new Point(420, 170);
            lblAmount.Size = new Size(100, 25);

            txtAmount = new TextBox();
            txtAmount.Location = new Point(230, 170);
            txtAmount.Size = new Size(170, 25);

            Label lblFrom = new Label();
            lblFrom.Text = "من العملة:";
            lblFrom.Location = new Point(420, 215);
            lblFrom.Size = new Size(100, 25);

            cmbFrom = new ComboBox();
            cmbFrom.Location = new Point(230, 215);
            cmbFrom.Size = new Size(170, 25);
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblTo = new Label();
            lblTo.Text = "إلى العملة:";
            lblTo.Location = new Point(420, 260);
            lblTo.Size = new Size(100, 25);

            cmbTo = new ComboBox();
            cmbTo.Location = new Point(230, 260);
            cmbTo.Size = new Size(170, 25);
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;

            btnSwap = new Button();
            btnSwap.Text = "تبديل";
            btnSwap.Location = new Point(120, 235);
            btnSwap.Size = new Size(80, 35);
            btnSwap.Click += BtnSwap_Click;

            btnConvert = new Button();
            btnConvert.Text = "تحويل";
            btnConvert.Location = new Point(230, 305);
            btnConvert.Size = new Size(170, 35);
            btnConvert.Click += BtnConvert_Click;

            txtResult = new TextBox();
            txtResult.Location = new Point(230, 350);
            txtResult.Size = new Size(170, 25);
            txtResult.ReadOnly = true;

            Controls.AddRange(new Control[]
            {
                title, btnLoad, lblDate,
                lblAmount, txtAmount,
                lblFrom, cmbFrom,
                lblTo, cmbTo,
                btnSwap, btnConvert, txtResult
            });
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON Files (*.json)|*.json";
            dialog.Multiselect = true;

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            int loaded = 0;

            foreach (string file in dialog.FileNames)
            {
                try
                {
                    service.LoadFromJson(
                        File.ReadAllText(file)
                    );
                    loaded++;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "خطأ في الملف " +
                        Path.GetFileName(file) +
                        ": " + ex.Message
                    );
                }
            }

            if (service.GetArchiveCount() == 0)
            {
                MessageBox.Show("لم يتم تحميل أي أسعار صحيحة");
                return;
            }

            var dates = service.GetAvailableDates();
            var latestDate = dates[dates.Count - 1];
            var rates = service.GetRates(latestDate);

            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            foreach (string code in rates.Rates.Keys.OrderBy(x => x))
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            cmbFrom.SelectedItem = "USD";
            cmbTo.SelectedItem = "ILS";

            lblDate.Text =
                "تاريخ الأسعار: " + latestDate.ToString("dd-MM-yyyy");

            MessageBox.Show("تم تحميل " + loaded + " ملف بنجاح");
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            if (service.GetArchiveCount() == 0)
            {
                MessageBox.Show("حمّلي أسعار العملات أولاً");
                return;
            }

            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount)
                || amount < 0)
            {
                MessageBox.Show("أدخلي مبلغًا صحيحًا غير سالب");
                return;
            }

            if (cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
            {
                MessageBox.Show("اختاري العملتين");
                return;
            }

            var dates = service.GetAvailableDates();
            var latestDate = dates[dates.Count - 1];
            var rates = service.GetRates(latestDate);

            try
            {
                global::CurrencyConverter converter =
                    new global::CurrencyConverter();

                decimal result = converter.Convert(
                    amount,
                    cmbFrom.SelectedItem.ToString(),
                    cmbTo.SelectedItem.ToString(),
                    rates
                );

                txtResult.Text = result.ToString("0.####");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
        }
    }
}
