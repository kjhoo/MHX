// ✅ WinForms + ObjectListView : Component Add / Delete / Modify + Save/Load (NX3 JSON)
// - 타입별 UI 컨트롤 분리(필드 재할당 버그 제거)
// - Create/Update/Selection 완전 정리
// - nFile: components + 타입별 리스트 동기화(Add/Remove/Replace/Rebuild)
// - Newtonsoft.Json: 버전/호환/복구 포함 저장/로드
//
// 필요 NuGet:
// - BrightIdeasSoftware.ObjectListView
// - Newtonsoft.Json
//
// using: System; System.Collections.Generic; System.ComponentModel; System.Drawing; System.IO; System.Linq; System.Text.RegularExpressions; System.Windows.Forms;
// using BrightIdeasSoftware; using Newtonsoft.Json;

using BrightIdeasSoftware;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MHX
{
    public partial class Form1 : Form
    {
        // =========================
        // Data
        // =========================
        private nFile sf = new nFile();

        // =========================
        // UI Root (assume you have splitContainer named splitComponent)
        // =========================
        private ObjectListView olv;

        // Common
        private ComboBox cmbType;
        private TextBox txtName;
        private TextBox txtPointA;
        private TextBox txtPointB;
        private NumericUpDown numTol;

        private Button btnAdd, btnDelete, btnModify;
        private Button btnSave, btnLoad;

        // GroupBoxes
        private GroupBox grpWire, grpRes, grpTh, grpDiode, grpCap, grpCustom;

        // ---- Wire UI ----
        private TextBox txtWireColor;
        private NumericUpDown numWireR;
        private ComboBox cmbWireRUnit;

        // ---- Resistor UI ----
        private NumericUpDown numResR;
        private ComboBox cmbResRUnit;

        // ---- Thermistor UI ----
        private NumericUpDown numThMin;
        private NumericUpDown numThMax;
        private ComboBox cmbThMinUnit;
        private ComboBox cmbThMaxUnit;

        // ---- Diode UI ----
        private NumericUpDown numDiodeVf;

        // ---- Capacitor UI ----
        private NumericUpDown numCapC;
        private ComboBox cmbCapUnit;

        // ---- Custom UI ----
        private NumericUpDown numCustomVolt;
        private ComboBox cmbCustomCurrent;

        // =========================
        // Init
        // =========================

        private void InitComponentsUI()
        {
            // ----------- OLV -----------
            olv = new ObjectListView
            {
                Dock = DockStyle.Fill,


                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                HideSelection = false,
                MultiSelect = false


            };
            splitComponent.Panel1.Controls.Add(olv);

            olv.Columns.Add(new OLVColumn("Name", nameof(ComponentBase.Name)) { Width = 180 });
            olv.Columns.Add(new OLVColumn("Type", nameof(ComponentBase.ComponentType)) { Width = 110 });
            olv.Columns.Add(new OLVColumn("Point A", "") { Width = 110, AspectGetter = o => FormatPoint(((ComponentBase)o).FCard, ((ComponentBase)o).FPin) });
            olv.Columns.Add(new OLVColumn("Point B", "") { Width = 110, AspectGetter = o => FormatPoint(((ComponentBase)o).SCard, ((ComponentBase)o).SPin) });
            olv.Columns.Add(new OLVColumn("Description", nameof(ComponentBase.Description)) { Width = 700 });
            olv.Visible = false;
            olv.SelectedIndexChanged += Olv_SelectedIndexChanged;

            // ----------- Common inputs -----------
            int xL = 14, xR = 200, y = 18, dy = 34;

            splitComponent.Panel2.Controls.Add(MkLabel("Component", xL, y));
            cmbType = new ComboBox { Location = new Point(xR, y), Size = new Size(180, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "Wire", "Resistor", "Thermistor", "Diode", "Capacitor", "Custom" });
            cmbType.SelectedIndex = 0;
            cmbType.SelectedIndexChanged += (_, __) => ApplyTypeVisibility();
            splitComponent.Panel2.Controls.Add(cmbType);
            y += dy;

            splitComponent.Panel2.Controls.Add(MkLabel("Name", xL, y));
            txtName = new TextBox { Location = new Point(xR, y), Size = new Size(200, 26) };
            splitComponent.Panel2.Controls.Add(txtName);
            y += dy;

            splitComponent.Panel2.Controls.Add(MkLabel("Point A", xL, y));
            txtPointA = new TextBox { Location = new Point(xR, y), Size = new Size(120, 26), Text = "1-1" };
            splitComponent.Panel2.Controls.Add(txtPointA);
            y += dy;

            splitComponent.Panel2.Controls.Add(MkLabel("Point B", xL, y));
            txtPointB = new TextBox { Location = new Point(xR, y), Size = new Size(120, 26), Text = "1-2" };
            splitComponent.Panel2.Controls.Add(txtPointB);
            y += dy;

            splitComponent.Panel2.Controls.Add(MkLabel("Tolerance(%)", xL, y));
            numTol = new NumericUpDown { Location = new Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100, Value = 2 };
            splitComponent.Panel2.Controls.Add(numTol);
            y += dy + 6;

            // validation
            txtPointA.KeyPress += TxtBox_KeyPress_NumberOnlyDash;
            txtPointB.KeyPress += TxtBox_KeyPress_NumberOnlyDash;
            txtPointA.Validating += TxtPoint_Validating;
            txtPointB.Validating += TxtPoint_Validating;

            // ----------- GroupBoxes -----------
            int grpY = y;
            grpWire = new GroupBox { Text = "Wire Spec", Location = new Point(10, grpY), Size = new Size(420, 150) };
            grpRes = new GroupBox { Text = "Resistor Spec", Location = new Point(10, grpY), Size = new Size(420, 150) };
            grpTh = new GroupBox { Text = "Thermistor Spec", Location = new Point(10, grpY), Size = new Size(420, 150) };
            grpDiode = new GroupBox { Text = "Diode Spec", Location = new Point(10, grpY), Size = new Size(420, 150) };
            grpCap = new GroupBox { Text = "Capacitor Spec", Location = new Point(10, grpY), Size = new Size(420, 150) };
            grpCustom = new GroupBox { Text = "Custom Spec", Location = new Point(10, grpY), Size = new Size(420, 150) };

            splitComponent.Panel2.Controls.Add(grpWire);
            splitComponent.Panel2.Controls.Add(grpRes);
            splitComponent.Panel2.Controls.Add(grpTh);
            splitComponent.Panel2.Controls.Add(grpDiode);
            splitComponent.Panel2.Controls.Add(grpCap);
            splitComponent.Panel2.Controls.Add(grpCustom);

            BuildWireUI(grpWire);
            BuildResistorUI(grpRes);
            BuildThermistorUI(grpTh);
            BuildDiodeUI(grpDiode);
            BuildCapacitorUI(grpCap);
            BuildCustomUI(grpCustom);

            ApplyTypeVisibility();

            // ----------- Buttons -----------
            int btnY = grpY + 160;
            btnAdd = new Button { Text = "Add", Location = new Point(15, btnY), Size = new Size(90, 32) };
            btnDelete = new Button { Text = "Delete", Location = new Point(115, btnY), Size = new Size(90, 32) };
            btnModify = new Button { Text = "Modify", Location = new Point(215, btnY), Size = new Size(90, 32) };

            btnSave = new Button { Text = "Save(.nx3)", Location = new Point(15, btnY + 42), Size = new Size(140, 32) };
            btnLoad = new Button { Text = "Load(.nx3)", Location = new Point(165, btnY + 42), Size = new Size(140, 32) };

            splitComponent.Panel2.Controls.Add(btnAdd);
            splitComponent.Panel2.Controls.Add(btnDelete);
            splitComponent.Panel2.Controls.Add(btnModify);
            splitComponent.Panel2.Controls.Add(btnSave);
            splitComponent.Panel2.Controls.Add(btnLoad);

            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnModify.Click += BtnModify_Click;
            btnSave.Click += BtnSave_Click;
            btnLoad.Click += BtnLoad_Click;
        }

        private static Label MkLabel(string text, int x, int y)
            => new Label { Text = text, Location = new Point(x, y + 4), AutoSize = true };

        private void ApplyTypeVisibility()
        {
            string t = cmbType.Text;
            grpWire.Visible = (t == "Wire");
            grpRes.Visible = (t == "Resistor");
            grpTh.Visible = (t == "Thermistor");
            grpDiode.Visible = (t == "Diode");
            grpCap.Visible = (t == "Capacitor");
            grpCustom.Visible = (t == "Custom");
        }

        // =========================
        // Type UIs
        // =========================
        private void BuildWireUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28, dy = 34;

            grp.Controls.Add(MkLabel("Color", xL, y));
            txtWireColor = new TextBox { Location = new Point(xR, y), Size = new Size(160, 26), Text = "Red" };
            grp.Controls.Add(txtWireColor);
            y += dy;

            grp.Controls.Add(MkLabel("R Value", xL, y));
            numWireR = new NumericUpDown { Location = new Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 0 };
            grp.Controls.Add(numWireR);

            cmbWireRUnit = new ComboBox { Location = new Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbWireRUnit.Items.AddRange(new[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbWireRUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbWireRUnit);
        }

        private void BuildResistorUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28;

            grp.Controls.Add(MkLabel("R Value", xL, y));
            numResR = new NumericUpDown { Location = new Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numResR);

            cmbResRUnit = new ComboBox { Location = new Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbResRUnit.Items.AddRange(new[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbResRUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbResRUnit);
        }

        private void BuildThermistorUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28, dy = 34;

            grp.Controls.Add(MkLabel("Min R", xL, y));
            numThMin = new NumericUpDown { Location = new Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numThMin);

            cmbThMinUnit = new ComboBox { Location = new Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbThMinUnit.Items.AddRange(new[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbThMinUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbThMinUnit);

            y += dy;

            grp.Controls.Add(MkLabel("Max R", xL, y));
            numThMax = new NumericUpDown { Location = new Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 1000 };
            grp.Controls.Add(numThMax);

            cmbThMaxUnit = new ComboBox { Location = new Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbThMaxUnit.Items.AddRange(new[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbThMaxUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbThMaxUnit);
        }

        private void BuildDiodeUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28;

            grp.Controls.Add(MkLabel("Vf (mV)", xL, y));
            numDiodeVf = new NumericUpDown { Location = new Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 5000, Value = 700 };
            grp.Controls.Add(numDiodeVf);
        }

        private void BuildCapacitorUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28;

            grp.Controls.Add(MkLabel("C Value", xL, y));
            numCapC = new NumericUpDown { Location = new Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numCapC);

            cmbCapUnit = new ComboBox { Location = new Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCapUnit.Items.AddRange(new[] { "pF", "nF", "uF" });
            cmbCapUnit.SelectedIndex = 2;
            grp.Controls.Add(cmbCapUnit);
        }

        private void BuildCustomUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28, dy = 34;

            grp.Controls.Add(MkLabel("Volt (V)", xL, y));
            numCustomVolt = new NumericUpDown { Location = new Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 1000, DecimalPlaces = 2, Value = 1 };
            grp.Controls.Add(numCustomVolt);

            y += dy;

            grp.Controls.Add(MkLabel("Current", xL, y));
            cmbCustomCurrent = new ComboBox { Location = new Point(xR, y), Size = new Size(120, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCustomCurrent.Items.AddRange(new[] { "5uA", "15uA", "50uA", "150uA", "500uA", "1.5mA", "5mA" });
            cmbCustomCurrent.SelectedIndex = 6;
            grp.Controls.Add(cmbCustomCurrent);
        }

        // =========================
        // Add / Delete / Modify
        // =========================
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryReadCommon(out var name, out var fcard, out var fpin, out var scard, out var spin, out var tol))
                return;

            if (IsDuplicateName(name, ignore: null, out var nameErr))
            {
                MessageBox.Show(nameErr, "Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsPinConflictBothMustExist(fcard, fpin, scard, spin, ignore: null, out var pinErr))
            {
                MessageBox.Show(pinErr, "Pin Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ComponentBase created = CreateFromUI(cmbType.Text, name, fcard, fpin, scard, spin, tol);
            sf.AddComponent(created);
            RefreshList(select: created);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (olv.SelectedObject is not ComponentBase selected)
            {
                MessageBox.Show("삭제할 항목을 선택하세요.");
                return;
            }

            if (MessageBox.Show($"'{selected.Name}' 항목을 삭제하시겠습니까?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            sf.RemoveComponent(selected);
            RefreshList();
        }

        private void BtnModify_Click(object? sender, EventArgs e)
        {
            if (olv.SelectedObject is not ComponentBase selected)
            {
                MessageBox.Show("수정할 항목을 선택하세요.");
                return;
            }

            if (!TryReadCommon(out var name, out var fcard, out var fpin, out var scard, out var spin, out var tol))
                return;

            if (IsDuplicateName(name, ignore: selected, out var nameErr))
            {
                MessageBox.Show(nameErr, "Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsPinConflictBothMustExist(fcard, fpin, scard, spin, ignore: selected, out var pinErr))
            {
                MessageBox.Show(pinErr, "Pin Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newType = cmbType.Text;

            // 타입 동일: in-place update
            if (string.Equals(selected.ComponentType, newType, StringComparison.OrdinalIgnoreCase))
            {
                UpdateFromUI(selected, newType, name, fcard, fpin, scard, spin, tol);
                olv.RefreshObject(selected);
                return;
            }

            // 타입 변경: ReplaceComponent로 안전 교체
            var newObj = CreateFromUI(newType, name, fcard, fpin, scard, spin, tol);
            sf.ReplaceComponent(selected, newObj);

            RefreshList(select: newObj);
        }

        // =========================
        // Selection -> UI
        // =========================
        private void Olv_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (olv.SelectedObject is not ComponentBase obj) return;

            // set type (this will toggle group visibility)
            cmbType.SelectedItem = obj.ComponentType;

            // common
            txtName.Text = obj.Name ?? "";
            txtPointA.Text = FormatPoint(obj.FCard, obj.FPin);
            txtPointB.Text = FormatPoint(obj.SCard, obj.SPin);
            numTol.Value = SafeSetNumeric(numTol, obj.Tolerance);

            // type-specific
            switch (obj.ComponentType)
            {
                case "Wire":
                    txtWireColor.Text = obj.Color ?? "";
                    numWireR.Value = SafeSetNumeric(numWireR, obj.RValue);
                    cmbWireRUnit.SelectedIndex = ClampIndex(cmbWireRUnit, obj.UnitValue);
                    break;

                case "Resistor":
                    numResR.Value = SafeSetNumeric(numResR, obj.RValue);
                    cmbResRUnit.SelectedIndex = ClampIndex(cmbResRUnit, obj.UnitValue);
                    break;

                case "Thermistor":
                    numThMin.Value = SafeSetNumeric(numThMin, obj.RMin);
                    numThMax.Value = SafeSetNumeric(numThMax, obj.RMax);
                    cmbThMinUnit.SelectedIndex = ClampIndex(cmbThMinUnit, obj.RUnitMin);
                    cmbThMaxUnit.SelectedIndex = ClampIndex(cmbThMaxUnit, obj.RUnitMax);
                    break;

                case "Diode":
                    numDiodeVf.Value = SafeSetNumeric(numDiodeVf, obj.Volt);
                    break;

                case "Capacitor":
                    numCapC.Value = SafeSetNumeric(numCapC, obj.CValue);
                    cmbCapUnit.SelectedIndex = ClampIndex(cmbCapUnit, obj.UnitValue);
                    break;

                case "Custom":
                    numCustomVolt.Value = SafeSetNumeric(numCustomVolt, obj.Volt);
                    cmbCustomCurrent.SelectedIndex = ClampIndex(cmbCustomCurrent, obj.UnitValue);
                    break;
            }
        }

        private static decimal SafeSetNumeric(NumericUpDown n, float v)
        {
            decimal d = (decimal)v;
            if (d < n.Minimum) return n.Minimum;
            if (d > n.Maximum) return n.Maximum;
            return d;
        }
        private static decimal SafeSetNumeric(NumericUpDown n, ushort v)
        {
            decimal d = v;
            if (d < n.Minimum) return n.Minimum;
            if (d > n.Maximum) return n.Maximum;
            return d;
        }
        private static decimal SafeSetNumeric(NumericUpDown n, byte v)
        {
            decimal d = v;
            if (d < n.Minimum) return n.Minimum;
            if (d > n.Maximum) return n.Maximum;
            return d;
        }
        private static int ClampIndex(ComboBox cb, byte idx)
        {
            if (cb.Items.Count <= 0) return -1;
            if (idx < 0) return 0;
            if (idx >= cb.Items.Count) return cb.Items.Count - 1;
            return idx;
        }

        // =========================
        // Create / Update
        // =========================
        private ComponentBase CreateFromUI(string type, string name, ushort fcard, ushort fpin, ushort scard, ushort spin, byte tol)
        {
            var c = new ComponentBase
            {
                Name = name,
                ComponentType = type,
                FCard = fcard,
                FPin = fpin,
                SCard = scard,
                SPin = spin,
                Tolerance = tol
            };

            switch (type)
            {
                case "Wire":
                    c.Color = (txtWireColor.Text ?? "").Trim();
                    c.RValue = (float)numWireR.Value;
                    c.UnitValue = (byte)cmbWireRUnit.SelectedIndex;
                    break;

                case "Resistor":
                    c.RValue = (float)numResR.Value;
                    c.UnitValue = (byte)cmbResRUnit.SelectedIndex;
                    break;

                case "Thermistor":
                    c.RMin = (float)numThMin.Value;
                    c.RMax = (float)numThMax.Value;
                    c.RUnitMin = (byte)cmbThMinUnit.SelectedIndex;
                    c.RUnitMax = (byte)cmbThMaxUnit.SelectedIndex;
                    break;

                case "Diode":
                    c.Volt = (ushort)numDiodeVf.Value; // mV
                    break;

                case "Capacitor":
                    c.CValue = (float)numCapC.Value;
                    c.UnitValue = (byte)cmbCapUnit.SelectedIndex;
                    break;

                case "Custom":
                default:
                    c.Volt = (float)numCustomVolt.Value;
                    c.UnitValue = (byte)cmbCustomCurrent.SelectedIndex;
                    break;
            }

            c.Description = c.BuildDescription(c.ComponentType);
            return c;
        }

        private void UpdateFromUI(ComponentBase target, string type, string name, ushort fcard, ushort fpin, ushort scard, ushort spin, byte tol)
        {
            // 타입 동일일 때만 호출(타입 변경은 Replace에서 처리)
            target.Name = name;
            target.FCard = fcard; target.FPin = fpin;
            target.SCard = scard; target.SPin = spin;
            target.Tolerance = tol;

            switch (type)
            {
                case "Wire":
                    target.Color = (txtWireColor.Text ?? "").Trim();
                    target.RValue = (float)numWireR.Value;
                    target.UnitValue = (byte)cmbWireRUnit.SelectedIndex;
                    break;

                case "Resistor":
                    target.RValue = (float)numResR.Value;
                    target.UnitValue = (byte)cmbResRUnit.SelectedIndex;
                    break;

                case "Thermistor":
                    target.RMin = (float)numThMin.Value;
                    target.RMax = (float)numThMax.Value;
                    target.RUnitMin = (byte)cmbThMinUnit.SelectedIndex;
                    target.RUnitMax = (byte)cmbThMaxUnit.SelectedIndex;
                    break;

                case "Diode":
                    target.Volt = (ushort)numDiodeVf.Value;
                    break;

                case "Capacitor":
                    target.CValue = (float)numCapC.Value;
                    target.UnitValue = (byte)cmbCapUnit.SelectedIndex;
                    break;

                case "Custom":
                    target.Volt = (float)numCustomVolt.Value;
                    target.UnitValue = (byte)cmbCustomCurrent.SelectedIndex;
                    break;
            }

            target.Description = target.BuildDescription(type);
        }

        // =========================
        // Refresh
        // =========================
        private void RefreshList(ComponentBase? select = null)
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
            finally { olv.EndUpdate(); }
        }

        private static string FormatPoint(ushort card, ushort pin) => $"{card}-{pin}";

        // =========================
        // Common Input
        // =========================
        private bool TryReadCommon(out string name, out ushort fcard, out ushort fpin, out ushort scard, out ushort spin, out byte tol)
        {
            name = (txtName.Text ?? "").Trim();
            fcard = fpin = scard = spin = 0;
            tol = 0;

            if (name.Length == 0)
            {
                MessageBox.Show("Name is empty.");
                return false;
            }

            if (!TryParseXxxPp(txtPointA.Text, out fcard, out fpin) ||
                !TryParseXxxPp(txtPointB.Text, out scard, out spin))
            {
                MessageBox.Show("Point 형식이 올바르지 않습니다. (예: 12-5 / 범위: 1~512-1~64)");
                return false;
            }

            if (fcard == scard && fpin == spin)
            {
                MessageBox.Show("Point A와 Point B는 같을 수 없습니다.");
                return false;
            }

            tol = (byte)numTol.Value;
            return true;
        }

        // =========================
        // Duplicate / Pin conflict
        // =========================
        private bool IsDuplicateName(string newName, ComponentBase? ignore, out string msg)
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

        // ✅ “두 쌍 모두 중복되는 경우만” 오류 처리 (요청하셨던 로직)
        // - 새 First(newFCard-newFPin)가 기존 어떤 컴포넌트의 (First/Second)와 겹치는지 탐색
        // - 새 Second(newSCard-newSPin)도 동일하게 탐색
        // - 둘 다 발견되면 true (둘 중 하나만 발견되면 false)
        private bool IsPinConflictBothMustExist(ushort newFCard, ushort newFPin, ushort newSCard, ushort newSPin,
            ComponentBase? ignore, out string msg)
        {
            msg = "";

            bool firstConflict = false;
            bool secondConflict = false;

            ComponentBase? firstOwner = null;
            ComponentBase? secondOwner = null;

            foreach (var c in sf.components)
            {
                if (c == null) continue;
                if (ReferenceEquals(c, ignore)) continue;

                // 기존 point들
                ushort fc = c.FCard, fp = c.FPin;
                ushort sc = c.SCard, sp = c.SPin;

                // 새 First가 기존 어떤 점(First/Second)이든 사용 중이면 firstConflict
                if (!firstConflict &&
                    ((fc == newFCard && fp == newFPin) || (sc == newFCard && sp == newFPin)))
                {
                    firstConflict = true;
                    firstOwner = c;
                }

                // 새 Second가 기존 어떤 점(First/Second)이든 사용 중이면 secondConflict
                if (!secondConflict &&
                    ((fc == newSCard && fp == newSPin) || (sc == newSCard && sp == newSPin)))
                {
                    secondConflict = true;
                    secondOwner = c;
                }

                if (firstConflict && secondConflict)
                {
                    msg =
                        $"쌍 중복 오류(두 쌍 모두 사용 중):\n" +
                        $"First {newFCard}-{newFPin} → {firstOwner?.Name} ({firstOwner?.ComponentType})\n" +
                        $"Second {newSCard}-{newSPin} → {secondOwner?.Name} ({secondOwner?.ComponentType})";
                    return true;
                }
            }

            return false;
        }

        // =========================
        // Parsing / Validation
        // =========================
        public bool TryParseXxxPp(string input, out ushort xxx, out ushort pp)
        {
            xxx = 0; pp = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;

            var match = Regex.Match(input.Trim(), @"^(\d{1,3})-(\d{1,2})$");
            if (!match.Success) return false;

            if (!ushort.TryParse(match.Groups[1].Value, out xxx)) return false;
            if (!ushort.TryParse(match.Groups[2].Value, out pp)) return false;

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

        // =========================
        // Save / Load (NX3 JSON)
        // =========================
        private sealed class Nx3Document
        {
            public int FileFormatVersion { get; set; } = 1;
            public DateTime SavedAt { get; set; } = DateTime.Now;
            public nFile Data { get; set; } = new nFile();
        }

        private static readonly JsonSerializerSettings Nx3JsonSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore,
            DefaultValueHandling = DefaultValueHandling.Populate,
            MissingMemberHandling = MissingMemberHandling.Ignore,
            ObjectCreationHandling = ObjectCreationHandling.Replace
        };

        private string GetDefaultDataDir()
        {
            // 시스템 드라이브 기준 저장 폴더 (사용자 요구사항 반영)
            var systemDrive = Path.GetPathRoot(Environment.SystemDirectory) ?? @"C:\";
            var dataDir = Path.Combine(systemDrive, "PinToPIn", "HT300NX", "Data");
            Directory.CreateDirectory(dataDir);
            return dataDir;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                InitialDirectory = GetDefaultDataDir(),
                Filter = "Wire net file (*.nx3)|*.nx3",
                DefaultExt = "nx3",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = string.IsNullOrWhiteSpace(sf.fileName) ? "wire.net.nx3" : Path.GetFileName(sf.fileName)
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var doc = new Nx3Document
                {
                    FileFormatVersion = 1,
                    SavedAt = DateTime.Now,
                    Data = sf
                };

                string json = JsonConvert.SerializeObject(doc, Nx3JsonSettings);
                File.WriteAllText(sfd.FileName, json);

                sf.fileName = sfd.FileName;
                MessageBox.Show("저장 완료");
            }
            catch (Exception ex)
            {
                MessageBox.Show("저장 실패: " + ex.Message);
            }
        }

        private void BtnLoad_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                InitialDirectory = GetDefaultDataDir(),
                Filter = "Wire net file (*.nx3)|*.nx3",
                Multiselect = false
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string json = File.ReadAllText(ofd.FileName);
                var doc = JsonConvert.DeserializeObject<Nx3Document>(json, Nx3JsonSettings);

                if (doc?.Data == null)
                {
                    MessageBox.Show("NX3(JSON) 파일 내용이 비어있습니다.");
                    return;
                }

                sf = doc.Data;
                sf.fileName = ofd.FileName;

                // ★ 로드 후 타입별 리스트 복구
                sf.RebuildTypedListsFromComponents();

                RefreshList();
                MessageBox.Show("로드 완료");
            }
            catch (JsonException je)
            {
                MessageBox.Show("NX3(JSON) 파싱 오류: " + je.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("로드 실패: " + ex.Message);
            }
        }
    }

    // ============================================================
    // Data container
    // ============================================================
    public class nFile
    {
        public string ExcelFileName;
        public string fileName;
        public uint countTotal;
        public int id;

        // ✅ JSON 안정성을 위해 set 가능 권장
        public List<ComponentBase> components { get; set; } = new List<ComponentBase>();

        // 타입별 리스트(기존 유지)
        public List<ComponentBase> thlist { get; } = new List<ComponentBase>();   // Thermistor
        public List<ComponentBase> rlist { get; } = new List<ComponentBase>();    // Resistor
        public List<ComponentBase> dlist { get; } = new List<ComponentBase>();    // Diode
        public List<ComponentBase> clist { get; } = new List<ComponentBase>();    // Capacitor
        public List<ComponentBase> culist { get; } = new List<ComponentBase>();   // Custom
        public List<ComponentBase> wlist { get; } = new List<ComponentBase>();    // Wire

        public void AddComponent(ComponentBase comp)
        {
            if (comp == null) throw new ArgumentNullException(nameof(comp));
            components.Add(comp);
            AddToTypedOnly(comp);
        }

        public bool RemoveComponent(ComponentBase comp)
        {
            if (comp == null) return false;

            bool removedAny = false;
            removedAny |= components.Remove(comp);
            removedAny |= RemoveFromTypedOnly(comp);

            return removedAny;
        }

        // 타입 변경 포함 교체(통합 + 타입별 동기화)
        public void ReplaceComponent(ComponentBase oldComp, ComponentBase newComp)
        {
            if (oldComp == null) throw new ArgumentNullException(nameof(oldComp));
            if (newComp == null) throw new ArgumentNullException(nameof(newComp));

            int idx = components.IndexOf(oldComp);
            if (idx < 0)
            {
                AddComponent(newComp);
                return;
            }

            RemoveFromTypedOnly(oldComp);
            components[idx] = newComp;
            AddToTypedOnly(newComp);
        }

        private bool RemoveFromTypedOnly(ComponentBase comp)
        {
            bool removed = false;
            switch (comp.ComponentType)
            {
                case "Thermistor": removed |= thlist.Remove(comp); break;
                case "Resistor": removed |= rlist.Remove(comp); break;
                case "Diode": removed |= dlist.Remove(comp); break;
                case "Capacitor": removed |= clist.Remove(comp); break;
                case "Custom": removed |= culist.Remove(comp); break;
                case "Wire": removed |= wlist.Remove(comp); break;
            }
            return removed;
        }

        private void AddToTypedOnly(ComponentBase comp)
        {
            switch (comp.ComponentType)
            {
                case "Thermistor": thlist.Add(comp); break;
                case "Resistor": rlist.Add(comp); break;
                case "Diode": dlist.Add(comp); break;
                case "Capacitor": clist.Add(comp); break;
                case "Custom": culist.Add(comp); break;
                case "Wire": wlist.Add(comp); break;
                default:
                    throw new NotSupportedException($"Unsupported component type: {comp.ComponentType}");
            }
        }

        public void RebuildTypedListsFromComponents()
        {
            thlist.Clear(); rlist.Clear(); dlist.Clear(); clist.Clear(); culist.Clear(); wlist.Clear();
            if (components == null) components = new List<ComponentBase>();

            foreach (var c in components)
            {
                if (c == null) continue;
                AddToTypedOnly(c);
            }
        }
    }

    // ============================================================
    // Component model (single class)
    // ============================================================
    public class ComponentBase
    {
        public string Name { get; set; } = "";
        public string ComponentType { get; set; } = "";

        public ushort FCard { get; set; }
        public ushort FPin { get; set; }
        public ushort SCard { get; set; }
        public ushort SPin { get; set; }

        public byte Tolerance { get; set; }

        // Wire/Resistor
        public float RValue { get; set; }
        public byte UnitValue { get; set; } // R: 0=mΩ,1=Ω,2=kΩ,3=MΩ / Cap: 0=pF,1=nF,2=uF / Custom: current index
        public string Color { get; set; } = "";

        // Thermistor
        public float RMin { get; set; }
        public float RMax { get; set; }
        public byte RUnitMin { get; set; }
        public byte RUnitMax { get; set; }

        // Diode/Custom
        public float Volt { get; set; } // Diode: mV, Custom: V

        // Capacitor
        public float CValue { get; set; }

        public string Description { get; set; } = "";

        public string BuildDescription(string type)
        {
            switch (type)
            {
                case "Wire":
                    return $"Wire {FCard}-{FPin} <-> {SCard}-{SPin}, Color={Color}, R={RValue}{BuildUnit("WireR", UnitValue)}, Tol={Tolerance}%";

                case "Resistor":
                    return $"Resistor {FCard}-{FPin},{SCard}-{SPin}, Tol={Tolerance}%, R={RValue}{BuildUnit("WireR", UnitValue)}";

                case "Thermistor":
                    return $"Thermistor {FCard}-{FPin},{SCard}-{SPin}, Tol={Tolerance}%, Min={RMin}{BuildUnit("WireR", RUnitMin)}, Max={RMax}{BuildUnit("WireR", RUnitMax)}";

                case "Diode":
                    return $"Diode {FCard}-{FPin},{SCard}-{SPin}, Tol={Tolerance}%, Vf={Volt}mV";

                case "Capacitor":
                    return $"Capacitor {FCard}-{FPin},{SCard}-{SPin}, Tol={Tolerance}%, C={CValue}{BuildUnit("Cap", UnitValue)}";

                case "Custom":
                    return $"Custom {FCard}-{FPin},{SCard}-{SPin}, Tol={Tolerance}%, V={Volt}V, I={BuildUnit("CustomI", UnitValue)}";

                default:
                    return "";
            }
        }

        public string BuildUnit(string kind, byte idx)
        {
            if (kind == "WireR")
            {
                return idx switch
                {
                    0 => "mΩ",
                    1 => "Ω",
                    2 => "kΩ",
                    3 => "MΩ",
                    _ => idx.ToString()
                };
            }

            if (kind == "Cap")
            {
                return idx switch
                {
                    0 => "pF",
                    1 => "nF",
                    2 => "uF",
                    _ => idx.ToString()
                };
            }

            if (kind == "CustomI")
            {
                return idx switch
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

            return idx.ToString();
        }
    }


    // ============================================================
    // Components
    // ============================================================

    public class Resistor
    {

        string Name { get; set; }
        string ComponentType { get; set; }
        ushort FCard { get; set; }
        ushort FPin { get; set; }
        ushort SCard { get; set; }
        ushort SPin { get; set; }
        byte Tolerance { get; set; }


        public float RValue { get; set; }
        public byte RUnitValue { get; set; } // 0=mΩ,1=Ω,2=kΩ,3=MΩ
        public float RValueHi { get; set; }
        public byte RUnitValueHi { get; set; } // 0=mΩ,1=Ω,2=kΩ,3=MΩ
        public float RValueLo { get; set; }
        public byte RUnitValueLo { get; set; } // 0=mΩ,1=Ω,2=kΩ,3=MΩ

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

    public class Thermistor 
    {

        string Name { get; set; }
        string ComponentType { get; set; }
        ushort FCard { get; set; }
        ushort FPin { get; set; }
        ushort SCard { get; set; }
        ushort SPin { get; set; }
        byte Tolerance { get; set; }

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

    public class Diode 
    {
        string Name { get; set; }
        string ComponentType { get; set; }
        ushort FCard { get; set; }
        ushort FPin { get; set; }
        ushort SCard { get; set; }
        ushort SPin { get; set; }
        byte Tolerance { get; set; }


        public ushort Volt_mV { get; set; } // 예: 700mV
        public string BuildDescription()
            => $"Diode compared to points {FCard}-{FPin},{SCard}-{SPin} with {Tolerance}% tol, Vf={Volt_mV}mV";
    }

    public class Capacitor 
    {
        string Name { get; set; }
        string ComponentType { get; set; }
        ushort FCard { get; set; }
        ushort FPin { get; set; }
        ushort SCard { get; set; }
        ushort SPin { get; set; }
        byte Tolerance { get; set; }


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

    public class Custom 
    {
        string Name { get; set; }
        string ComponentType { get; set; }
        ushort FCard { get; set; }
        ushort FPin { get; set; }
        ushort SCard { get; set; }
        ushort SPin { get; set; }
        byte Tolerance { get; set; }


        public float Volt_mV { get; set; }
        public byte CurrentIndex { get; set; } // cmbCustomCurrent index
        public string BuildDescription()
            => $"Custom component {FCard}-{FPin},{SCard}-{SPin} with {Tolerance}% tol, {Volt_mV}mV, {UnitIndexToText(CurrentIndex)}";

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