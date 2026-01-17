using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace UI
{
    public class GridPrintHelper
    {
        private readonly DataGridView _grid;
        private int _currentRowIndex;
        private List<int> _colWidths = new List<int>();
        private List<string> _headers = new List<string>();

        public GridPrintHelper(DataGridView grid)
        {
            _grid = grid;
        }

        public void PrintPreview()
        {
            var doc = new PrintDocument();
            doc.PrintPage += Doc_PrintPage;
            doc.BeginPrint += Doc_BeginPrint;

            using (var dlg = new PrintPreviewDialog())
            {
                dlg.Document = doc;
                dlg.Width = 1000;
                dlg.Height = 800;
                dlg.ShowDialog();
            }
        }

        private void Doc_BeginPrint(object sender, PrintEventArgs e)
        {
            _currentRowIndex = 0;
            _colWidths.Clear();
            _headers.Clear();

            foreach (DataGridViewColumn col in _grid.Columns)
            {
                if (col.Visible)
                {
                    _colWidths.Add(col.Width);
                    _headers.Add(col.HeaderText);
                }
            }
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int width = e.MarginBounds.Width;
            int y = top;
            int rowHeight = _grid.RowTemplate.Height + 5;

            int totalW = 0;
            _colWidths.ForEach(w => totalW += w);
            var scaledWidths = new List<int>();
            if (totalW > 0)
            {
                foreach (var w in _colWidths)
                    scaledWidths.Add((int)((float)w / totalW * width));
            }

            var fontHeader = new Font("Arial", 10, FontStyle.Bold);
            var fontRow = new Font("Arial", 10);
            var fmt = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            var pen = Pens.Black;

            int x = left;
            for (int i = 0; i < _headers.Count; i++)
            {
                int w = scaledWidths[i];
                e.Graphics.FillRectangle(Brushes.LightGray, x, y, w, rowHeight);
                e.Graphics.DrawRectangle(pen, x, y, w, rowHeight);
                e.Graphics.DrawString(_headers[i], fontHeader, Brushes.Black, new RectangleF(x + 2, y, w - 4, rowHeight), fmt);
                x += w;
            }
            y += rowHeight;

            while (_currentRowIndex < _grid.Rows.Count)
            {
                var row = _grid.Rows[_currentRowIndex];
                if (row.IsNewRow) { _currentRowIndex++; continue; }

                if (y + rowHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                x = left;
                int colIdx = 0;
                for (int c = 0; c < _grid.Columns.Count; c++)
                {
                    if (!_grid.Columns[c].Visible) continue;

                    int w = scaledWidths[colIdx];
                    string val = row.Cells[c].Value?.ToString() ?? "";

                    e.Graphics.DrawRectangle(pen, x, y, w, rowHeight);
                    e.Graphics.DrawString(val, fontRow, Brushes.Black, new RectangleF(x + 2, y, w - 4, rowHeight), fmt);

                    x += w;
                    colIdx++;
                }
                y += rowHeight;
                _currentRowIndex++;
            }

            e.HasMorePages = false;
        }
    }
}