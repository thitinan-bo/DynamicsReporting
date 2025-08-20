using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShowCustomer : Webbase
{
    ConDB conDB = new ConDB();
    protected void Page_Load(object sender, EventArgs e)
    {

    }




    protected void RptCustomer_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {



        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            LinkButton lbtnHNno = (LinkButton)e.Item.FindControl("lbtnHNno");
            LinkButton btnAddQueue = (LinkButton)e.Item.FindControl("btnAddQueue");

            Label lblName = (Label)e.Item.FindControl("lblName");
            Label lblLastName = (Label)e.Item.FindControl("lblLastName");

            Label lblNickName = (Label)e.Item.FindControl("lblNickName");
            Label lblTel = (Label)e.Item.FindControl("lblTel");
            Label lblOverdue = (Label)e.Item.FindControl("lblOverdue");



            lbtnHNno.Text = DataBinder.Eval(e.Item.DataItem, "CusHN").ToString();
            lblName.Text = DataBinder.Eval(e.Item.DataItem, "CusName").ToString();

            lblLastName.Text = DataBinder.Eval(e.Item.DataItem, "CusLastName").ToString();
            lblNickName.Text = DataBinder.Eval(e.Item.DataItem, "CusNickname").ToString();
            lblTel.Text = DataBinder.Eval(e.Item.DataItem, "CusTel").ToString();

            lblOverdue.Text = String.Format("{0:n0}", Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "Overdue").ToString()));

            lbtnHNno.Attributes["CusID"] = DataBinder.Eval(e.Item.DataItem, "CusID").ToString();
            btnAddQueue.Attributes["CusID"] = DataBinder.Eval(e.Item.DataItem, "CusID").ToString();


            if (DataBinder.Eval(e.Item.DataItem, "Overdue").ToString() != "0")
            {
                lblOverdue.CssClass = "text-danger mr-2";

            }


        }

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();

        try
        {
            int searchType = Convert.ToInt32(ddlsearchType.SelectedValue);
            string dataSearch = txtsearch.Text;
            ds = conDB.Search_Customer(searchType, dataSearch);

            RptCustomer.DataSource = ds;
            RptCustomer.DataBind();

        }
        catch (Exception ex)
        {
            //lblalert.Text = ex.Message.ToString();
        }
        finally
        {

        }
    }

    protected void lbtnHNno_Click(object sender, EventArgs e)
    {
        LinkButton lbtnHNno = (LinkButton)sender;

        try
        {
            DataConfigDetail = new DataConfig();
            DataConfigDetail.cusId = Convert.ToInt32(lbtnHNno.Attributes["CusID"].ToString());
            Response.Redirect(PageCustomerDetail, false);
        }
        catch (Exception ex)
        {
            throw ex;
        }



    }


    protected void btnAddQueue_Click(object sender, EventArgs e)
    {
      
        string MsgScript = String.Empty;
 
        LinkButton btnAddQueue = (LinkButton)sender;
        CheckReturnQueue checkReturnQueue = new CheckReturnQueue();



   

        DataConfigDetail = new DataConfig();
        DataConfigDetail.cusId = Convert.ToInt32(btnAddQueue.Attributes["CusID"].ToString());


        checkReturnQueue = conDB.AddNewnQueue(DataConfigDetail.cusId);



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
    protected void lbtnqueue_Click(object sender, EventArgs e)
    {
       
        //switch (checkReturnQueue)
        //{
        //    case CheckReturnQueue.Success:
        //        msg = "เพิ่มลง คิวสำเร็จ";
        //        break;
        //    case CheckReturnQueue.Other:
        //    case CheckReturnQueue.ErrorAcount:
        //    case CheckReturnQueue.ErrorIns:
        //    default:
        //        msg = checkReturnQueue.ToString();
        //        break;
        //}

    }

    protected void btnAddNew_Click(object sender, EventArgs e)
    {
        DataConfigDetail = new DataConfig();

        Response.Redirect(PageCustomerDetail, false);
    }
}