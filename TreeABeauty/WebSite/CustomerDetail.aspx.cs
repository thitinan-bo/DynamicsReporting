using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CustomerDetail : Webbase
{
    ConDB conDB = new ConDB();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DisplayData();
        }

    }

    protected void btnAddNew_Click(object sender, EventArgs e)
    {

        ResultCustomer resultCustomer = new ResultCustomer();
        string MsgScript = String.Empty;

        DateTime BirthDay;
        string dt;

        try
        {
            int custype = Convert.ToInt32(ddlCusType.SelectedItem.Value);
            string CusSex = String.Empty;

            if (RdoSex.SelectedIndex == 1)
            {
                CusSex = "หญิง";
            }
            else
            {
                CusSex = "ชาย";
            }



            BirthDay = Convert.ToDateTime(txtBirthDay.Text);



            if (DataConfigDetail.cusId == 0)
            {
                // New                  

                DataConfigDetail = new DataConfig();
                resultCustomer = conDB.AddNewCustomer(txtName.Text, txtlastName.Text, txtNickName.Text, txtTel.Text, txtpassportID.Text, CusSex, BirthDay, txtAddress.Text, txtDistrict.Text, txtSubDistrict.Text, txtProvince.Text, txtzipCode.Text, custype);
                DataConfigDetail.cusId = resultCustomer.CusId;
            }
            else
            {
                //Update
                //BirthDay = Convert.ToDateTime(txtBirthDay.Text);
                resultCustomer = conDB.UpdateCustomer(DataConfigDetail.cusId, txtHNno.Text, txtName.Text, txtlastName.Text, txtNickName.Text, txtTel.Text, txtpassportID.Text, CusSex, BirthDay, txtAddress.Text, txtDistrict.Text, txtSubDistrict.Text, txtProvince.Text, txtzipCode.Text, custype);

            }

            if (resultCustomer.result == CheckReturnCus.Success)
            {
                MsgScript = "Alter_complete('บันทึก ข้อมูลสำเร็จ  !')";//"บันทึก ข้อมูลสำเร็จ  ! ";
            }
            else
            {
                MsgScript = "Alter_incomplete('บันทึก ผิดพลาด ลองใหม่อีก ครั้ง !   " + resultCustomer.result.ToString() + " ' )";     // ;// "บันทึก ผิดพลาด ลองใหม่อีก ครั้ง   ! Error : " + resultCustomer.result.ToString();
            }


        }
        catch (Exception ex)
        {

            MsgScript = "Alter_incomplete(' Error " + ex.Message.ToString() + "')"; // "บันทึก ผิดพลาด ลองใหม่อีก ครั้ง   ! Error : " + ex.Message.ToString();
        }
        finally
        {
            ModalShowMsg(MsgScript);

            DisplayData();

        }


    }


    protected void DisplayData()
    {
        Customer customer = new Customer();

        if (DataConfigDetail.cusId != 0)
        {

            customer = conDB.GetDataCustomer(DataConfigDetail.cusId);
            btnAddNew.Text = "แก้ไข";
            btnAddQueue.Visible = true;
            txtHNno.Text = customer.CusHN;
            txtHNno.Visible = true;
            lblHN.Visible = true;

            txtName.Text = customer.CusName;
            txtlastName.Text = customer.CusLastName;
            txtNickName.Text = customer.CusNickname;
            txtpassportID.Text = customer.CusPassportID;
            txtTel.Text = customer.CusTel;

            txtAddress.Text = customer.Address;
            txtDistrict.Text = customer.District;
            txtSubDistrict.Text = customer.SubDistrict;
            txtzipCode.Text = customer.ZipCode;
            txtProvince.Text = customer.Province;


            txtBirthDay.Text = Convert.ToString(Convert.ToDateTime(customer.CusBirthDay.ToString(CultureUs)).ToString(FORMATDATE));
            if (customer.CusSex == "หญิง")
            {
                RdoSex.SelectedIndex = 1;
            }
            else
            {
                RdoSex.SelectedIndex = 0;
            }

            ddlCusType.SelectedItem.Text = customer.CustomerTypeName;

        }
        else
        {
            btnAddNew.Text = "เพิ่มใหม่";
            btnAddQueue.Visible = false;
            txtHNno.Visible = false;
            lblHN.Visible = false;
            txtHNno.Text = "";
            txtName.Text = customer.CusName;
            txtlastName.Text = customer.CusLastName;
            txtNickName.Text = customer.CusNickname;
            txtpassportID.Text = customer.CusPassportID;
            txtTel.Text = customer.CusTel;

            txtAddress.Text = customer.Address;
            txtDistrict.Text = customer.District;
            txtSubDistrict.Text = customer.SubDistrict;
            txtzipCode.Text = customer.ZipCode;
            txtProvince.Text = customer.Province;

        }




    }

 




    protected void btnAddQueue_Click(object sender, EventArgs e)
    {
        CheckReturnQueue checkReturnQueue = new CheckReturnQueue();
        string MsgScript = String.Empty;
        try
        {
            if (DataConfigDetail.cusId != 0)
            {
                checkReturnQueue = conDB.AddNewnQueue(DataConfigDetail.cusId);
            }


            if (checkReturnQueue == CheckReturnQueue.Success)
            {
                MsgScript = "Alter_complete(' ส่ง เข้าคิวตรวจ สำเร็จ  !')";//"บันทึก ข้อมูลสำเร็จ  ! ";
            }
            else
            {
                MsgScript = "Alter_incomplete('" + checkReturnQueue.ToString() + "')";
            }



        }
        catch (Exception ex)
        {

            MsgScript = "Alter_incomplete('" + ex.Message.ToString() + "')";
        }
        finally
        {

            ModalShowMsg(MsgScript);

        }




    }
}