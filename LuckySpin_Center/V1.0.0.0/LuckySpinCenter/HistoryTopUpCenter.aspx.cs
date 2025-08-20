using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HistoryTopUpCenter : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                if (EventLogin.CanLogin != true)
                {
                    Response.Redirect(PageLogin);
                }
                else
                {
                    GetClassImages();
                    ShowHistoryGetitem();
                }
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error Page_Load : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("HistoryTopUpCenter.aspx ", "Error Page_Load | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | Exception : " + ex.Message.ToString());
        }
    }

    protected void GetClassImages()
    {
        try
        {
            switch (EventLogin.GameServiceID)
            {
                case 259:
                    ltrlinkusditemcode.Text = "<div class=\"col\"><a href=\"https://tsonline.playpark.com/th-th/game-guide/how-to-use-itemcode/\" target=\"_blank\" class=\"smoothScroll template-btn-header1\">วิธีใช้ Item Code</a></div>";
                    break;
                case 277:
                    ltrlinkusditemcode.Text = "<div class=\"col\"><a href=\"https://swordsman.playpark.com/th-th/all-news/notice/item-code/\" target=\"_blank\" class=\"smoothScroll template-btn-header1\">วิธีใช้ Item Code</a></div>";
                    break;
            }
            ltrfavicon.Text = "<link rel=\"shortcut icon\" href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/ico/favicon.png\">";
            ltrbootstrap.Text = "<link rel=\"stylesheet\" href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/bootstrap.min.css\">";
            ltrpopper.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/popper.min.js\"></script>";
            ltrawesome.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/font-awesome.min.css\" rel =\"stylesheet\">";
            ltrplaypark.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/playpark.custom.css\" rel=\"stylesheet\">";
            ltrtemplate.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/template-img-luckyspin.css\" rel=\"stylesheet\">";
            ltrhover.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/hover.css\" rel=\"stylesheet\">";
            ltrjquery.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/jquery.min.js\"></script>";
            ltrbootsrapJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/bootstrap.min.js\"></script>";
            ltrplayparkJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/playpark.custom.js\"></script>";
            ltrheader.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/header-title.png\" class=\"img-fluid\">";
            ltrtitleitemcode.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/title-itemcode.png\" class=\"img-fluid\">";
            ltrfooter.Text = "©2018 Asiasoft Corporation Public Company Limited. All rights reserved.";
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetClassImages : " + ex.Message.ToString() + " **'); window.location.href='HistoryTopUpCenter.aspx';", true);
            Insert_TransctLog("HistoryTopUpCenter.aspx ", "Error GetClassImages | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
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
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error ShowHistoryGetitem : " + ex.Message.ToString() + " **'); window.location.href='HistoryTopUpCenter.aspx';", true);
            Insert_TransctLog("HistoryTopUpCenter.aspx ", "Error ShowHistoryGetitem | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | Exception : " + ex.Message.ToString());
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
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error ShowHistoryGetitem : " + ex.Message.ToString() + " **'); window.location.href='HistoryTopUpCenter.aspx';", true);
            Insert_TransctLog("HistoryTopUpCenter.aspx ", "Error rptHistoryGetItem | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | Exception : " + ex.Message.ToString());
        }
    }
}