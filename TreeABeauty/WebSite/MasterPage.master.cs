using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    Webbase Webbase = new Webbase();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void lbtnShowCus_Click(object sender, EventArgs e)
    {
        Response.Redirect(Webbase.PageShowCustomer, false);
    }

    protected void lbtnqueue_Click(object sender, EventArgs e)
    {
        Response.Redirect(Webbase.PageShowQueue, false);        
    }

    protected void lbtnDoctor_Click(object sender, EventArgs e)
    {

    }

    protected void lbtnDrug_Click(object sender, EventArgs e)
    {

    }

    protected void lbtnDoctor_Click1(object sender, EventArgs e)
    {

    }

    protected void lbtnCourse_Click(object sender, EventArgs e)
    {
        Response.Redirect(Webbase.PageShowCourse, false);
    }
}
