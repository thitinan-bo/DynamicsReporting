using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShowQueue : Webbase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DisplayQueue();
        }

       
    }

    protected void lbtnCencelQ_Click(object sender, EventArgs e)
    {

    }
    protected void lblQueueNo_Click(object sender, EventArgs e)
    {
        LinkButton lblQueueNo = (LinkButton)sender;

        DataConfigDetail = new DataConfig();
        DataConfigDetail.cusId = Convert.ToInt32(lblQueueNo.Attributes["CusID"].ToString());
  

        Response.Redirect(PageNewOrder, false);
    }
    
    protected void RptShowQueue_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        try
        {


            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                LinkButton lblQueueNo = (LinkButton)e.Item.FindControl("lblQueueNo");
                Label lblQueueDate = (Label)e.Item.FindControl("lblQueueDate");
                Label lblHNNO = (Label)e.Item.FindControl("lblHNNO");

                Label lblName = (Label)e.Item.FindControl("lblName");
                Label lblNickName = (Label)e.Item.FindControl("lblNickName");
                Label lblLastName = (Label)e.Item.FindControl("lblLastName");

                LinkButton lbtnCencelQ = (LinkButton)e.Item.FindControl("lbtnCencelQ");



                lblQueueNo.Text = "[ รับคิว ]" + DataBinder.Eval(e.Item.DataItem, "QueueNo").ToString();
                lblHNNO.Text = DataBinder.Eval(e.Item.DataItem, "CusID").ToString();
                lblHNNO.Text = DataBinder.Eval(e.Item.DataItem, "CusHN").ToString();
                lblName.Text = DataBinder.Eval(e.Item.DataItem, "CusName").ToString();

                lblQueueNo.Text = DataBinder.Eval(e.Item.DataItem, "CusID").ToString();

                lblLastName.Text = DataBinder.Eval(e.Item.DataItem, "CusLastName").ToString();
                lblNickName.Text = DataBinder.Eval(e.Item.DataItem, "CusNickname").ToString();

                lblQueueDate.Text = DataBinder.Eval(e.Item.DataItem, "QueueDate").ToString();

                lblQueueNo.Attributes["CusID"] = DataBinder.Eval(e.Item.DataItem, "CusID").ToString();



            }

        }
        catch (Exception ex)
        {

            throw;
        }


    }

    protected void DisplayQueue()
    {

        DataSet ds = new DataSet();
        ConDB conDB = new ConDB();
        try
        {

            ds = conDB.ShowQueue();

            RptShowQueue.DataSource = ds;
            RptShowQueue.DataBind();

        }
        catch (Exception ex)
        {
            //lblalert.Text = ex.Message.ToString();
        }
        finally
        {

        }
    }



}