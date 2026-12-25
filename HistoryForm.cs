using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public class HistoryForm : Form
    {
        private CurrencyService service;
        private ComboBox cmbCurrency;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnLoad;
        private Button btnAnalyze;
        private Chart chart;
        private Label lblStats;

        public HistoryForm()
        {
            service = new CurrencyService();

            Text = "التحليل التاريخي للعملات";
            Size = new Size(950, 650);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            btnLoad = new Button();
            btnLoad.Text = "تحميل ملفات الأسعار";
            btnLoad.Location = new Point(700, 20);
            btnLoad.Size = new Size(180, 35);
            btnLoad.Click += BtnLoad_Click;

            Label lblCurrency = new Label();
            lblCurrency.Text = "العملة:";
            lblCurrency.Location = new Point(600, 75);
            lblCurrency.Size = new Size(80, 25);

            cmbCurrency = new ComboBox();
            cmbCurrency.Location = new Point(450, 75);
            cmbCurrency.Size = new Size(130, 25);
            cmbCurrency.DropDownStyle =
                ComboBoxStyle.DropDownList;

            Label lblFrom = new Label();
            lblFrom.Text = "من تاريخ:";
            lblFrom.Location = new Point(350, 75);
            lblFrom.Size = new Size(80, 25);

            dtpFrom = new DateTimePicker();
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(220, 75);
            dtpFrom.Size = new Size(120, 25);

            Label lblTo = new Label();
            lblTo.Text = "إلى تاريخ:";
            lblTo.Location = new Point(120, 75);
            lblTo.Size = new Size(80, 25);

            dtpTo = new DateTimePicker();
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(10, 75);
            dtpTo.Size = new Size(100, 25);

            btnAnalyze = new Button();
            btnAnalyze.Text = "تحليل";
            btnAnalyze.Location = new Point(700, 120);
            btnAnalyze.Size = new Size(180, 35);
            btnAnalyze.Click += BtnAnalyze_Click;

            lblStats = new Label();
            lblStats.Location = new Point(20, 170);
            lblStats.Size = new Size(860, 50);
            lblStats.Font = new Font("Arial", 11);

            chart = new Chart();
            chart.Location = new Point(20, 230);
            chart.Size = new Size(860, 350);

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "سعر العملة لكل دولار";
            area.AxisX.LabelStyle.Angle = -45;

            chart.ChartAreas.Add(area);

            Series series = new Series("Exchange Rate");
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 7;

            chart.Series.Add(series);

            Controls.AddRange(new Control[]
            {
                btnLoad, lblCurrency, cmbCurrency,
                lblFrom, dtpFrom, lblTo, dtpTo,
                btnAnalyze, lblStats, chart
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
                        Path.GetFileName(file) +
                        "\n" + ex.Message
                    );
                }
            }

            var dates = service.GetAvailableDates();

            if (dates.Count == 0)
            {
                MessageBox.Show("لم يتم تحميل أسعار صحيحة");
                return;
            }

            var latest = service.GetRates(dates[dates.Count - 1]);

            cmbCurrency.Items.Clear();

            foreach (string code in latest.Rates.Keys
                .Where(x => x != "USD").OrderBy(x => x))
            {
                cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;

            dtpFrom.Value = dates[0];
            dtpTo.Value = dates[dates.Count - 1];

            MessageBox.Show(
                "تم تحميل " + loaded + " ملف بنجاح"
            );
        }

        private void BtnAnalyze_Click(object sender, EventArgs e)
        {
            if (service.GetArchiveCount() == 0)
            {
                MessageBox.Show("حمّلي ملفات الأسعار أولاً");
                return;
            }

            if (cmbCurrency.SelectedItem == null)
            {
                MessageBox.Show("اختاري العملة");
                return;
            }

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يسبق تاريخ النهاية");
                return;
            }

            string currency = cmbCurrency.SelectedItem.ToString();

            var dates = service.GetAvailableDates()
                .Where(d => d.Date >= dtpFrom.Value.Date &&
                            d.Date <= dtpTo.Value.Date)
                .OrderBy(d => d)
                .ToList();

            chart.Series[0].Points.Clear();

            var values = new System.Collections.Generic.List<decimal>();

            foreach (DateTime date in dates)
            {
                CurrencyRate rates = service.GetRates(date);

                if (rates != null &&
                    rates.Rates.ContainsKey(currency))
                {
                    decimal value = rates.Rates[currency];
                    values.Add(value);

                    chart.Series[0].Points.AddXY(
                        date.ToString("dd-MM-yyyy"),
                        (double)value
                    );
                }
            }

            if (values.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات للعملة خلال الفترة المحددة";
                return;
            }

            decimal min = values.Min();
            decimal max = values.Max();
            decimal average = values.Average();

            lblStats.Text =
                "عدد الأيام: " + values.Count +
                "     أقل سعر: " + min.ToString("F4") +
                "     أعلى سعر: " + max.ToString("F4") +
                "     المتوسط: " + average.ToString("F4");
        }
    }
}
