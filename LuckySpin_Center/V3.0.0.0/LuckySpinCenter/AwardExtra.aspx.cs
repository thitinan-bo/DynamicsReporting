using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsLuckySpinCenter;

public partial class AwardExtra : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (!Page.IsPostBack)
            {
                if (EventLogin.IsLogin == true)
                {
                    if (EventLogin.AwardExtraType == 1)
                    {

                        if (EventLogin.ItemPontExtra >= EventLogin.CountExtra)
                        {
                            GetClassImages();
                            GetAwardExtra();

                        }
                        else
                        {
                            Response.Redirect(PageEvent);
                        }
                    }
                    else
                    {
                        Response.Redirect(PageEvent);
                    }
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
            Insert_TransctLog("AwardExtra.aspx ", "Error Page_Load | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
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
            ltrsweetalert2.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/js/sweetalert2.all.js\"></script>";
            ltrheader.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-header-title-inv.png\" class=\"img-fluid invisible\">";
            ltrbtnback.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-btn-back.png\" class=\"invisible img-fluid\">";
            ltrsectionhist.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/template-title-section.png\" class=\"img-fluid invisible\">";
            ltrfooter.Text = "©2018 Asiasoft Corporation Public Company Limited. All rights reserved.";
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetClassImages : " + ex.Message.ToString() + " **'); window.location.href='" + PageHistory + "';", true);
            Insert_TransctLog("AwardExtra.aspx ", "Error GetClassImages | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
    }

    protected void GetItemExtraList()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            ReturnDataItem[] data = wsluckyspin.ItemAwardExtraList(EventLogin.UserIdx, EventLogin.EventIdx);
            if (data.Count() > 0)
            {
                string ImportList = String.Empty;
                string tblImportList = String.Empty;
                int i = 1;
                foreach (ReturnDataItem item in data)
                {
                    if (item.StatusGet == 0)
                    {
                        string ItemID = MISCoreLibrary.ClsEncrypt.EncryptURL_STD(item.ItemID.ToString(), KEY, SULT);
                        string Point = MISCoreLibrary.ClsEncrypt.EncryptURL_STD(item.Point.ToString(), KEY, SULT);
                        tblImportList += "<div class=\"col-6 col-lg-4 px-1\">";
                        tblImportList += "<div class=\"card-reward-wrapper px-2\">";
                        tblImportList += "<div class=\"row\">";
                        tblImportList += "<div class=\"col-12\">";
                        tblImportList += "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/reward-card-" + i + ".png\" class=\"img-fluid reward-sell-card\">";
                        tblImportList += "</div></div>";
                        tblImportList += "<div class=\"row mt-2\">";
                        tblImportList += "<div class=\"col-12\">";
                        tblImportList += "<input type=\"button\" onclick=\"GetItemExtra('" + ItemID + "', '" + Point + "')\" id=\"btnGetitem\" value=\"แลกรับ\" class=\"w-100 theme-btn-clame-reward active\"/>";
                        tblImportList += "</div></div></div></div>";
                    }
                    else
                    {
                        tblImportList += "<div class=\"col-6 col-lg-4 px-1\">";
                        tblImportList += "<div class=\"card-reward-wrapper px-2\">";
                        tblImportList += "<div class=\"row\">";
                        tblImportList += "<div class=\"col-12\">";
                        tblImportList += "<img src=\"https://media-web.playpark.com/lucky-spin-feature/css/" + EventLogin.GameServiceID + "/images/reward-card-" + i + ".png\" class=\"img-fluid reward-sell-card\">";
                        tblImportList += "</div></div>";
                        tblImportList += "<div class=\"row mt-2\">";
                        tblImportList += "<div class=\"col-12\">";
                        tblImportList += "<a href=\"javascript: void(0)\" class=\"w-100 theme-btn-clame-reward disable\" onclick=\"reward_incomplete()\">แลกรับ </a>";
                        tblImportList += "</div></div></div></div>";
                    }
                    i++;
                }
                ImportList += tblImportList;
                ltritemextralist.Text = ImportList;
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetItemExtraList : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("AwardExtra.aspx ", "Error GetItemExtraList | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }

    protected void lbtnGetItemExtra_Click(object sender, EventArgs e)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        wsSWMItemCode.SWMItemCodeSoapClient wsswmitemcode = new wsSWMItemCode.SWMItemCodeSoapClient();
        wsSWMItemCode.ItemcodeFixOwner_Result FixSWM = new wsSWMItemCode.ItemcodeFixOwner_Result();

        try
        {
            int Result = int.MinValue;
            string ItemID = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(hidItemID.Value.ToString(), KEY, SULT);
            string Point = MISCoreLibrary.ClsDecrypt.DecryptURL_STD(hidPoint.Value.ToString(), KEY, SULT);

            if (ItemID == "" || ItemID == null && Point == "" || Point == null)
            {
                ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **'); window.location.href='" + PageAwardExtra + "';", true);
            }
            else
            {
                ReturnDataItem GetItem = wsluckyspin.UserGetItemAwardExtra(EventLogin.UserIdx, Convert.ToInt32(ItemID), EventLogin.EventIdx);
                ShowMsgFixOwner(GetItem.ItemID, GetItem.ItemCode, GetItem.ItemName, GetItem.UserGetItem);

                //switch (GetItem.UserGetItem)
                //{
                //    case ResultUserGetItem.Success:
                //        switch (EventLogin.GameServiceID)
                //        {
                //            case 277:
                //              //  FixSWM = wsswmitemcode.Itemcode_FixOwner(EventLogin.UserID, GetItem.ItemCode);
                //             //   Result = (int)FixSWM.errorcode;
                //                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "reward_complete('" + GetItem.ItemCode + "')", true);
                //                GetItemExtraList();
                //                break;
                //        }
                //        break;
                //        //case ResultUserGetItem.ItemOutofStock:
                //        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "reward_complete('0')", true);
                //        //    break;
                //        //case ResultUserGetItem.UpdateError:
                //        //    break;
                //        //case ResultUserGetItem.InsertError:
                //        //    break;
                //        //case ResultUserGetItem.ErrorOther:
                //        //    break;
                //}
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGetItemExtra : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("AwardExtra.aspx ", "Error lbtnGetItemExtra | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }


    protected void GetAwardExtra()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            ReturnMission data = wsluckyspin.CountAwardExtra(EventLogin.UserIdx, EventLogin.EventIdx);

            if (data.PointExtra >= EventLogin.ItemPontExtra)
            {
                GetItemExtraList();
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            wsluckyspin.Close();
        }


    }

    protected void ShowMsgFixOwner(int ItemID, string ItemCode, string ItemName, ResultUserGetItem resultGetItem)
    {
        FixItemCodeGame FixItem = new FixItemCodeGame();

        string MsgScript = String.Empty;

        switch (resultGetItem)
        {
            case ResultUserGetItem.Success:
                FixItem.FixOwner(EventLogin.UserID, ItemCode, EventLogin.GameServiceID);
                MsgScript = "reward_complete('" + ItemCode + "')";
                break;
            case ResultUserGetItem.UserFound:
            case ResultUserGetItem.PointNotUse:
            case ResultUserGetItem.PointFound:
            case ResultUserGetItem.NoITem:
            case ResultUserGetItem.ItemOutofStock:
            case ResultUserGetItem.UpdatePointError:
            case ResultUserGetItem.UpdateStockError:
            case ResultUserGetItem.UserGetItemError:
            case ResultUserGetItem.ErrorOther:
            default:
                MsgScript = "reward_complete('0')";
                break;
        }

        ScriptManager.RegisterStartupScript(this, base.GetType(), "Pop", MsgScript, true);


    }



}