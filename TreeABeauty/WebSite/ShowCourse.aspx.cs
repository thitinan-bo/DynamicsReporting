using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShowCourse : System.Web.UI.Page
{
    ConDB conDB = new ConDB();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

 


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();

        try
        {
            int searchType = Convert.ToInt32(ddlsearchType.SelectedValue);
            string dataSearch = txtsearch.Text;
            ds = conDB.Search_Course(searchType, dataSearch);

            RptResultSearch.DataSource = ds;
            RptResultSearch.DataBind();

        }
        catch (Exception ex)
        {
            //lblalert.Text = ex.Message.ToString();
        }
        finally
        {

        }
    }

    protected void btnAddNew_Click(object sender, EventArgs e)
    {

    }

    protected void lbtbCourseName_Click(object sender, EventArgs e)
    {

    }





    protected void lbtnCourseCode_Click(object sender, EventArgs e)
    {

    }





    protected void RptResultSearch_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

        try
        {


            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                LinkButton lbtnCourseCode = (LinkButton)e.Item.FindControl("lbtnCourseCode");
                Label lblCourseType = (Label)e.Item.FindControl("lblCourseType");
                Label lblName = (Label)e.Item.FindControl("lblName");
                Label lblprice = (Label)e.Item.FindControl("lblprice");
                Label lblUnit = (Label)e.Item.FindControl("lblUnit");



                lbtnCourseCode.Text = DataBinder.Eval(e.Item.DataItem, "CourseCode").ToString();
                lblCourseType.Text = DataBinder.Eval(e.Item.DataItem, "CourseTypeName").ToString();
                lblName.Text = DataBinder.Eval(e.Item.DataItem, "CourseName").ToString();
                lblprice.Text = String.Format("{0:n0}", Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "CoursePrice").ToString()));
                lblUnit.Text = DataBinder.Eval(e.Item.DataItem, "CourseUnit").ToString();


            }

        }
        catch (Exception ex)
        {

            throw;
        }


    }
}