using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cur_rencyAPP
{
    public class AppForm : Form
    {
        protected void Setup(string title,
            int width = 760, int height = 540,
            bool showTitle = true)
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = title;
            ClientSize = new Size(width, height);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;

            BackColor = Color.FromArgb(244, 247, 250);
            ForeColor = Color.FromArgb(30, 55, 80);

            Font = new Font("Segoe UI", 16, GraphicsUnit.Pixel);

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            if (showTitle)
            {
                Label lbl = AddLabel(title, 20, 10, width - 40, 45);

                lbl.Font = new Font("Segoe UI", 22,
                    FontStyle.Bold, GraphicsUnit.Pixel);
            }
        }

        protected T AddControl<T>(T control,
            int x, int y, int width, int height = 32)
            where T : Control
        {
            control.SetBounds(x, y, width, height);
            Controls.Add(control);

            return control;
        }

        protected Label AddLabel(string text,
            int x, int y, int width, int height = 32)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.TextAlign = ContentAlignment.MiddleCenter;

            return AddControl(lbl, x, y, width, height);
        }

        protected Button AddButton(string text,
            int x, int y, int width, Action action)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.BackColor = Color.FromArgb(35, 107, 160);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            btn.Click += (s, e) => action();

            return AddControl(btn, x, y, width, 40);
        }

        protected ComboBox AddCombo(int x, int y, int width)
        {
            ComboBox cmb = new ComboBox();

            cmb.DropDownStyle = ComboBoxStyle.DropDownList;

            return AddControl(cmb, x, y, width);
        }

        protected DataGridView AddGrid(params string[] headers)
        {
            DataGridView grid = new DataGridView();

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoGenerateColumns = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.BackgroundColor = Color.White;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 60, 95);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.AliceBlue;

            grid.RowTemplate.Height = 30;
            grid.ColumnHeadersHeight = 35;

            for (int i = 0; i < headers.Length; i++)
            {
                grid.Columns.Add("col" + i, headers[i]);

                grid.Columns[i].SortMode =
                    DataGridViewColumnSortMode.NotSortable;
            }

            return AddControl(grid, 20, 120, 720, 350);
        }
    }
}