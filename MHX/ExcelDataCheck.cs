using BrightIdeasSoftware;

using ExcelDataReader;

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Excel = Microsoft.Office.Interop.Excel;
namespace MHX
{
    public partial class Form1 : Form
    {
        DataGridView dataGridView1;

        private bool Excel_Import3(string filename)
        {
            string xls_filename = null;

            if (isLearn == true)
            {
                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();
                isLearn = false;
            }

            if (filename != null)
            {
                xls_filename = filename;
                openFileDialog1.FileName = filename;
            }// MessageBox.Show("AAAAAAAAAAA"); }
            else if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
             //   sf.ExcelFileName = openFileDialog1.FileName;
                txtMsg.Text += openFileDialog1.FileName; txtMsg.Text += "\r\n";
                xls_filename = openFileDialog1.FileName;
            }


            if (xls_filename == null)
            {
                return false;
            }

            try
            {
                DataTable dt1 = LoadExcelSheet(xls_filename, 1);
                dataGridView1.DataSource = dt1;
                dataGridView1.Focus();
                dataGridView1.CurrentCell = dataGridView1.Rows[1].Cells[16];
                dataGridView1.CurrentCell.Selected = true;
                excelBinding = true;
                sFlag.isDatagridview1 = true;
            //    Log("File" + sf.ExcelFileName + " is loaded");
            //    OpenExcelFileName = sf.ExcelFileName;
          //      chkNamea.Checked = true;
          //      chkMapx.Checked = true;
          //      chkNameb.Checked = true;
          //      chkMapy.Checked = true;
          //      chkPol.Checked = true;
          //      chkValue.Checked = true;
          //      chkUnit.Checked = true;
           //     chkTol.Checked = true;
           //     chk4W.Checked = true;
           //     chkRef.Checked = true;

                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception ex)
            {
                AppendTextSafeDev("\r\nerr" + ex.Message);
                //    txtMsg.Text += ex.Message + "\r\n";
            //    Log("\r\nerr" + ex.Message);        //        MessageBox.Show("sssss");
                return false;
            }
            //    dataGridView1.RowPostPaint += dataGridView1_RowPostPaint;
            //   dataGridView1.Columns[7].Width = 20;

            return true;
        }
        private void Excel_Import(string filename)
        {
            int i;
            if (filename != null)
            {
                if (Excel_Import3(filename) == false)
                {
                    return;
                }
            }
            else
            {
                if (Excel_Import3(null) == false) return;
            }

            if (dataGridviewTosData2() == true)
            {
                if (standardTest2() == true)
                {
               //     txtLines.Text = Convert.ToString(sf.Lines);
               //     txtPoints.Text = Convert.ToString(sf.Point);
                    //     sf.PartName = txtPartName.Text;
               //     hData.headsign1 = 0xAA;
               //     hData.headsign2 = 0x53;
                //    int maxv = lcnlst[0].PBpin;   // to pin
               //     int maxv1 = lcnlst[0].PApin; // from pin
               /*
                    for (i = 0; i < sf.Lines; i++)
                    {
                        if (lcnlst[i].PBpin > maxv)
                        {
                            maxv = lcnlst[i].PBpin;
                        }
                    }
                    for (i = 0; i < sf.Lines; i++)
                    {
                        if (lcnlst[i].PApin > maxv1)
                        {
                            maxv1 = lcnlst[i].PApin;
                        }
                    }
                    if (maxv > maxv1)
                    {
                        //     sf.MaxCard = (ushort)(maxv / 64);
                    }
                    //   else sf.MaxCard = (ushort)(maxv1 / 64);
                    //   sf.MaxCard += 1;
                    cmbCards.SelectedIndex = sf.MaxCard - 1;*/
                }
            }
            //    dataGridView1.Columns[1].Visible = false;
            //    dataGridView1.Columns[7].Visible = false;
            makeCordinate();
        }

        private bool dataGridviewTosData2()
        {
            return true;
        }

        public bool standardTest2()
        {
            return true;
        }

        void makeCordinate()
        {
        }
        private DataTable LoadExcelSheet(string filePath, int sheetNumber)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
                {
                    IExcelDataReader reader;

                    // 파일 확장자에 따라 읽기 방식 선택
                    if (Path.GetExtension(filePath).Equals(".xls", StringComparison.OrdinalIgnoreCase))
                    {
                        reader = ExcelReaderFactory.CreateBinaryReader(stream);
                    }
                    else
                    {
                        reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                    }

                    using (reader)
                    {
                        var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
                        {
                            ConfigureDataTable = data => new ExcelDataTableConfiguration
                            {
                                UseHeaderRow = true
                            }
                        });

                        if (sheetNumber <= dataSet.Tables.Count)
                        {
                            dt = dataSet.Tables[sheetNumber - 1];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("엑셀 파일을 읽는 중 오류가 발생했습니다: " + ex.Message);
                return null;
            }


            return dt;
        }








    }
}
