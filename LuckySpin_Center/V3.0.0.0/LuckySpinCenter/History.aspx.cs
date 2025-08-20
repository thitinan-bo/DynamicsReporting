using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class History : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                if (EventLogin.IsLogin == true)
                {
                    GetClassImages();
                    ShowHistoryGetitem();                    
                }
                else
                {
                    Response.Redirect(PageLogin);
                }
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error Page_Load : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("History.aspx ", "Error Page_Load | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | Exception : " + ex.Message.ToString());
        }
    }

    protected void GetClassImages()
    {
        try
        {
            ltrfavicon.Text = "<link rel=\"shortcut icon\" href=\"https://media-web.playpark.com/lucky-spin-feature-feature/css/" + EventLogin.GameServiceID + "/ico/favicon.png\">";
            ltrbootstrap.Text = "<link rel=\"stylesheet\" href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/bootstrap.min.css\">";
            ltrpopper.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/popper.min.js\"></script>";
            ltrawesome.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/font-awesome.min.css\" rel =\"stylesheet\">";
            ltrplaypark.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/playpark.custom.css\" rel=\"stylesheet\">";
            ltrtemplate.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/template-img-luckyspin.css\" rel=\"stylesheet\">";
            ltrhover.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/hover.css\" rel=\"stylesheet\">";
            ltrjquery.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/jquery.min.js\"></script>";
            ltrbootsrapJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/bootstrap.min.js\"></script>";
            ltrplayparkJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/playpark.custom.js\"></script>";
            ltrheader.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-header-title-inv.png\" class=\"img-fluid invisible\">";
            ltrbtnback.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-btn-back.png\" class=\"invisible img-fluid\">";
            ltrsectionhist.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-title-section.png\" class=\"img-fluid invisible\">";
            ltrfooter.Text = "©2018 Asiasoft Corporation Public Company Limited. All rights reserved.";
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetClassImages : " + ex.Message.ToString() + " **'); window.location.href='" + PageHistory + "';", true);
            Insert_TransctLog("History.aspx ", "Error GetClassImages | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
    }

    protected void ShowHistoryGetitem()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            rptHistoryGetItem.DataSource = wsluckyspin.HistoryGetItem(EventLogin.UserIdx, EventLogin.EventIdx);
            rptHistoryGetItem.DataBind();
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error ShowHistoryGetitem : " + ex.Message.ToString() + " **'); window.location.href='" + PageHistory + "';", true);
            Insert_TransctLog("History.aspx ", "Error ShowHistoryGetitem | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }

    protected void rptHistoryGetItem_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        try
        {
            Label lblItemName = (Label)e.Item.FindControl("lblItemName");
            Label lblItemDate = (Label)e.Item.FindControl("lblItemDate");
            Label lblItemTime = (Label)e.Item.FindControl("lblItemTime");
            Label lblItemCode = (Label)e.Item.FindControl("lblItemCode");

            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
            {
                DateTime date;
                lblItemName.Text = DataBinder.Eval(e.Item.DataItem, "ItemName").ToString();
                date = Convert.ToDateTime(DataBinder.Eval(e.Item.DataItem, "UserGetDate").ToString());
                lblItemDate.Text = date.ToString("yyyy-MM-dd");
                lblItemTime.Text = date.ToString("HH:mm:ss");
                lblItemCode.Text = DataBinder.Eval(e.Item.DataItem, "ItemCode").ToString();
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error ShowHistoryGetitem : " + ex.Message.ToString() + " **'); window.location.href='" + PageHistory + "';", true);
            Insert_TransctLog("History.aspx ", "Error rptHistoryGetItem | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | Exception : " + ex.Message.ToString());
        }
    }
}