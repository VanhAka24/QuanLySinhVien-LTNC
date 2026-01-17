using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public static class ExportHelper
    {
        public static void ExportCsv(DataGridView grid)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = $"Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (var sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                    {
                        sw.Write("\uFEFF");

                        for (int c = 0; c < grid.Columns.Count; c++)
                        {
                            if (!grid.Columns[c].Visible) continue;
                            sw.Write(Quote(grid.Columns[c].HeaderText));
                            if (c < grid.Columns.Count - 1) sw.Write(",");
                        }
                        sw.WriteLine();

                        foreach (DataGridViewRow row in grid.Rows)
                        {
                            if (row.IsNewRow) continue;

                            for (int c = 0; c < grid.Columns.Count; c++)
                            {
                                if (!grid.Columns[c].Visible) continue;
                                var val = row.Cells[c].Value?.ToString() ?? "";
                                sw.Write(Quote(val));
                                if (c < grid.Columns.Count - 1) sw.Write(",");
                            }
                            sw.WriteLine();
                        }
                    }
                    MessageBox.Show("Xuất file thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private static string Quote(string s)
        {
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
            {
                s = s.Replace("\"", "\"\"");
                return $"\"{s}\"";
            }
            return s;
        }
    }
}