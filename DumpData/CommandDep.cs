using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DumpData
{
    public partial class CommandDep : Form
    {
        public CommandDep()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBrowser_Click(object sender, EventArgs e)
        {

            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Excel Worksheets (*.xls, *.xlsx) | *.xls; *.xlsx; | (*.txt, *.csv) | *.txt; *.csv;";
            dialog.Title = "Please select an Excel file to encrypt.";
            try
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    lblFileName.Text = "";
                    grvSourcefile.DataSource = null;
                    grvSourcefile.Rows.Clear();

                    lblrow.Text = "0";
                    cbSheetName.Items.Clear();
                    lblFileName.Text = dialog.FileName;

                    if ((Path.GetExtension(dialog.FileName).ToLower() == ".xlsx") || (Path.GetExtension(dialog.FileName).ToLower() == ".xls"))
                    {
                        LoadExcel(dialog.FileName, true);
                    }
                    else
                    {
                        Loadtxtfile(lblFileName.Text);
                    }


                    //DlgLoadExcel loadex = new DlgLoadExcel(LoadExcel);
                    //loadex.BeginInvoke(dialog.FileName, true, null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private delegate void DlgLoadExcel(string f, bool h);

        private void btnImport_Click(object sender, EventArgs e)
        {



            //string myDB = "server=192.168.27.16,1433;Initial Catalog=OnlinePassport;User id=acafe_system;Password=tsonline;persist security info=True";
            string myDB = "server=192.168.27.14,1433;Initial Catalog=GameCenter;User id=sa;Password=QW632BaN4rDQB7Sy74fg;persist security info=True";
            SqlConnection mySqlConn = new SqlConnection(myDB);
            string queryString = String.Empty;


            int EventIdx = 28;
            int ItemID = Convert.ToInt32(txtItemID.Text);//1-10

            string ItemCode = String.Empty;

            lbltotal.Text = Convert.ToString(grvSourcefile.Rows.Count);
            progressBar1.Maximum = grvSourcefile.Rows.Count;
            progressBar1.Value = 0;

            for (int i = 0; i < grvSourcefile.Rows.Count - 1; i++)
            {
                mySqlConn.Open();

                ItemCode = grvSourcefile.Rows[i].Cells[0].Value.ToString();
                //ic_idx = Convert.ToInt32(grvSourcefile.Rows[i].Cells[3].Value);

                //ppid = Convert.ToInt32(grvSourcefile.Rows[i].Cells[2].Value.ToString());
                //queryString = " INSERT INTO [dbo].[temp_ppid] ([idx_aid_user] ,[Aid_User] ,[ppid]) VALUES (" + aidx + ",'" + aisusername + "','" + ppid + "')";
                queryString = " INSERT INTO [dbo].[tbl_LuckySpin_ItemCode]  ([ItemID] ,[ItemCode],[EventIdx],[ItemCodeStatus] ,[ItemType]) VALUES" +
                    " (" + ItemID + ", '" + ItemCode + "' , " + EventIdx + " ,0,1)";


                //SqlDataAdapter sqlAdap = new SqlDataAdapter();
                //DataSet resultData = new DataSet();


                //queryString = " SELECT TOP 1 [idx] ,[IC_Detail_idx]  FROM[ICConvert].[dbo].[tbl_IC]  where  [IC] ='" + ic + ":" + "' ";
                //SqlCommand sqlComm = new SqlCommand(queryString, mySqlConn);
                //sqlComm.CommandType = CommandType.Text;
                //sqlAdap = new SqlDataAdapter(sqlComm);
                //sqlAdap.Fill(resultData);

                //if (resultData.Tables.Count != 0)
                //{
                //    if (resultData.Tables[0].Rows.Count != 0)
                //    {
                // queryString = " UPDATE[dbo].[tmp_Itemcode]  SET[ic_idx] = " + ic_idx + "  WHERE  [ic_tmep] = '" + ic + "'  AND  [item_temp] = '" + item + "' ";
                SqlCommand command = new SqlCommand(queryString, mySqlConn);
                command.ExecuteNonQuery();
                //    }
                //}

                progressBar1.Value = i;
                lblCount.Text = Convert.ToString(i);
                mySqlConn.Close();
                queryString = null;
                Application.DoEvents();
            }





        }

        private void cbSheetName_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadFilterSheetExcel(lblFileName.Text, true, cbSheetName.Text);
        }

        private void LoadFilterSheetExcel(string FileName, bool hasHeaders, string sheet)
        {
            string HDR = (hasHeaders ? "Yes" : "No");
            string strConn;
            if (Path.GetExtension(FileName).ToLower() == ".xlsx")
            {
                strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + FileName + ";Extended Properties=\"Excel 12.0;HDR=" + HDR + ";IMEX=0\"";
            }
            else
            {
                strConn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + FileName + ";Extended Properties=\"Excel 8.0;HDR=" + HDR + ";IMEX=0\"";
            }
            DataSet output = new DataSet();
            using (OleDbConnection conn = new OleDbConnection(strConn))
            {
                conn.Open();
                System.Data.DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
                //foreach (DataRow schemaRow in schemaTable.Rows)
                //{
                //string sheet = sheetname;//schemaRow["TABLE_NAME"].ToString();
                if (!sheet.EndsWith("_"))
                {
                    try
                    {
                        string sqlCmd = String.Empty;
                        sqlCmd = String.Format("SELECT * FROM [{0}]", sheet);
                        OleDbCommand cmd = new OleDbCommand(sqlCmd, conn);
                        cmd.CommandType = CommandType.Text;
                        System.Data.DataTable outputTable = new System.Data.DataTable(sheet);
                        output.Tables.Add(outputTable);
                        new OleDbDataAdapter(cmd).Fill(outputTable);

                        if (output.Tables.Count != 0)
                        {
                            if (output.Tables[0].Rows.Count != 0)
                            {
                                grvSourcefile.DataSource = output;
                                grvSourcefile.DataMember = sheet; //"Sheet1$";
                                                                  //btnEncrypt.Enabled = true;
                                lblrow.Text = Convert.ToString(grvSourcefile.RowCount);
                                cbSheetName.Text = sheet;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message + string.Format("Sheet:{0}.File:F{1}", sheet, FileName), ex);
                    }
                }
                //}
            }
        }

        private void LoadExcel(string FileName, bool hasHeaders)
        {
            string HDR = (hasHeaders ? "Yes" : "No");
            string strConn;
            if (Path.GetExtension(FileName).ToLower() == ".xlsx")
            {
                strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + FileName + ";Extended Properties=\"Excel 12.0;HDR=" + HDR + ";IMEX=0\"";
            }
            else
            {
                strConn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + FileName + ";Extended Properties=\"Excel 8.0;HDR=" + HDR + ";IMEX=0\"";
            }
            DataSet output = new DataSet();
            using (OleDbConnection conn = new OleDbConnection(strConn))
            {
                conn.Open();
                System.Data.DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
                foreach (DataRow schemaRow in schemaTable.Rows)
                {
                    string sheet = schemaRow["TABLE_NAME"].ToString();
                    cbSheetName.Items.Add(sheet);

                    if (!sheet.EndsWith("_"))
                    {
                        try
                        {
                            string sqlCmd = String.Empty;
                            sqlCmd = String.Format("SELECT * FROM [{0}]", sheet);
                            OleDbCommand cmd = new OleDbCommand(sqlCmd, conn);
                            cmd.CommandType = CommandType.Text;
                            System.Data.DataTable outputTable = new System.Data.DataTable(sheet);
                            output.Tables.Add(outputTable);
                            new OleDbDataAdapter(cmd).Fill(outputTable);

                            if (output.Tables.Count != 0)
                            {
                                if (output.Tables[0].Rows.Count != 0)
                                {
                                    grvSourcefile.DataSource = output;
                                    grvSourcefile.DataMember = sheet; //"Sheet1$";                                    
                                    lblrow.Text = Convert.ToString(grvSourcefile.RowCount);
                                    cbSheetName.Text = sheet;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            throw new Exception(ex.Message + string.Format("Sheet:{0}.File:F{1}", sheet, FileName), ex);
                        }
                    }

                }
            }
        }


        private void Loadtxtfile(string filePath)
        {
            DataSet ds = new DataSet();
            DataTable dt = ds.Tables.Add();
            DataRow dr;

            dt.Columns.Add("column1");
            dt.Columns.Add("column2");
            //dt.Columns.Add("column3");
            //dt.Columns.Add("column4");
            using (StreamReader sr = new StreamReader(filePath))
            {
                while (sr.Peek() != -1)
                {
                    string[] fields;
                    fields = sr.ReadLine().Split('\t');
                    //fields = sr.ReadLine().Split(',');


                    if (fields.Count() == 2)
                    {
                        dr = dt.NewRow();


                        dr["column1"] = fields[0].Replace("\t", "");
                        dr["column2"] = fields[1].Replace("\t", "");
                        //dr["column3"] = fields[2].Replace("\t", "");
                        //dr["column4"] = fields[3].Replace("\t", "");

                        //if (int.TryParse(fields[0].Replace("\t", ""), out aidx))
                        //{
                        //    dr["column1"] = fields[0].Replace("\t", "");
                        //}
                        //else
                        //{
                        //    dr["column1"] = 0;
                        //}




                        //if (int.TryParse(fields[2].Replace("\t", ""), out ppid))
                        //{
                        //    dr["column3"] = fields[2].Replace("\t", "");
                        //}
                        //else
                        //{
                        //    dr["column3"] = 0;
                        //}


                        dt.Rows.Add(dr);
                    }
                }
            }

            grvSourcefile.DataSource = dt;
            lblrow.Text = Convert.ToString(dt.Rows.Count - 1);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < grvSourcefile.Rows.Count - 2; i++)
            {
                if (i > 0)
                {
                    grvSourcefile.Rows[i].Cells[6].Value = Convert.ToString(Convert.ToInt64(grvSourcefile.Rows[i - 1].Cells[6].Value) + 1);
                }

            }
        }
    }
}