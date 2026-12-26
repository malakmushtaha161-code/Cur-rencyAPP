using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace Cur_rencyAPP
{
    public partial class ConvertForm : AppForm
    {
        RateDay day;

        List<Tuple<string, string>> favorites;

        ComboBox cmbFrom;
        ComboBox cmbTo;

        TextBox txtAmount;
        TextBox txtResult;

        Label lblRate;
        Label lblMessage;

        public ConvertForm(RateDay day,
            List<Tuple<string, string>> favorites,
            string from, string to)
        {
            InitializeComponent();

            this.day = day;
            this.favorites = favorites;

            Setup("تحويل العملات");

            AddLabel("أحدث تاريخ للأسعار " + day,
                150, 55, 460);

            AddLabel("من عملة", 480, 105, 150);

            cmbFrom = AddCombo(140, 105, 320);

            AddLabel("المبلغ", 480, 155, 150);

            txtAmount = AddControl(
                new TextBox(), 140, 155, 320);

            AddButton("تبديل العملات",
                140, 205, 320, Swap);

            AddLabel("إلى عملة", 480, 265, 150);

            cmbTo = AddCombo(140, 265, 320);

            AddLabel("المبلغ بعد التحويل", 480, 315, 160);

            txtResult = AddControl(
                new TextBox(), 140, 315, 320);

            txtResult.ReadOnly = true;
            txtResult.RightToLeft = RightToLeft.No;

            AddButton("تحويل",
                140, 370, 150, () => Calculate(true));

            AddButton("إضافة للمفضلة",
                305, 370, 190, AddFavorite);

            lblRate = AddLabel("", 100, 425, 560);

            lblRate.RightToLeft = RightToLeft.No;

            lblMessage = AddLabel("", 100, 465, 560);

            foreach (string code in day.Rates.Keys)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            cmbFrom.SelectedItem = from;
            cmbTo.SelectedItem = to;

            cmbFrom.SelectedIndexChanged +=
                (s, e) => Calculate(false);

            cmbTo.SelectedIndexChanged +=
                (s, e) => Calculate(false);

            txtAmount.TextChanged +=
                (s, e) => Calculate(false);

            Calculate(false);
        }

        private void Calculate(bool showMessage)
        {
            txtResult.Clear();
            lblMessage.Text = "";
            lblRate.Text = "";

            if (cmbFrom.SelectedIndex == -1 ||
                cmbTo.SelectedIndex == -1)
            {
                return;
            }

            string from = cmbFrom.Text;
            string to = cmbTo.Text;

            try
            {
                decimal rate = day.ConvertAmount(1, from, to);

                lblRate.Text = "1 " + from + " = "
                    + rate.ToString("F6",
                        CultureInfo.InvariantCulture)
                    + " " + to;

                decimal amount;

                string input = txtAmount.Text.Trim()
                    .Replace('٫', '.');

                for (int i = 0; i < 10; i++)
                {
                    input = input.Replace(
                        (char)('٠' + i), (char)('0' + i));
                }

                if (!decimal.TryParse(input,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out amount)
                    || amount < 0)
                {
                    if (showMessage || input != "")
                    {
                        lblMessage.Text =
                            "يرجى إدخال مبلغ صحيح غير سالب";
                    }

                    return;
                }

                decimal result =
                    day.ConvertAmount(amount, from, to);

                txtResult.Text = result.ToString(
                    "F4", CultureInfo.InvariantCulture)
                    + " " + to;
            }
            catch (OverflowException)
            {
                lblMessage.Text = "القيمة كبيرة جداً";
            }
        }

        private void Swap()
        {
            int temp = cmbFrom.SelectedIndex;

            cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
            cmbTo.SelectedIndex = temp;

            Calculate(false);
        }

        private void AddFavorite()
        {
            var pair = Tuple.Create(
                cmbFrom.Text, cmbTo.Text);

            if (favorites.Contains(pair))
            {
                MessageBox.Show(
                    "هذا الزوج موجود في المفضلة");
            }
            else
            {
                favorites.Add(pair);

                MessageBox.Show(
                    "تمت الإضافة إلى المفضلة");
            }
        }
    }
}