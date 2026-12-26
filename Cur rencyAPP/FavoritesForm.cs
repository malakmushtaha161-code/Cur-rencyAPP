using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Cur_rencyAPP
{
    public partial class FavoritesForm : AppForm
    {
        List<Tuple<string, string>> favorites;

        Action<string, string> openConverter;

        DataGridView grid;

        public FavoritesForm(
            List<Tuple<string, string>> favorites,
            Action<string, string> openConverter)
        {
            InitializeComponent();

            this.favorites = favorites;
            this.openConverter = openConverter;

            Setup("التحويلات المفضلة");

            AddButton("استخدام الزوج",
                400, 65, 200, UseSelected);

            AddButton("حذف المحدد",
                170, 65, 200, DeleteSelected);

            grid = AddGrid("من عملة", "إلى عملة");

            grid.CellDoubleClick += GridDoubleClick;

            AddLabel("انقر نقراً مزدوجاً على الصف لاستخدام الزوج",
                20, 480, 720);

            ShowFavorites();
        }

        private void ShowFavorites()
        {
            grid.Rows.Clear();

            foreach (var pair in favorites)
            {
                grid.Rows.Add(pair.Item1, pair.Item2);
            }
        }

        private void UseSelected()
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار زوج من العملات");
                return;
            }

            int index = grid.CurrentRow.Index;

            UsePair(index);
        }

        private void UsePair(int index)
        {
            if (index < 0 || index >= favorites.Count)
                return;

            var pair = favorites[index];

            openConverter(pair.Item1, pair.Item2);
        }

        private void DeleteSelected()
        {
            if (grid.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار الصف المراد حذفه");
                return;
            }

            int index = grid.CurrentRow.Index;

            favorites.RemoveAt(index);

            ShowFavorites();
        }

        private void GridDoubleClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                UsePair(e.RowIndex);
            }
        }
    }
}