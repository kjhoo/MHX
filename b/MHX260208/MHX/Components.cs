// ✅ WinForms + ObjectListView : Component Add / Delete / Modify “한 번에 정리된” 버전
// - 모든 부품을 공통 인터페이스(IComponent)로 통합
// - OLV는 List<IComponent> 하나만 표시
// - Name 중복/Pin 충돌 체크는 전체 컴포넌트에 대해 일관되게 수행
// - Modify는 "자기 자신 제외" 중복체크 + RefreshObject 로 UI 갱신
//
// 필요 NuGet/참조:
// - BrightIdeasSoftware.ObjectListView
//
// using: System; System.Collections.Generic; System.ComponentModel; System.Drawing; System.Linq; System.Text.RegularExpressions; System.Windows.Forms;
// using BrightIdeasSoftware;

using BrightIdeasSoftware;

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MHX
{
    public partial class Form1 : Form
    {
        // --------------------------
        // Data model (single list)
        // --------------------------
        private readonly nFile sf = new nFile();

        // --------------------------
        // Common UI elements
        // --------------------------
        private ObjectListView olv;
        private ComboBox cmbComponent;
        private TextBox lblComponent;
        private TextBox txtPointNumA;
        private TextBox txtPointNumB;
        private TextBox txtCompName;
        private TextBox lblCompName;
        private NumericUpDown numCompTol;

        // GroupBoxes
        private GroupBox grpResistor;
        private GroupBox grpThermistor;
        private GroupBox grpDiode;
        private GroupBox grpCapacitor;
        private GroupBox grpCustom;
        private GroupBox grpConAddWire;

        //Wire
        private TextBox lblFrom;
        private TextBox lblTo;
        private TextBox lblWname;
        private TextBox lblWColor;
        private TextBox txtColor;

        // Resistor
        private NumericUpDown numRValue;
        private ComboBox cmbRUnit;

        // Thermistor
        private NumericUpDown numThMinR;
        private NumericUpDown numThMaxR;
        private ComboBox cmbMinRUnit;
        private ComboBox cmbMaxRUnit;

        // Diode
        private NumericUpDown numDiodeVolt;

        // Capacitor
        private NumericUpDown numCapValue;
        private ComboBox cmbCapUnit;

        // Custom
        private NumericUpDown numCustomVolt;
        private ComboBox cmbCustomCurrent;

        private Button btnAdd;
        private Button btnDelete;
        private Button btnModify;


        // ============================================================
        // 1) UI Build
        // ============================================================
        private void InitComponentsUI()
        {
            // --------------------------
            // ObjectListView
            // --------------------------
            olv = new ObjectListView();
            splitComponent.Panel1.Controls.Add(olv);
            olv.Dock = DockStyle.Fill;
            olv.FullRowSelect = true;
            olv.MultiSelect = false;
            olv.HideSelection = false;

            olv.Columns.Add(new OLVColumn("Name", nameof(IComponent.Name)) { Width = 180 });
            olv.Columns.Add(new OLVColumn("Component", nameof(IComponent.ComponentType)) { Width = 120 });
            olv.Columns.Add(new OLVColumn("Point A", "") { Width = 110, AspectGetter = o => FormatPoint(((IComponent)o).FCard, ((IComponent)o).FPin) });
            olv.Columns.Add(new OLVColumn("Point B", "") { Width = 110, AspectGetter = o => FormatPoint(((IComponent)o).SCard, ((IComponent)o).SPin) });
            olv.Columns.Add(new OLVColumn("Description", nameof(IComponent.Description)) { Width = 600 });

            //    olv.SelectedIndexChanged += Olv_SelectedIndexChanged;
            BuildCmbComponetUI();

            lblCompName = new TextBox { Location = new Point(20, 100), Size = new Size(160, 28), ReadOnly = true, Text = "Name" };
            txtCompName = new TextBox { Location = new Point(220, 100), Size = new Size(200, 28), Text = "" };
            splitComponent.Panel2.Controls.Add(txtCompName);
            splitComponent.Panel2.Controls.Add(lblCompName);

            txtPointNumA = new TextBox { Location = new Point(220, 120), Size = new Size(120, 28), Text = "1-11" };
            txtPointNumB = new TextBox { Location = new Point(220, 160), Size = new Size(120, 28), Text = "2-11" };
            txtColor = new TextBox { Location = new Point(220, 200), Size = new Size(120, 28), Text = "Red" };

            lblFrom = new TextBox { Location = new Point(20, 120), Size = new Size(120, 28), Text = "From", ReadOnly = true };
            lblTo = new TextBox { Location = new Point(20, 160), Size = new Size(120, 28), Text = "To", ReadOnly = true };
            lblWColor = new TextBox { Location = new Point(20, 200), Size = new Size(120, 28), Text = "Wire Color", ReadOnly = true };

            splitComponent.Panel2.Controls.Add(lblFrom);
            splitComponent.Panel2.Controls.Add(lblTo);
            splitComponent.Panel2.Controls.Add(lblWColor);

            splitComponent.Panel2.Controls.Add(txtPointNumA);
            splitComponent.Panel2.Controls.Add(txtPointNumB);
            splitComponent.Panel2.Controls.Add(txtColor);

            // --------------------------
            // Buttons
            // --------------------------
            btnAdd = new Button { Text = "Add", Location = new Point(25, 600), Size = new Size(90, 34) };
            btnDelete = new Button { Text = "Delete", Location = new Point(130, 600), Size = new Size(90, 34) };
            btnModify = new Button { Text = "Modify", Location = new Point(235, 600), Size = new Size(90, 34) };

            splitComponent.Panel2.Controls.Add(btnAdd);
            splitComponent.Panel2.Controls.Add(btnDelete);
            splitComponent.Panel2.Controls.Add(btnModify);

            // --------------------------
            // GroupBoxes (type specs)
            // --------------------------
            grpResistor = new GroupBox { Text = "Specification Resistor", Location = new Point(10, 250), Size = new Size(400, 200), Visible = false };
            grpThermistor = new GroupBox { Text = "Specification Thermistor", Location = new Point(10, 250), Size = new Size(400, 200), Visible = false };
            grpDiode = new GroupBox { Text = "Specification Diode", Location = new Point(10, 250), Size = new Size(400, 200), Visible = false };
            grpCapacitor = new GroupBox { Text = "Specification Capacitor", Location = new Point(10, 250), Size = new Size(400, 200), Visible = false };
            grpCustom = new GroupBox { Text = "Specification Custom", Location = new Point(10, 250), Size = new Size(400, 200), Visible = false };
            grpConAddWire = new GroupBox { Text = "Specification Wire", Size = new Size(350, 200), Location = new Point(5, 250), Visible = true };

            splitComponent.Panel2.Controls.Add(grpConAddWire);
            splitComponent.Panel2.Controls.Add(grpResistor);
            splitComponent.Panel2.Controls.Add(grpThermistor);
            splitComponent.Panel2.Controls.Add(grpDiode);
            splitComponent.Panel2.Controls.Add(grpCapacitor);
            splitComponent.Panel2.Controls.Add(grpCustom);

            BuildResistorUI(grpResistor);
            BuildThermistorUI(grpThermistor);
            BuildDiodeUI(grpDiode);
            BuildCapacitorUI(grpCapacitor);
            BuildCustomUI(grpCustom);
            BuildWireUI(grpConAddWire);

            cmbComponent.SelectedIndex = 5;
            cmbComponent.SelectedIndexChanged += CmbComponent_SelectedIndexChanged;

            txtPointNumA.KeyPress += TxtBox_KeyPress_NumberOnlyDash;
            txtPointNumB.KeyPress += TxtBox_KeyPress_NumberOnlyDash;
            txtPointNumA.Validating += TxtPoint_Validating;
            txtPointNumB.Validating += TxtPoint_Validating;
            olv.SelectedIndexChanged += Olv_SelectedIndexChanged;
            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnModify.Click += BtnModify_Click;
        }


        private void BuildCmbComponetUI()
        {

            lblComponent = new TextBox();
            splitComponent.Panel2.Controls.Add(lblComponent);
            lblComponent.Location = new Point(20, 50);
            lblComponent.Size = new Size(160, 28);
            lblComponent.ReadOnly = true;
            lblComponent.Text = "Component";

            cmbComponent = new ComboBox();
            splitComponent.Panel2.Controls.Add(cmbComponent);
            cmbComponent.Location = new Point(220, 50);
            cmbComponent.Size = new Size(160, 28);
            cmbComponent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComponent.Items.AddRange(new string[]
            {
                "Resistor", "Thermistor", "Diode", "Capacitor", "Custom", "Wire"
            });
            cmbComponent.SelectedIndex = 5;
        }

        private void BuildWireUI(GroupBox grp)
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
        private void BuildResistorUI(GroupBox grp)
        {
            grp.Controls.Add(new Label { Text = "R Value", Location = new Point(10, 30), AutoSize = true });

            numRValue = new NumericUpDown { Location = new Point(80, 28), Size = new Size(120, 28), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numRValue);

            cmbRUnit = new ComboBox { Location = new Point(220, 28), Size = new Size(90, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRUnit.Items.AddRange(new string[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbRUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbRUnit);

            // Compensation Tolerance
            grp.Controls.Add(new Label { Text = "Tolerance", Location = new Point(10, 120), AutoSize = true });
            numCompTol = new NumericUpDown { Location = new Point(100, 120), Size = new Size(120, 28), Minimum = 0, Maximum = 100, Value = 2 };
            grp.Controls.Add(numCompTol);
        }

        private void BuildThermistorUI(GroupBox grp)
        {
            grp.Controls.Add(new Label { Text = "Min", Location = new Point(10, 30), AutoSize = true });
            numThMinR = new NumericUpDown { Location = new Point(60, 28), Size = new Size(120, 28), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numThMinR);

            cmbMinRUnit = new ComboBox { Location = new Point(200, 28), Size = new Size(90, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMinRUnit.Items.AddRange(new string[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbMinRUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbMinRUnit);

            grp.Controls.Add(new Label { Text = "Max", Location = new Point(10, 70), AutoSize = true });
            numThMaxR = new NumericUpDown { Location = new Point(60, 68), Size = new Size(120, 28), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 1000 };
            grp.Controls.Add(numThMaxR);

            cmbMaxRUnit = new ComboBox { Location = new Point(200, 68), Size = new Size(90, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMaxRUnit.Items.AddRange(new string[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbMaxRUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbMaxRUnit);

            // Compensation Tolerance
            grp.Controls.Add(new Label { Text = "Tolerance", Location = new Point(10, 120), AutoSize = true });
            numCompTol = new NumericUpDown { Location = new Point(100, 120), Size = new Size(120, 28), Minimum = 0, Maximum = 100, Value = 2 };
            grp.Controls.Add(numCompTol);
        }

        private void BuildDiodeUI(GroupBox grp)
        {
            grp.Controls.Add(new Label { Text = "Volt(mV)", Location = new Point(10, 30), AutoSize = true });
            numDiodeVolt = new NumericUpDown { Location = new Point(90, 28), Size = new Size(120, 28), Minimum = 0, Maximum = 5000, Value = 700 };
            grp.Controls.Add(numDiodeVolt);

            // Compensation Tolerance
            grp.Controls.Add(new Label { Text = "Tolerance", Location = new Point(10, 120), AutoSize = true });
            numCompTol = new NumericUpDown { Location = new Point(100, 120), Size = new Size(120, 28), Minimum = 0, Maximum = 100, Value = 2 };
            grp.Controls.Add(numCompTol);
        }

        private void BuildCapacitorUI(GroupBox grp)
        {
            grp.Controls.Add(new Label { Text = "C Value", Location = new Point(10, 30), AutoSize = true });
            numCapValue = new NumericUpDown { Location = new Point(80, 28), Size = new Size(120, 28), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numCapValue);

            cmbCapUnit = new ComboBox { Location = new Point(220, 28), Size = new Size(90, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCapUnit.Items.AddRange(new string[] { "pF", "nF", "uF" });
            cmbCapUnit.SelectedIndex = 2;
            grp.Controls.Add(cmbCapUnit);

            // Compensation Tolerance
            grp.Controls.Add(new Label { Text = "Tolerance", Location = new Point(10, 120), AutoSize = true });
            numCompTol = new NumericUpDown { Location = new Point(100, 120), Size = new Size(120, 28), Minimum = 0, Maximum = 100, Value = 2 };
            grp.Controls.Add(numCompTol);
        }

        private void BuildCustomUI(GroupBox grp)
        {
            grp.Controls.Add(new Label { Text = "Voltage Drop", Location = new Point(10, 30), AutoSize = true });
            numCustomVolt = new NumericUpDown { Location = new Point(100, 28), Size = new Size(120, 28), Minimum = 0, Maximum = 1000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numCustomVolt);

            grp.Controls.Add(new Label { Text = "Test Current", Location = new Point(10, 70), AutoSize = true });
            cmbCustomCurrent = new ComboBox { Location = new Point(100, 68), Size = new Size(120, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCustomCurrent.Items.AddRange(new string[] { "5uA", "15uA", "50uA", "150uA", "500uA", "1.5mA", "5mA" });
            cmbCustomCurrent.SelectedIndex = 6;
            grp.Controls.Add(cmbCustomCurrent);

            // Compensation Tolerance
            grp.Controls.Add(new Label { Text = "Tolerance", Location = new Point(10, 120), AutoSize = true });
            numCompTol = new NumericUpDown { Location = new Point(100, 120), Size = new Size(120, 28), Minimum = 0, Maximum = 100, Value = 2 };
            grp.Controls.Add(numCompTol);
        }

        private void CmbComponent_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string t = cmbComponent.Text;

            grpResistor.Visible = (t == "Resistor");
            grpThermistor.Visible = (t == "Thermistor");
            grpDiode.Visible = (t == "Diode");
            grpCapacitor.Visible = (t == "Capacitor");
            grpCustom.Visible = (t == "Custom");
            grpConAddWire.Visible = (t == "Wire");
        }

        // ============================================================
        // 2) Add / Delete / Modify
        // ============================================================
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadCommonInputs(out var name, out var fcard, out var fpin, out var scard, out var spin, out var tol))
                return;

            // 중복/충돌 체크 (전체 component 대상)
            if (IsDuplicateName(name, ignore: null, out var nameErr))
            {
                MessageBox.Show(nameErr, "Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (IsPinConflict(fcard, fpin, scard, spin, ignore: null, out var pinErr))
            {
                MessageBox.Show(pinErr, "Pin Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IComponent created = CreateComponentFromUI(cmbComponent.Text, name, fcard, fpin, scard, spin, tol);
            sf.AddComponent(created);

            RefreshList(select: created);
         //   olv.Focus();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            var obj = olv.SelectedObject as IComponent;
            if (obj == null)
            {
                MessageBox.Show("삭제할 항목을 선택하세요.");
                return;
            }

            if (MessageBox.Show($"'{obj.Name}' 항목을 삭제하시겠습니까?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            sf.RemoveComponent(obj);
            RefreshList();
        }

        private void BtnModify_Click(object? sender, EventArgs e)
        {
            var selected = olv.SelectedObject as IComponent;
            if (selected == null)
            {
                MessageBox.Show("수정할 항목을 선택하세요.");
                return;
            }

            if (!TryReadCommonInputs(out var name, out var fcard, out var fpin, out var scard, out var spin, out var tol))
                return;

            if (IsDuplicateName(name, ignore: selected, out var nameErr))
            {
                MessageBox.Show(nameErr, "Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (IsPinConflict(fcard, fpin, scard, spin, ignore: selected, out var pinErr))
            {
                MessageBox.Show(pinErr, "Pin Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ “타입 변경 허용” 여부에 따라 두 가지 중 선택

            // A) 타입 변경을 "허용 안 함" (선택 객체 타입 그대로 수정)
            //    -> 타입별 리스트는 같은 객체 참조라 자동으로 동기화됩니다.
            UpdateComponentFromUI(selected, cmbComponent.Text, name, fcard, fpin, scard, spin, tol);
            olv.RefreshObject(selected);

            // B) 타입 변경을 "허용" (예: Thermistor -> Resistor로 바꿈)
            //    -> 새 객체를 만들어 ReplaceComponent로 교체해야 합니다.
            /*
            bool typeChanged = !string.Equals(selected.ComponentType, cmbComponent.Text, StringComparison.OrdinalIgnoreCase);
            if (!typeChanged)
            {
                UpdateComponentFromUI(selected, cmbComponent.Text, name, fcard, fpin, scard, spin, tol);
                olv.RefreshObject(selected);
            }
            else
            {
                IComponent newObj = CreateComponentFromUI(cmbComponent.Text, name, fcard, fpin, scard, spin, tol);
                sf.ReplaceComponent(selected, newObj);
                RefreshList(select: newObj);
            }
            */

        }

        // ============================================================
        // 3) Selection -> UI load
        // ============================================================
        private void Olv_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var obj = olv.SelectedObject as IComponent;
            if (obj == null) return;

            // 타입 콤보도 선택된 객체 기준으로 맞추면 UX 좋음
            cmbComponent.SelectedItem = obj.ComponentType;

            // 공통 값
            txtCompName.Text = obj.Name;
            txtPointNumA.Text = FormatPoint(obj.FCard, obj.FPin);
            txtPointNumB.Text = FormatPoint(obj.SCard, obj.SPin);
            numCompTol.Value = obj.Tolerance;

            // 타입별 값
            switch (obj)
            {
                case Wire r:
                    numRValue.Value = (decimal)r.RValue;
                    cmbRUnit.SelectedIndex = r.RUnitValue;
                    txtColor.Text = r.Color;
                    break;
                case Resistor r:
                    numRValue.Value = (decimal)r.RValue;
                    cmbRUnit.SelectedIndex = r.RUnitValue;
                    break;

                case Thermistor th:
                    numThMinR.Value = (decimal)th.RMin;
                    numThMaxR.Value = (decimal)th.RMax;
                    cmbMinRUnit.SelectedIndex = th.RUnitMin;
                    cmbMaxRUnit.SelectedIndex = th.RUnitMax;
                    break;

                case Diode d:
                    numDiodeVolt.Value = d.Volt_mV;
                    break;

                case Capacitor c:
                    numCapValue.Value = (decimal)c.CValue;
                    cmbCapUnit.SelectedIndex = c.CUnit;
                    break;

                case Custom cu:
                    numCustomVolt.Value = (decimal)cu.Volt;
                    cmbCustomCurrent.SelectedIndex = cu.CurrentIndex;
                    break;
            }
        }

        // ============================================================
        // 4) Helpers
        // ============================================================
        private void RefreshList(IComponent? select = null)
        {
            olv.BeginUpdate();
            try
            {
                olv.SetObjects(sf.components);
                if (select != null)
                {
                    olv.SelectObject(select);
                    olv.EnsureModelVisible(select);
                }
            }
            finally
            {
                olv.EndUpdate();
            }
        }

        private static string FormatPoint(ushort card, ushort pin) => $"{card}-{pin}";

        private bool TryReadCommonInputs(out string name, out ushort fcard, out ushort fpin, out ushort scard, out ushort spin, out byte tol)
        {
            name = (txtCompName.Text ?? "").Trim();
            fcard = fpin = scard = spin = 0;
            tol = 0;

            if (name.Length == 0)
            {
                MessageBox.Show("Name is empty.");
                return false;
            }

            if (!TryParseXxxPp(txtPointNumA.Text, out fcard, out fpin) ||
                !TryParseXxxPp(txtPointNumB.Text, out scard, out spin))
            {
                MessageBox.Show("Point 형식이 올바르지 않습니다. (예: 12-5 / 범위: 1~512-1~64)");
                return false;
            }

            if (fcard == scard && fpin == spin)
            {
                MessageBox.Show("Point A와 Point B는 같을 수 없습니다.");
                return false;
            }

            tol = (byte)numCompTol.Value;
            return true;
        }

        private IComponent CreateComponentFromUI(string type, string name, ushort fcard, ushort fpin, ushort scard, ushort spin, byte tol)
        {
            switch (type)
            {
                case "Wire":
                    {
                        var r = new Wire
                        {
                            Name = name,
                            ComponentType = "Wire",
                            FCard = fcard,
                            FPin = fpin,
                            SCard = scard,
                            SPin = spin,
                            Tolerance = tol,
                            RValue = (float)numRValue.Value,
                            RUnitValue = (byte)cmbRUnit.SelectedIndex,
                            Color = txtColor.Text
                        };
                        r.Description = r.BuildDescription();
                        return r;
                    }
                case "Resistor":
                    {
                        var r = new Resistor
                        {
                            Name = name,
                            ComponentType = "Resistor",
                            FCard = fcard,
                            FPin = fpin,
                            SCard = scard,
                            SPin = spin,
                            Tolerance = tol,
                            RValue = (float)numRValue.Value,
                            RUnitValue = (byte)cmbRUnit.SelectedIndex
                        };
                        r.Description = r.BuildDescription();
                        return r;
                    }
                case "Thermistor":
                    {
                        var th = new Thermistor
                        {
                            Name = name,
                            ComponentType = "Thermistor",
                            FCard = fcard,
                            FPin = fpin,
                            SCard = scard,
                            SPin = spin,
                            Tolerance = tol,
                            RMin = (float)numThMinR.Value,
                            RMax = (float)numThMaxR.Value,
                            RUnitMin = (byte)cmbMinRUnit.SelectedIndex,
                            RUnitMax = (byte)cmbMaxRUnit.SelectedIndex
                        };
                        th.Description = th.BuildDescription();
                        return th;
                    }
                case "Diode":
                    {
                        var d = new Diode
                        {
                            Name = name,
                            ComponentType = "Diode",
                            FCard = fcard,
                            FPin = fpin,
                            SCard = scard,
                            SPin = spin,
                            Tolerance = tol,
                            Volt_mV = (ushort)numDiodeVolt.Value
                        };
                        d.Description = d.BuildDescription();
                        return d;
                    }
                case "Capacitor":
                    {
                        var c = new Capacitor
                        {
                            Name = name,
                            ComponentType = "Capacitor",
                            FCard = fcard,
                            FPin = fpin,
                            SCard = scard,
                            SPin = spin,
                            Tolerance = tol,
                            CValue = (float)numCapValue.Value,
                            CUnit = (byte)cmbCapUnit.SelectedIndex
                        };
                        c.Description = c.BuildDescription();
                        return c;
                    }
                case "Custom":
                default:
                    {
                        var cu = new Custom
                        {
                            Name = name,
                            ComponentType = "Custom",
                            FCard = fcard,
                            FPin = fpin,
                            SCard = scard,
                            SPin = spin,
                            Tolerance = tol,
                            Volt = (float)numCustomVolt.Value,
                            CurrentIndex = (byte)cmbCustomCurrent.SelectedIndex
                        };
                        cu.Description = cu.BuildDescription();
                        return cu;
                    }
            }
        }

        private void UpdateComponentFromUI(IComponent target, string type, string name, ushort fcard, ushort fpin, ushort scard, ushort spin, byte tol)
        {
            // 타입을 강제로 바꾸고 싶지 않다면 아래 줄 제거 가능
            target.ComponentType = type;

            target.Name = name;
            target.FCard = fcard; target.FPin = fpin;
            target.SCard = scard; target.SPin = spin;
            target.Tolerance = tol;

            switch (target)
            {
                case Wire w:
                    w.RValue = (float)numRValue.Value;
                    w.RUnitValue = (byte)cmbRUnit.SelectedIndex;
                    w.Color = txtColor.Text;
                    w.Description = w.BuildDescription();
                    break;
                case Resistor r:
                    r.RValue = (float)numRValue.Value;
                    r.RUnitValue = (byte)cmbRUnit.SelectedIndex;
                    r.Description = r.BuildDescription();
                    break;

                case Thermistor th:
                    th.RMin = (float)numThMinR.Value;
                    th.RMax = (float)numThMaxR.Value;
                    th.RUnitMin = (byte)cmbMinRUnit.SelectedIndex;
                    th.RUnitMax = (byte)cmbMaxRUnit.SelectedIndex;
                    th.Description = th.BuildDescription();
                    break;

                case Diode d:
                    d.Volt_mV = (ushort)numDiodeVolt.Value;
                    d.Description = d.BuildDescription();
                    break;

                case Capacitor c:
                    c.CValue = (float)numCapValue.Value;
                    c.CUnit = (byte)cmbCapUnit.SelectedIndex;
                    c.Description = c.BuildDescription();
                    break;

                case Custom cu:
                    cu.Volt = (float)numCustomVolt.Value;
                    cu.CurrentIndex = (byte)cmbCustomCurrent.SelectedIndex;
                    cu.Description = cu.BuildDescription();
                    break;
            }
        }

        // --------------------------
        // Duplicate name / Pin conflict
        // --------------------------
        private bool IsDuplicateName(string newName, IComponent? ignore, out string msg)
        {
            msg = "";
            newName = (newName ?? "").Trim();
            if (newName.Length == 0)
            {
                msg = "Name is empty.";
                return true;
            }

            bool exists = sf.components.Any(c =>
                c != null &&
                !ReferenceEquals(c, ignore) &&
                string.Equals((c.Name ?? "").Trim(), newName, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                msg = $"중복 오류: Name '{newName}' 은(는) 이미 존재합니다.";
                return true;
            }
            return false;
        }

        private bool IsPinConflict(ushort newFCard, ushort newFPin, ushort newSCard, ushort newSPin, IComponent? ignore, out string msg)
        {
            msg = "";

            foreach (var c in sf.components)
            {
                if (c == null) continue;
                if (ReferenceEquals(c, ignore)) continue;

                // 기존 First / Second
                ushort efc = c.FCard, efp = c.FPin, esc = c.SCard, esp = c.SPin;

                // First-First
                if (efc == newFCard && efp == newFPin)
                {
                    msg = $"중복 오류: (First) {newFCard}-{newFPin} 은(는) 이미 사용 중입니다. (Name={c.Name}, Type={c.ComponentType})";
                    return true;
                }
                // Second-Second
                if (esc == newSCard && esp == newSPin)
                {
                    msg = $"중복 오류: (Second) {newSCard}-{newSPin} 은(는) 이미 사용 중입니다. (Name={c.Name}, Type={c.ComponentType})";
                    return true;
                }
                // Cross: existing Second == new First
                if (esc == newFCard && esp == newFPin)
                {
                    msg = $"교차 중복 오류: 새 First {newFCard}-{newFPin} 은(는) 기존 Second에서 사용 중입니다. (Name={c.Name}, Type={c.ComponentType})";
                    return true;
                }
                // Cross: existing First == new Second
                if (efc == newSCard && efp == newSPin)
                {
                    msg = $"교차 중복 오류: 새 Second {newSCard}-{newSPin} 은(는) 기존 First에서 사용 중입니다. (Name={c.Name}, Type={c.ComponentType})";
                    return true;
                }
            }

            return false;
        }

        // --------------------------
        // Parsing / Validation
        // --------------------------
        public bool TryParseXxxPp(string input, out ushort xxx, out ushort pp)
        {
            xxx = 0;
            pp = 0;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            var match = Regex.Match(input.Trim(), @"^(\d{1,3})-(\d{1,2})$");
            if (!match.Success)
                return false;

            if (!ushort.TryParse(match.Groups[1].Value, out xxx))
                return false;

            if (!ushort.TryParse(match.Groups[2].Value, out pp))
                return false;

            if (xxx < 1 || xxx > 512) return false;
            if (pp < 1 || pp > 64) return false;

            return true;
        }

        private void TxtBox_KeyPress_NumberOnlyDash(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != '\b')
                e.Handled = true;

            if (e.KeyChar == '-' && sender is TextBox tb && tb.Text.Contains("-"))
                e.Handled = true;
        }

        private void TxtPoint_Validating(object? sender, CancelEventArgs e)
        {
            if (sender is not TextBox tb) return;

            if (!TryParseXxxPp(tb.Text, out _, out _))
            {
                MessageBox.Show("형식은 xxx-pp 여야 합니다. (예: 12-5)\r\n범위: xxx=1~512, pp=1~64");
                e.Cancel = true;
            }
        }
    }

    // ============================================================
    // Data container
    // ============================================================
    public class nFile
    {
        public List<IComponent> components { get; } = new List<IComponent>();

        // 타입별 리스트(기존 유지)
        public List<Thermistor> thlist { get; } = new List<Thermistor>();
        public List<Resistor> rlist { get; } = new List<Resistor>();
        public List<Diode> dlist { get; } = new List<Diode>();
        public List<Capacitor> clist { get; } = new List<Capacitor>();
        public List<Custom> culist { get; } = new List<Custom>();
        public List<Wire> wlist { get; } = new List<Wire>();

        // ---- Add ----
        public void AddComponent(IComponent comp)
        {
            if (comp == null) throw new ArgumentNullException(nameof(comp));

            components.Add(comp);

            switch (comp)
            {
                case Thermistor th: thlist.Add(th); break;
                case Resistor r: rlist.Add(r); break;
                case Diode d: dlist.Add(d); break;
                case Capacitor c: clist.Add(c); break;
                case Custom cu: culist.Add(cu); break;
                case Wire w: wlist.Add(w); break;
                default:
                    throw new NotSupportedException($"Unsupported component type: {comp.GetType().FullName}");
            }
        }

        // ---- Remove ----
        public bool RemoveComponent(IComponent comp)
        {
            if (comp == null) return false;

            bool removedAny = false;

            removedAny |= components.Remove(comp);

            switch (comp)
            {
                case Thermistor th: removedAny |= thlist.Remove(th); break;
                case Resistor r: removedAny |= rlist.Remove(r); break;
                case Diode d: removedAny |= dlist.Remove(d); break;
                case Capacitor c: removedAny |= clist.Remove(c); break;
                case Custom cu: removedAny |= culist.Remove(cu); break;
                case Wire w: removedAny |= wlist.Remove(w); break;
                default:
                    // components에는 있었는데 타입별이 없을 수도 있으므로 무시 가능
                    break;
            }

            return removedAny;
        }

        // ---- Replace (타입 변경 포함 업데이트) ----
        // oldComp를 제거하고 newComp로 교체 (components + 타입별 리스트 모두 동기화)
        public void ReplaceComponent(IComponent oldComp, IComponent newComp)
        {
            if (oldComp == null) throw new ArgumentNullException(nameof(oldComp));
            if (newComp == null) throw new ArgumentNullException(nameof(newComp));

            // 1) 통합 리스트에서 oldComp 위치 찾기
            int idx = components.IndexOf(oldComp);
            if (idx < 0)
            {
                // oldComp가 통합 리스트에 없으면, 그냥 Add로 처리(정책 선택)
                AddComponent(newComp);
                return;
            }

            // 2) 타입별 리스트에서 oldComp 제거
            RemoveFromTypedOnly(oldComp);

            // 3) 통합 리스트 교체
            components[idx] = newComp;

            // 4) 타입별 리스트에 newComp 추가
            AddToTypedOnly(newComp);
        }

        // ---- 내부 유틸: 타입별만 제거/추가(components는 건드리지 않음) ----
        private void RemoveFromTypedOnly(IComponent comp)
        {
            switch (comp)
            {
                case Thermistor th: thlist.Remove(th); break;
                case Resistor r: rlist.Remove(r); break;
                case Diode d: dlist.Remove(d); break;
                case Capacitor c: clist.Remove(c); break;
                case Custom cu: culist.Remove(cu); break;
                case Wire w: wlist.Remove(w); break;
            }
        }

        private void AddToTypedOnly(IComponent comp)
        {
            switch (comp)
            {
                case Thermistor th: thlist.Add(th); break;
                case Resistor r: rlist.Add(r); break;
                case Diode d: dlist.Add(d); break;
                case Capacitor c: clist.Add(c); break;
                case Custom cu: culist.Add(cu); break;
                case Wire w: wlist.Add(w); break;
                default:
                    throw new NotSupportedException($"Unsupported component type: {comp.GetType().FullName}");
            }
        }

        // ---- 선택: 전체 동기화 재구축(혹시라도 불일치가 생겼을 때 복구용) ----
        public void RebuildTypedListsFromComponents()
        {
            thlist.Clear(); rlist.Clear(); dlist.Clear(); clist.Clear(); culist.Clear(); wlist.Clear();

            foreach (var c in components)
                AddToTypedOnly(c);
        }
    }

    // ============================================================
    // Common interface
    // ============================================================
    public interface IComponent
    {
        string Name { get; set; }
        string ComponentType { get; set; }

        ushort FCard { get; set; }
        ushort FPin { get; set; }
        ushort SCard { get; set; }
        ushort SPin { get; set; }

        byte Tolerance { get; set; }

        string Description { get; set; }
    }

    // ============================================================
    // Components
    // ============================================================
    public abstract class ComponentBase : IComponent
    {
        public string Name { get; set; } = "";
        public string ComponentType { get; set; } = "";

        public ushort FCard { get; set; }
        public ushort FPin { get; set; }
        public ushort SCard { get; set; }
        public ushort SPin { get; set; }

        public byte Tolerance { get; set; }

        public string Description { get; set; } = "";
    }
    public class Wire : ComponentBase
    {
        public float RValue { get; set; }
        public byte RUnitValue { get; set; } // 0=mΩ,1=Ω,2=kΩ,3=MΩ
        public string Color { get; set; } = "";

        public string BuildDescription()
            => $"{FCard}-{FPin},{SCard}-{SPin} with {Tolerance}% tol, Value={RValue}{UnitIndexToText(RUnitValue)}, Name={Name}, Color={Color}";

        private static string UnitIndexToText(byte idx) => idx switch
        {
            0 => "mΩ",
            1 => "Ω",
            2 => "kΩ",
            3 => "MΩ",
            _ => idx.ToString()
        };
    }
    public class Resistor : ComponentBase
    {
        public float RValue { get; set; }
        public byte RUnitValue { get; set; } // 0=mΩ,1=Ω,2=kΩ,3=MΩ

        public string BuildDescription()
            => $"Resistor compared to points {FCard}-{FPin},{SCard}-{SPin} with {Tolerance}% tol, Value={RValue}{UnitIndexToText(RUnitValue)}";

        private static string UnitIndexToText(byte idx) => idx switch
        {
            0 => "mΩ",
            1 => "Ω",
            2 => "kΩ",
            3 => "MΩ",
            _ => idx.ToString()
        };
    }

    public class Thermistor : ComponentBase
    {
        public float RMin { get; set; }
        public float RMax { get; set; }
        public byte RUnitMin { get; set; }
        public byte RUnitMax { get; set; }

        public string BuildDescription()
            => $"Thermistor compared to points {FCard}-{FPin},{SCard}-{SPin} with {Tolerance}% tol, Min={RMin}{UnitIndexToText(RUnitMin)}, Max={RMax}{UnitIndexToText(RUnitMax)}";

        private static string UnitIndexToText(byte idx) => idx switch
        {
            0 => "mΩ",
            1 => "Ω",
            2 => "kΩ",
            3 => "MΩ",
            _ => idx.ToString()
        };
    }

    public class Diode : ComponentBase
    {
        public ushort Volt_mV { get; set; } // 예: 700mV

        public string BuildDescription()
            => $"Diode compared to points {FCard}-{FPin},{SCard}-{SPin} with {Tolerance}% tol, Vf={Volt_mV}mV";
    }

    public class Capacitor : ComponentBase
    {
        public float CValue { get; set; }
        public byte CUnit { get; set; } // 0=pF,1=nF,2=uF

        public string BuildDescription()
            => $"Capacitor compared to points {FCard}-{FPin},{SCard}-{SPin} with {Tolerance}% tol, C={CValue}{UnitIndexToText(CUnit)}";

        private static string UnitIndexToText(byte idx) => idx switch
        {
            0 => "pF",
            1 => "nF",
            2 => "uF",
            _ => idx.ToString()
        };
    }

    public class Custom : ComponentBase
    {
        public float Volt { get; set; }
        public byte CurrentIndex { get; set; } // cmbCustomCurrent index

        public string BuildDescription()
            => $"Custom component {FCard}-{FPin},{SCard}-{SPin} with {Tolerance}% tol, {Volt}V, {UnitIndexToText(CurrentIndex)}";


        private static string UnitIndexToText(byte idx) => idx switch
        {
            0 => "5uA",
            1 => "15uA",
            2 => "50uA",
            3 => "150uA",
            4 => "500uA",
            5 => "1.5mA",
            6 => "5mA",
            _ => idx.ToString()
        };

    }
}
