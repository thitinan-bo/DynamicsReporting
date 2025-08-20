using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class NewOrder : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
           
            DisplayCourseType();
            DisplaySaleType();

            DisplayEmp();

        }



    }

    protected void btnAddNew_Click(object sender, EventArgs e)
    {

    }

    protected void btnClear_Click(object sender, EventArgs e)
    {

    }

    protected void RptCourseDetail_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {

    }

    protected void DisplayCourseDetail(int CourseTypeID)
    {

        ConDB conDB = new ConDB();
        int CourseID = 0;
        //int CourseTypeID = 0;
        ddlCourse.DataSource = conDB.ShowCourseDetail(CourseTypeID, CourseID);
        ddlCourse.DataTextField = "CourseName";
        ddlCourse.DataValueField = "CourseID";
        ddlCourse.DataBind();
    }


    protected void DisplayCourseType()
    {

        ConDB conDB = new ConDB();
        int CourseTypeID = 0;
        ddlCourseType.DataSource = conDB.ShowCourseType(CourseTypeID);
        ddlCourseType.DataTextField = "CourseTypeName";
        ddlCourseType.DataValueField = "CourseTypeID";
        ddlCourseType.SelectedValue = "1";
        ddlCourseType.DataBind();

        //CourseTypeID = Convert.ToInt32(ddlCourse.SelectedValue);
        DisplayCourseDetail(1);
    }


    protected void ddlCourse_SelectedIndexChanged(object sender, EventArgs e)
    {
        int CourseTypeID = Convert.ToInt32(ddlCourseType.SelectedValue);
        DisplayCourseDetail(CourseTypeID);
    }



    protected void DisplaySaleType()
    {

        ConDB conDB = new ConDB();

        ddlSaleType.DataSource = conDB.ShowSaleType();
        ddlSaleType.DataTextField = "SaleTypeName";
        ddlSaleType.DataValueField = "SaleTypeID";
        ddlSaleType.DataBind();


    }

    protected void DisplayEmp()
    {

        ConDB conDB = new ConDB();
        int EmpId = 0;
        ddlEmp.DataSource = conDB.ShowEmp(EmpId);
        ddlEmp.DataTextField = "EmpName";
        ddlEmp.DataValueField = "EmpID";

        ddlEmp.DataBind();

    }


    protected void btnAddSale_Click(object sender, EventArgs e)
    {

    }
}