// ✅ WinForms + ObjectListView : Component Add / Delete / Modify + Save/Load (NX3 JSON)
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

using DocumentFormat.OpenXml.Drawing;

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
        private nFile sfReceive = new nFile();

        // =========================
        // UI Root (assume you have splitContainer named splitComponent)
        // =========================
        private ObjectListView olv;

        // Common
        private ComboBox cmbType;
        private TextBox txtName;
        private TextBox txtPointA;
        private TextBox txtPointB;
        private TextBox txtMsgErr;

        private NumericUpDown numTol;

        private Button btnAdd, btnDelete, btnModify;
        private Button btnSave, btnLoad, btnClear;

        private Button btnRun, btnStop;

        // GroupBoxes
        private GroupBox grpComponent, grpWire, grpRes, grpTh, grpDiode, grpCap, grpCustom, grpRigntButton, grpList;

        // ---- Wire UI ----
        private TextBox txtWireColor;
        private NumericUpDown numWireR;
        private ComboBox cmbWireRUnit;

        // ---- Resistor UI ----
        private NumericUpDown numResR;
        private ComboBox cmbResRUnit;
        private CheckBox chkkelvin;

        // ---- Thermistor UI ----
        private NumericUpDown numThMin;
        private NumericUpDown numThMax;
        private ComboBox cmbThMinUnit;
        private ComboBox cmbThMaxUnit;
        private CheckBox chkReference;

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
            grpList = new GroupBox();
            grpList.Dock = DockStyle.Fill;
            //    grpList.Text = "ttttttttttttttt;";
            splitComponent.Panel1.Controls.Add(grpList);
            // ----------- OLV -----------

            grpComponent = new GroupBox();
            grpComponent.Height = 400;
            grpComponent.Dock = DockStyle.Top;
            splitComponent.Panel2.Controls.Add(grpComponent);

            // ----------- Common inputs -----------
            int xL = 14, xR = 200, y = 18, dy = 24;

            grpComponent.Controls.Add(MkLabel("Component", xL, y));
            cmbType = new ComboBox { Location = new System.Drawing.Point(xR, y), Size = new Size(180, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "Wire", "Resistor", "Thermistor", "Diode", "Capacitor", "Custom" });
            cmbType.SelectedIndex = 0;
            cmbType.SelectedIndexChanged += (_, __) => ApplyTypeVisibility();
            grpComponent.Controls.Add(cmbType);
            y += dy;

            grpComponent.Controls.Add(MkLabel("Name", xL, y));
            txtName = new TextBox { Location = new System.Drawing.Point(xR, y), Size = new Size(200, 26) };
            grpComponent.Controls.Add(txtName);
            y += dy;

            grpComponent.Controls.Add(MkLabel("Point A", xL, y));
            txtPointA = new TextBox { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Text = "1-1" };
            grpComponent.Controls.Add(txtPointA);
            y += dy;

            grpComponent.Controls.Add(MkLabel("Point B", xL, y));
            txtPointB = new TextBox { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Text = "1-2" };
            grpComponent.Controls.Add(txtPointB);
            y += dy;

            grpComponent.Controls.Add(MkLabel("Tolerance(%)", xL, y));
            numTol = new NumericUpDown { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100, Value = 2 };
            grpComponent.Controls.Add(numTol);
            y += dy + 6;

            // validation
            txtPointA.KeyPress += TxtBox_KeyPress_NumberOnlyDash;
            txtPointB.KeyPress += TxtBox_KeyPress_NumberOnlyDash;
            txtPointA.Validating += TxtPoint_Validating;
            txtPointB.Validating += TxtPoint_Validating;

            // ----------- GroupBoxes -----------
            int grpY = y;
            grpWire = new GroupBox { Text = "Wire Spec", Location = new System.Drawing.Point(10, grpY), Size = new Size(420, 150) };
            grpRes = new GroupBox { Text = "Resistor Spec", Location = new System.Drawing.Point(10, grpY), Size = new Size(420, 150) };
            grpTh = new GroupBox { Text = "Thermistor Spec", Location = new System.Drawing.Point(10, grpY), Size = new Size(420, 150) };
            grpDiode = new GroupBox { Text = "Diode Spec", Location = new System.Drawing.Point(10, grpY), Size = new Size(420, 150) };
            grpCap = new GroupBox { Text = "Capacitor Spec", Location = new System.Drawing.Point(10, grpY), Size = new Size(420, 150) };
            grpCustom = new GroupBox { Text = "Custom Spec", Location = new System.Drawing.Point(10, grpY), Size = new Size(420, 150) };
            grpComponent.Controls.Add(grpWire);
            grpComponent.Controls.Add(grpRes);
            grpComponent.Controls.Add(grpTh);
            grpComponent.Controls.Add(grpDiode);
            grpComponent.Controls.Add(grpCap);
            grpComponent.Controls.Add(grpCustom);

            BuildWireUI(grpWire);
            BuildResistorUI(grpRes);
            BuildThermistorUI(grpTh);
            BuildDiodeUI(grpDiode);
            BuildCapacitorUI(grpCap);
            BuildCustomUI(grpCustom);
             
            ApplyTypeVisibility();

            // ----------- Buttons -----------
            int btnY = grpY + 160;
            btnAdd = new Button { Text = "Add", Location = new System.Drawing.Point(15, btnY), Size = new Size(90, 32) };
            btnDelete = new Button { Text = "Delete", Location = new System.Drawing.Point(115, btnY), Size = new Size(90, 32) };
            btnModify = new Button { Text = "Modify", Location = new System.Drawing.Point(215, btnY), Size = new Size(90, 32) };
            btnClear = new Button { Text = "Clear", Location = new System.Drawing.Point(315, btnY), Size = new Size(90, 32) };

            grpComponent.Controls.Add(btnAdd);
            grpComponent.Controls.Add(btnDelete);
            grpComponent.Controls.Add(btnModify);
            grpComponent.Controls.Add(btnClear);

            UserRunUI();

            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnModify.Click += BtnModify_Click;
            btnSave.Click += BtnSave_Click;
            btnLoad.Click += BtnLoad_Click;
            btnClear.Click += btnClear_Click;
            btnRun.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
        }



        private void UserRunUI()
        {
            txtMsgErr = new TextBox
            {
                Dock = DockStyle.Top,
                Size = new Size(950, 100),
                Text = "Wire List",
                Font = new Font("맑은 고딕", 48, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Center
            };

            olv = new ObjectListView
            {
                Dock = DockStyle.Bottom,
                //   Location = new Point(0, 105),
                Size = new Size(950, 690),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                HideSelection = false,
                MultiSelect = false
            };

            olv.Columns.Add(new OLVColumn("Name", nameof(ComponentBase.Name)) { Width = 100 });
            olv.Columns.Add(new OLVColumn("Type", nameof(ComponentBase.ComponentType)) { Width = 100 });
            olv.Columns.Add(new OLVColumn("Point A", "") { Width = 100, AspectGetter = o => FormatPoint(((ComponentBase)o).FCard, ((ComponentBase)o).FPin) });
            olv.Columns.Add(new OLVColumn("Point B", "") { Width = 100, AspectGetter = o => FormatPoint(((ComponentBase)o).SCard, ((ComponentBase)o).SPin) });
            olv.Columns.Add(new OLVColumn("Description", nameof(ComponentBase.Description)) { Width = 400 });
            olv.Columns.Add(new OLVColumn("TestResult", nameof(ComponentBase.TestResult)) { Width = 200 });
            //  olv.Visible = false;
            olv.SelectedIndexChanged += Olv_SelectedIndexChanged;

            // 결과에 따른 행 색상 지정
            olv.FormatRow += (sender, e) =>
            {
                if (e.Model is ComponentBase comp)
                {
                    switch (comp.TestResult)
                    {
                        case "Pass":
                            e.Item.BackColor = System.Drawing.Color.Green;
                            e.Item.ForeColor = System.Drawing.Color.White;
                            break;
                        case "Fail":
                        case "Open":
                            e.Item.BackColor = System.Drawing.Color.Red;
                            e.Item.ForeColor = System.Drawing.Color.White;
                            break;
                        default:
                            e.Item.BackColor = System.Drawing.Color.White;
                            e.Item.ForeColor = System.Drawing.Color.Black;
                            break;
                    }
                }
            };

            grpList.Controls.Add(txtMsgErr);
            grpList.Controls.Add(olv);

            grpRigntButton = new GroupBox();
           // grpRigntButton.Text = "Actions";
            grpRigntButton.Dock = DockStyle.Bottom;
            grpRigntButton.Height = 350;
            splitComponent.Panel2.Controls.Add(grpRigntButton);



            int grpY = 0;
            int btnY = grpY + 160;

            btnSave = new Button { Text = "File Save", Location = new System.Drawing.Point(15, btnY + 42), Size = new Size(140, 50) };
            btnLoad = new Button { Text = "File Load", Location = new System.Drawing.Point(165, btnY + 42), Size = new Size(140, 50) };

            grpY = 50;
            btnY = grpY + 160;
            btnRun = new Button { Text = "Start", Location = new System.Drawing.Point(15, btnY + 42), Size = new Size(140, 50) };
            btnStop = new Button { Text = "Stop", Location = new System.Drawing.Point(165, btnY + 42), Size = new Size(140, 50) };

            grpRigntButton.Controls.Add(btnSave);
            grpRigntButton.Controls.Add(btnLoad);
            grpRigntButton.Controls.Add(btnRun);
            grpRigntButton.Controls.Add(btnStop);
        }

        private void ProcDev()
        {
            btnClear.Visible = true;
         //   btnSave.Visible = false;
         //   btnLoad.Visible = false;
         //   btnRun.Visible = false;
         //   btnStop.Visible = false;
            txtMsg.Visible = true;

            grpRigntButton.Visible = false;
        }


        private void Usermode()
        {
            btnClear.Visible = false;
          //  btnSave.Visible = true;
          //  btnLoad.Visible = true;
          //  btnRun.Visible = true;
          //  btnStop.Visible = true;


            txtMsg.Visible = false;


            grpRigntButton.Visible = true;
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtMsg.Clear();
        //    sf.components.Clear();
        //    sf.RebuildTypedListsFromComponents();
         //   RefreshList();
        }

        private static Label MkLabel(string text, int x, int y)
            => new Label { Text = text, Location = new System.Drawing.Point(x, y + 4), AutoSize = true };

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
            txtWireColor = new TextBox { Location = new System.Drawing.Point(xR, y), Size = new Size(160, 26), Text = "Red" };
            grp.Controls.Add(txtWireColor);
            y += dy;

            grp.Controls.Add(MkLabel("R Value", xL, y));
            numWireR = new NumericUpDown { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 0 };
            grp.Controls.Add(numWireR);

            cmbWireRUnit = new ComboBox { Location = new System.Drawing.Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbWireRUnit.Items.AddRange(new[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbWireRUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbWireRUnit);
        }

        private void BuildResistorUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28;

            grp.Controls.Add(MkLabel("R Value", xL, y));
            numResR = new NumericUpDown { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numResR);

            cmbResRUnit = new ComboBox { Location = new System.Drawing.Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbResRUnit.Items.AddRange(new[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbResRUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbResRUnit);

            chkkelvin = new CheckBox { Location = new System.Drawing.Point(xR, y + 34), Size = new Size(200, 26), Text = "Kelvin connection (4-wire)" };
            grp.Controls.Add(chkkelvin);

        }

        private void BuildThermistorUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28, dy = 34;

            grp.Controls.Add(MkLabel("Min R", xL, y));
            numThMin = new NumericUpDown { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numThMin);

            cmbThMinUnit = new ComboBox { Location = new System.Drawing.Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbThMinUnit.Items.AddRange(new[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbThMinUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbThMinUnit);

            y += dy;

            grp.Controls.Add(MkLabel("Max R", xL, y));
            numThMax = new NumericUpDown { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 1000 };
            grp.Controls.Add(numThMax);

            cmbThMaxUnit = new ComboBox { Location = new System.Drawing.Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbThMaxUnit.Items.AddRange(new[] { "mΩ", "Ω", "kΩ", "MΩ" });
            cmbThMaxUnit.SelectedIndex = 1;
            grp.Controls.Add(cmbThMaxUnit);

            chkReference = new CheckBox { Location = new System.Drawing.Point(xR, y + 34), Size = new Size(200, 26), Text = "Reference thermistor" };
            grp.Controls.Add(chkReference);


        }

        private void BuildDiodeUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28;

            grp.Controls.Add(MkLabel("Vf (mV)", xL, y));
            numDiodeVf = new NumericUpDown { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 5000, Value = 700 };
            grp.Controls.Add(numDiodeVf);
        }

        private void BuildCapacitorUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28;

            grp.Controls.Add(MkLabel("C Value", xL, y));
            numCapC = new NumericUpDown { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Value = 100 };
            grp.Controls.Add(numCapC);

            cmbCapUnit = new ComboBox { Location = new System.Drawing.Point(xR + 130, y), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCapUnit.Items.AddRange(new[] { "pF", "nF", "uF" });
            cmbCapUnit.SelectedIndex = 2;
            grp.Controls.Add(cmbCapUnit);
        }

        private void BuildCustomUI(GroupBox grp)
        {
            int xL = 12, xR = 160, y = 28, dy = 34;

            grp.Controls.Add(MkLabel("Volt (V)", xL, y));
            numCustomVolt = new NumericUpDown { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), Minimum = 0, Maximum = 1000, DecimalPlaces = 2, Value = 1 };
            grp.Controls.Add(numCustomVolt);

            y += dy;

            grp.Controls.Add(MkLabel("Current", xL, y));
            cmbCustomCurrent = new ComboBox { Location = new System.Drawing.Point(xR, y), Size = new Size(120, 26), DropDownStyle = ComboBoxStyle.DropDownList };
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
            switch (obj)
            {
                case Wire w:
                    txtWireColor.Text = w.WireColor ?? "";
                    numWireR.Value = SafeSetNumeric(numWireR, w.RValue);
                    cmbWireRUnit.SelectedIndex = ClampIndex(cmbWireRUnit, w.UnitValue);
                    break;

                case Resistor r:
                    numResR.Value = SafeSetNumeric(numResR, r.RValue);
                    cmbResRUnit.SelectedIndex = ClampIndex(cmbResRUnit, r.UnitValue);
                    chkkelvin.Checked = (r.kelvin != 0);
                    break;

                case Thermistor t:
                    numThMin.Value = SafeSetNumeric(numThMin, t.RMin);
                    numThMax.Value = SafeSetNumeric(numThMax, t.RMax);
                    cmbThMinUnit.SelectedIndex = ClampIndex(cmbThMinUnit, t.RUnitMin);
                    cmbThMaxUnit.SelectedIndex = ClampIndex(cmbThMaxUnit, t.RUnitMax);

                    chkReference.Checked = (t.Reference != 0);
                  //  t.Reference = (byte)(chkReference.Checked ? 1 : 0);

                    break;

                case Diode d:
                    numDiodeVf.Value = SafeSetNumeric(numDiodeVf, d.Vf_mV);
                    break;

                case Capacitor cap:
                    numCapC.Value = SafeSetNumeric(numCapC, cap.CValue);
                    cmbCapUnit.SelectedIndex = ClampIndex(cmbCapUnit, cap.UnitValue);
                    break;

                case Custom cu:
                    numCustomVolt.Value = SafeSetNumeric(numCustomVolt, cu.Volt);
                    cmbCustomCurrent.SelectedIndex = ClampIndex(cmbCustomCurrent, cu.CurrentIndex);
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

        private static decimal SafeSetNumeric(NumericUpDown n, byte v)
        {
            decimal d = v;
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
        private static int ClampIndex(ComboBox cb, byte idx)
        {
            if (cb.Items.Count <= 0) return -1;
            if (idx >= cb.Items.Count) return cb.Items.Count - 1;
            return idx;
        }

        // =========================
        // Create / Update
        // =========================
        private ComponentBase CreateFromUI(string type, string name, byte fcard, byte fpin, byte scard, byte spin, byte tol)
        {
            ComponentBase c = type switch
            {
                "Wire" => new Wire(),
                "Resistor" => new Resistor(),
                "Thermistor" => new Thermistor(),
                "Diode" => new Diode(),
                "Capacitor" => new Capacitor(),
                "Custom" => new Custom(),
                _ => new Custom()
            };

            // common
            c.Name = name;
            c.FCard = fcard;
            c.FPin = fpin;
            c.SCard = scard;
            c.SPin = spin;
            c.Tolerance = tol;

            // type-specific
            switch (c)
            {
                case Wire w:
                    w.WireColor = (txtWireColor.Text ?? "").Trim();
                    w.RValue = (float)numWireR.Value;
                    w.UnitValue = (byte)cmbWireRUnit.SelectedIndex;
                    break;

                case Resistor r:
                    r.RValue = (float)numResR.Value;
                    r.UnitValue = (byte)cmbResRUnit.SelectedIndex;
                    r.kelvin = (byte)(chkkelvin.Checked ? 1 : 0);
                    break;

                case Thermistor t:
                    t.RMin = (float)numThMin.Value;
                    t.RMax = (float)numThMax.Value;
                    t.RUnitMin = (byte)cmbThMinUnit.SelectedIndex;
                    t.RUnitMax = (byte)cmbThMaxUnit.SelectedIndex;
                    break;

                case Diode d:
                    d.Vf_mV = (ushort)numDiodeVf.Value;
                    break;

                case Capacitor cap:
                    cap.CValue = (float)numCapC.Value;
                    cap.UnitValue = (byte)cmbCapUnit.SelectedIndex;
                    break;

                case Custom cu:
                    cu.Volt = (float)numCustomVolt.Value;
                    cu.CurrentIndex = (byte)cmbCustomCurrent.SelectedIndex;
                    break;
            }

            c.Description = c.BuildDescription();
            return c;
        }

        private void UpdateFromUI(ComponentBase target, string type, string name, byte fcard, byte fpin, byte scard, byte spin, byte tol)
        {
            // 타입 동일일 때만 호출(타입 변경은 Replace에서 처리)
            target.Name = name;
            target.FCard = fcard;
            target.FPin = fpin;
            target.SCard = scard;
            target.SPin = spin;
            target.Tolerance = tol;

            switch (target)
            {
                case Wire w:
                    w.WireColor = (txtWireColor.Text ?? "").Trim();
                    w.RValue = (float)numWireR.Value;
                    w.UnitValue = (byte)cmbWireRUnit.SelectedIndex;
                    break;

                case Resistor r:
                    r.RValue = (float)numResR.Value;
                    r.UnitValue = (byte)cmbResRUnit.SelectedIndex;
                    r.kelvin = (byte)(chkkelvin.Checked ? 1 : 0);
                    break;

                case Thermistor t:
                    t.RMin = (float)numThMin.Value;
                    t.RMax = (float)numThMax.Value;
                    t.RUnitMin = (byte)cmbThMinUnit.SelectedIndex;
                    t.RUnitMax = (byte)cmbThMaxUnit.SelectedIndex;
                    t.Reference = (byte)(chkReference.Checked ? 1 : 0);
                    break;

                case Diode d:
                    d.Vf_mV = (ushort)numDiodeVf.Value;
                    break;

                case Capacitor cap:
                    cap.CValue = (float)numCapC.Value;
                    cap.UnitValue = (byte)cmbCapUnit.SelectedIndex;
                    break;

                case Custom cu:
                    cu.Volt = (float)numCustomVolt.Value;
                    cu.CurrentIndex = (byte)cmbCustomCurrent.SelectedIndex;
                    break;
            }

            target.Description = target.BuildDescription();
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


        private void SafeRefreshOLV()
        {
            if (olv == null) return;

            if (olv.InvokeRequired)
                olv.BeginInvoke((Action)(() =>
                    olv.SetObjects(sf.components)));
            else
                olv.SetObjects(sf.components);
        }
        private static string FormatPoint(byte card, byte pin) => $"{card}-{pin}";

        // =========================
        // Common Input
        // =========================
        private bool TryReadCommon(out string name, out byte fcard, out byte fpin, out byte scard, out byte spin, out byte tol)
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
        public bool TryParseXxxPp(string input, out byte xxx, out byte pp)
        {
            xxx = 0; pp = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;

            var match = Regex.Match(input.Trim(), @"^(\d{1,3})-(\d{1,2})$");
            if (!match.Success) return false;

            if (!byte.TryParse(match.Groups[1].Value, out xxx)) return false;
            if (!byte.TryParse(match.Groups[2].Value, out pp)) return false;

            if (xxx < 1 || xxx > 256) return false;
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
            ObjectCreationHandling = ObjectCreationHandling.Replace,

            // ✅ ComponentBase(abstract) -> 파생 타입 복원
            TypeNameHandling = TypeNameHandling.Auto,
            Binder = new Nx3SafeTypeBinder()                //SerializationBinder    Binder
        };

        // JSON 타입 주입 공격 방지: 허용 타입만 역직렬화
        private sealed class Nx3SafeTypeBinder : System.Runtime.Serialization.SerializationBinder
        {
            private static readonly Dictionary<string, Type> Allowed = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
            {
                { typeof(Wire).FullName!, typeof(Wire) },
                { typeof(Resistor).FullName!, typeof(Resistor) },
                { typeof(Thermistor).FullName!, typeof(Thermistor) },
                { typeof(Diode).FullName!, typeof(Diode) },
                { typeof(Capacitor).FullName!, typeof(Capacitor) },
                { typeof(Custom).FullName!, typeof(Custom) },
                { typeof(nFile).FullName!, typeof(nFile) },
                { typeof(Nx3Document).FullName!, typeof(Nx3Document) },
            };

            public override Type BindToType(string? assemblyName, string typeName)
            {
                if (Allowed.TryGetValue(typeName, out var t)) return t;
                throw new JsonSerializationException($"NX3: 허용되지 않은 타입입니다: {typeName}");
            }

            public override void BindToName(Type serializedType, out string? assemblyName, out string? typeName)
            {
                assemblyName = null; // 파일 이동/버전 변경에 강하게
                typeName = serializedType.FullName;
            }
        }

        private string GetDefaultDataDir()
        {
            // 시스템 드라이브 기준 저장 폴더 (사용자 요구사항 반영)
            var systemDrive = System.IO.Path.GetPathRoot(Environment.SystemDirectory) ?? @"C:\";
            var dataDir = System.IO.Path.Combine(systemDrive, "PinToPIn", "HT300NX", "Data");
            Directory.CreateDirectory(dataDir);
            return dataDir;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            BtnSaveFIle_Click(sender, e);
            return;
            using var sfd = new SaveFileDialog
            {
                InitialDirectory = GetDefaultDataDir(),
                Filter = "Wire net file (*.nx3)|*.nx3",
                DefaultExt = "nx3",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = string.IsNullOrWhiteSpace(sf.fileName) ? "wire.net.nx3" : System.IO.Path.GetFileName(sf.fileName)
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                ParameterSave();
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
            BtnOpenFIle_Click(sender, e);
            return;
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
                //     ParameterLoad();
                //     sf = doc.Data;
                //     sf.fileName = ofd.FileName;

                // ★ 로드 후 타입별 리스트 복구
                sf.RebuildTypedListsFromComponents();

                RefreshList();
                ParameterLoad();
                sf = doc.Data;
                sf.fileName = ofd.FileName;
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
        //   public string ExcelFileName;
        public string fileName;
        //  public uint countTotal;
        public int id;

        //   public string strProuductPicture;

        // ✅ JSON 안정성을 위해 set 가능 권장
        public List<ComponentBase> components { get; set; } = new List<ComponentBase>();

        // 타입별 리스트(기존 유지) - components에서 파생되는 캐시이므로 JSON 저장 대상에서 제외

        [JsonIgnore] public List<Wire> wlist { get; } = new List<Wire>();
        [JsonIgnore] public List<Resistor> rlist { get; } = new List<Resistor>();
        [JsonIgnore] public List<Diode> dlist { get; } = new List<Diode>();
        [JsonIgnore] public List<Capacitor> clist { get; } = new List<Capacitor>();
        [JsonIgnore] public List<Thermistor> thlist { get; } = new List<Thermistor>();
        [JsonIgnore] public List<Custom> culist { get; } = new List<Custom>();


        [JsonIgnore] public List<Relay> relaylist { get; } = new List<Relay>();


        public ushort Point;
        public ushort Lines;
        public ushort MaxCard;
        public int dgvFixRowIndex;

        public float threshold;      //value
        public float condLo;      //value
        public float condHi;      //value

        public byte conCycle;

        public byte modeTest1;    //no use;
        public byte modeTest2;
        public byte modeStart;
        public byte modeStop;  // 
        public byte modeMd;   // 순단모드 1:타이머 2:엔터누름까지
        public byte modeBarcode;   // 순단모드 1:타이머 2:엔터누름까지

        public byte NumWireStart;   // 
        public byte timerDlyStart;   // after satrt  (0~60sec)
        public byte timerCr;
        public byte timerFinishDelay;
        public byte timer1;
        public byte timer2;
        public byte timer3;
        public byte timer4;

        public string OpenFileName { get; set; }
        public byte testerTerminal;    // 1:AB Num  2:SEQ NUM
        public byte wiringDspSelect;   // 1:Wiring  2:NET
        public byte printerMode;       // 1:self test print 2;ng print 3:ok print
        public byte serialNo;          // 1:sequential 2: No
        public uint countTotal;
        public uint countPass;
        public uint countFail;
        public bool audioAlarm;
        public bool Excel;
        public string PartNumber { get; set; }
        public string PartName { get; set; }
        public string ExcelFileName { get; set; }
        public uint cumulativeQty;                  // 占쏙옙占쏙옙占쏙옙占쏙옙
        public string note { get; set; }
        public string wName { get; set; }
        // ?/    public bool doubleMode { get; set; }
        public bool bBarCodeEn;
        public bool useWiremap;

        public bool btnStartPressd;

        public ushort Countwire;
        public ushort Countres;
        public ushort Countcap;
        public ushort Countdiode;
        public ushort CountCustom;
        public ushort CountThermistor;  // 2026,1,8 add   써미스터 갯수
        public ushort CountRelay;  // 2026,1,8 add   Relay 갯수


        public bool bBarcodeBeforeStart;  //BarcodeBeforeStart
        public bool bBarcodeAfterFinish;   // BarcodeAfterFinish
                                           //   public byte NGRelease;
                                           //   public byte Sequence;  //접촉순서표시

        public bool useHV32;  //2025,1,19 add
        public bool bBarCodeMatchSet;
        public string strBarcodeMatchCharacter { get; set; }
        public string strProuductPicture { get; set; }
        public int HV32StepOutCount;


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
            if (comp is Thermistor th) removed |= thlist.Remove(th);
            else if (comp is Resistor r) removed |= rlist.Remove(r);
            else if (comp is Diode d) removed |= dlist.Remove(d);
            else if (comp is Capacitor c) removed |= clist.Remove(c);
            else if (comp is Custom cu) removed |= culist.Remove(cu);
            else if (comp is Wire w) removed |= wlist.Remove(w);
            return removed;
        }

        private void AddToTypedOnly(ComponentBase comp)
        {
            if (comp is Thermistor th) thlist.Add(th);
            else if (comp is Resistor r) rlist.Add(r);
            else if (comp is Diode d) dlist.Add(d);
            else if (comp is Capacitor c) clist.Add(c);
            else if (comp is Custom cu) culist.Add(cu);
            else if (comp is Wire w) wlist.Add(w);
            else throw new NotSupportedException($"Unsupported component type: {comp.GetType().Name}");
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
    // Component model
    // - components: List<ComponentBase> 하나로 관리
    // - 타입별 리스트(thlist/rlist/...)는 components에서 파생(cached)되어 유지
    // ============================================================

    public abstract class ComponentBase
    {
        public string Name { get; set; } = "";

        // UI/OLV 표시용(파생 클래스에서 고정)
        public string ComponentType { get; set; } = "";

        // common pins
        public byte FCard { get; set; }
        public byte FPin { get; set; }
        public byte SCard { get; set; }
        public byte SPin { get; set; }

        public byte Tolerance { get; set; } = 2;

        public string Description { get; set; } = "";

        // ---- 검사 결과 속성 ----
        /// <summary>검사 결과 ("Pass", "Fail", "Open", "" 등)</summary>
        public string TestResult { get; set; } = "";

        /// <summary>측정값 문자열</summary>
        public string MeasuredValue { get; set; } = "";

        /// <summary>결과 초기화 — Description을 원래 스펙 설명으로 복원</summary>
        public void ClearResult() { TestResult = ""; MeasuredValue = ""; Description = BuildDescription(); }

        /// <summary>Point A 절대 핀 번호. 예) 1-32 → 31, 2-32 → 95</summary>
        public int AbsolutePinA => (FCard - 1) * 64 + (FPin - 1);

        /// <summary>Point B 절대 핀 번호</summary>
        public int AbsolutePinB => (SCard - 1) * 64 + (SPin - 1);

        public virtual string BuildDescription()
            => $"{ComponentType} {FCard}-{FPin} <-> {SCard}-{SPin} ({Tolerance}% tol)";

        protected static string OhmUnitToText(byte idx) => idx switch
        {
            0 => "mΩ",
            1 => "Ω",
            2 => "kΩ",
            3 => "MΩ",
            _ => idx.ToString()
        };

        protected static string ThRefToText(byte idx) => idx switch
        {
            0 => "",
            1 => "Reference",
            _ => idx.ToString()
        };


    }

    public sealed class Wire : ComponentBase
    {
        public Wire() { ComponentType = "Wire"; }

        public string? WireColor { get; set; }
        public float RValue { get; set; }
        public byte UnitValue { get; set; } = 1; // 0=mΩ,1=Ω,2=kΩ,3=MΩ

        public override string BuildDescription()
            => $" R={RValue}{OhmUnitToText(UnitValue)},Color={WireColor},(tol={Tolerance}% )";
    }

    public sealed class Resistor : ComponentBase
    {
        public Resistor() { ComponentType = "Resistor"; }

        public float RValue { get; set; }
        public byte UnitValue { get; set; } = 1; // 0=mΩ,1=Ω,2=kΩ,3=MΩ

        public byte kelvin { get; set; }

        public override string BuildDescription()
            => $" R={RValue}{OhmUnitToText(UnitValue)},(tol={Tolerance}%)";
    }

    public sealed class Thermistor : ComponentBase
    {
        public Thermistor() { ComponentType = "Thermistor"; }

        public float RMin { get; set; } = 100;
        public float RMax { get; set; } = 1000;
        public byte RUnitMin { get; set; } = 1;
        public byte RUnitMax { get; set; } = 1;

        public byte Reference { get; set; } = 0;

        public override string BuildDescription()
            => $" Min={RMin}{OhmUnitToText(RUnitMin)}, Max={RMax}{OhmUnitToText(RUnitMax)}, (tol={Tolerance}%), {ThRefToText(Reference)} ";
    }

    public sealed class Diode : ComponentBase
    {
        public Diode() { ComponentType = "Diode"; }

        public byte Polarity { get; set; } = 1;

        public ushort Vf_mV { get; set; } = 700;

        public override string BuildDescription()
            => $"Vf={Vf_mV}mV,(tol={Tolerance}% )";
    }

    public sealed class Capacitor : ComponentBase
    {
        public Capacitor() { ComponentType = "Capacitor"; }
        public byte Polarity { get; set; } = 1;
        public float CValue { get; set; }
        public byte UnitValue { get; set; } = 2; // 0=pF,1=nF,2=uF

        private static string CUnitToText(byte idx) => idx switch
        {
            0 => "pF",
            1 => "nF",
            2 => "uF",
            _ => idx.ToString()
        };

        public override string BuildDescription()
            => $" C={CValue}{CUnitToText(UnitValue)},(tol={Tolerance}% )";
    }

    public sealed class Custom : ComponentBase
    {
        public Custom() { ComponentType = "Custom"; }

        public float Volt { get; set; }
        public byte CurrentIndex { get; set; } = 6; // cmbCustomCurrent index
        public byte Polarity { get; set; } = 1;
        private static string CurrentToText(byte idx) => idx switch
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

        public override string BuildDescription()
            => $"Volt={Volt}V, Current={CurrentToText(CurrentIndex)}, (tol={Tolerance}% )";
    }



    public sealed class Relay : ComponentBase
    {

        public ushort COMCard { get; set; }
        public ushort COMPin { get; set; }

        public ushort OPENCard { get; set; }
        public ushort OPENPin { get; set; }

        public ushort CLOSECard { get; set; }
        public ushort CLOSEPin { get; set; }


        public float RValueCoil { get; set; }
        public float RValueContinue { get; set; }
        public float RValueNoContinue { get; set; }

        public ushort Port { get; set; }

        public Relay() { ComponentType = "Relay"; }


        public byte UnitCoil { get; set; } = 1; // 0=mΩ,1=Ω,2=kΩ,3=MΩ
        public byte UnitContinue { get; set; } = 1; // 0=mΩ,1=Ω,2=kΩ,3=MΩ
        public byte UnitNoContinue { get; set; } = 1; // 0=mΩ,1=Ω,2=kΩ,3=MΩ


        public override string BuildDescription()
            => $"Custom {FCard}-{FPin} <-> {SCard}-{SPin} ({Tolerance}% tol), R={RValueCoil}{OhmUnitToText(UnitCoil)}";
    }

















}