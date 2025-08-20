using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CourseDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            GetDisplayCourseDetail();
        }


    }

    protected void btnAddNew_Click(object sender, EventArgs e)
    {
        //ModalShowMsg("", "");
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {

    }

    protected void RptCourseDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        try
        {


            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                //LinkButton lbtnCourseName = (LinkButton)e.Item.FindControl("lbtnCourseName");
                Label lblDrugName = (Label)e.Item.FindControl("lblDrugName");

                lblDrugName.Text = DataBinder.Eval(e.Item.DataItem, "CourseName").ToString();
                //lblCoursePrice.Text = String.Format("{0:n0}", Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "CoursePrice").ToString()));



            }

        }
        catch (Exception ex)
        {

            throw;
        }



    }


    protected void GetDisplayCourseDetail()
    {
        ConDB conDB = new ConDB();
        DataSet ds = new DataSet();
        int CourseID = 0;
        int CourseTypeID = 0;

        ds = conDB.ShowCourseDetail(CourseTypeID, CourseID);

        RptCourseDetail.DataSource = ds;
        RptCourseDetail.DataBind();
    }

    //protected void ModalShowMsg(string ModalMsg, string ModalHead)
    //{
 
    //    ScriptManager.RegisterStartupScript(this, base.GetType(), "Pop", "openModalShowMsg();", true);

 

    //}
}