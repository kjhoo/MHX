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


        private void BuildWireUI__(GroupBox grp)
        {

            // R value settings
            grp.Controls.Add(new Label { Text = "R Value", Location = new Point(10, 140), AutoSize = true });
            numRValue = new NumericUpDown { Location = new Point(220, 40), Size = new Size(120, 28), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numRValue);

            cmbRUnit = new ComboBox { Location = new Point(220, 80), Size = new Size(90, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRUnit.Items.AddRange(new string[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbRUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbRUnit);

            // Compensation Tolerance
            numCompTol = new NumericUpDown
            {
                Location = new Point(220, 120),
                Size = new Size(120, 28),
                Minimum = 0,
                Maximum = 100,
                Value = 2
            };
            grp.Controls.Add(numCompTol);

        }



    }


}
