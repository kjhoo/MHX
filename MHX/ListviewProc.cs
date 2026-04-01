using BrightIdeasSoftware;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHX
{
    public partial class Form1 : Form
    {

        public static string GetColumnValuesFromModel<T>(ObjectListView listView, Func<T, string> selector,  int maxRows)
        {
            List<string> values = new List<string>();

            int rowCount = Math.Min(maxRows, listView.GetItemCount());

            for (int i = 0; i < rowCount; i++)
            {
                var model = listView.GetModelObject(i);

                if (model is T obj)
                {
                    string value = selector(obj)?.Trim();

                    if (!string.IsNullOrEmpty(value))
                        values.Add(value);
                }
            }

            return string.Join("_", values);
        }
        public static string GetColumnValuesAsString(ObjectListView Listview, int columnIndex, int maxRows)
        {
            List<string> values = new List<string>();

            // 콤마로 연결된 문자열 반환
            return string.Join("_", values);
        }

    }
}
