using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;

/// <summary>
/// Summary description for Webbase
/// </summary>
public class Webbase : System.Web.UI.Page
{

    protected const string SessionAdminData = "SessionAdmin";
    protected string SessionDataConfig = "SessionDataConfig";


    public const String PageShowCustomer = "ShowCustomer.aspx";
    public const String PageCustomerDetail = "CustomerDetail.aspx";
    public const String PageShowQueue = "ShowQueue.aspx";
    public const String PageShowCourse = "ShowCourse.aspx";

    public const String PageNewOrder = "NewOrder.aspx";

    public const string FORMATDATE = "dd-MMM-yyyy";

    public CultureInfo CultureUs = new CultureInfo("en-US");


    public Webbase()
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US");
        Thread.CurrentThread.CurrentUICulture = CultureInfo.CreateSpecificCulture("en-US");
    }
    public void ClearCache()
    {
        Response.Expires = 0;
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.CacheControl = "no-cache";
    }


    //public void ModalShowMsg(string ModalMsg, string ModalHead)
    //{

    //    //lblModalHead.Text = "Success!";
    //    //lblModalMsg.Text = "Success!";
    //    ScriptManager.RegisterStartupScript(this, base.GetType(), "Pop", "openModalShowMsg();", true);



    //}



    protected void ModalShowMsg(string MsgScript)
    {
        ScriptManager.RegisterStartupScript(this, base.GetType(), "Pop", MsgScript, true);
    }


    public DataAdminProfile DataAdminDetail
    {
        get
        {
            DataAdminProfile inputData = new DataAdminProfile();
            if (Session[SessionAdminData] != null)
            {
                inputData = (DataAdminProfile)Session[SessionAdminData];
            }
            return inputData;
        }
        set
        {
            Session[SessionAdminData] = value;
        }
    }

    public class DataAdminProfile
    {
        public string adminId { get; set; }
        public int adminIdx { get; set; }
        public string adminLevel { get; set; }


    }

    public DataConfig DataConfigDetail
    {
        get
        {
            DataConfig inputData = new DataConfig();
            if (Session[SessionDataConfig] != null)
            {
                inputData = (DataConfig)Session[SessionDataConfig];
            }
            return inputData;
        }
        set
        {
            Session[SessionDataConfig] = value;
        }
    }

    public class DataConfig
    {
        public int cusId { get; set; }
    }

    public void KeepLog()
    {

    }
}