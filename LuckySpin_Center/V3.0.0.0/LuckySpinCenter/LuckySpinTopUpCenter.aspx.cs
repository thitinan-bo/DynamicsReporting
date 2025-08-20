using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsLoginAmount;
using wsLuckySpinCenter;

public partial class LuckySpinTopUpCenter : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {



        try
        {

            if (!IsPostBack)
            {
                GetClassImages();
            }

            if (EventLogin.IsLogin == true)
            {
                BalancePoint();
                DisplayPoint();
                CountMission();
            }
            else
            {
                Response.Redirect(PageLogin);
            }

        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error Page_Load : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "?EventIdx=" + EventLogin.EncryptEventID + "';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error Page_Load | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
    }



    protected void CountMission()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            ReturnMission data = wsluckyspin.CountMission(EventLogin.UserIdx, EventLogin.EventIdx);
            EventLogin.TotalItemList = data.TotalItemList;


        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error CountMission : " + ex.Message.ToString() + " **'); window.location.href='LuckySpinTopUpCenter.aspx';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error CountMission | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }
    }

    protected void GetClassImages()
    {
        try
        {

            ltrfavicon.Text = "<link rel=\"shortcut icon\" href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/ico/favicon.png\">";
            ltrbootstrap.Text = "<link rel=\"stylesheet\" href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/bootstrap.min.css\">";
            ltrpopper.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/popper.min.js\"></script>";
            ltrplaypark.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/playpark.custom.css\" rel=\"stylesheet\">";
            ltrtemplate.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/template-img-luckyspin.css\" rel=\"stylesheet\">";
            ltrhover.Text = "<link href=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/hover.css\" rel=\"stylesheet\">";
            ltrjquery.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/jquery.min.js\"></script>";
            ltrbootsrapJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/bootstrap.min.js\"></script>";
            ltrplayparkJS.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/playpark.custom.js\"></script>";
            ltrsweetalert2.Text = "<script src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/sweetalert2.all.js\"></script>";
            ltrjqueryrotate.Text = "<script type=\"text/javascript\" src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/js/jQueryRotate.js\"></script>";
            ltrheader.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/header-title.png\" class=\"img-fluid\">";
            ltrsectionlistitem.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/title-listitem.png\" class=\"img-fluid\">";
            ltritemlist.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/reward-all.png\" class=\"my-5 img-fluid\">";
            ltrtitleluckyspin.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/title-luckyspin.png\" class=\"img-fluid \">";
            ltrroulette.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/roulette-main.png\" id=\"roulette\" class=\"img-fluid\">";
            ltrroulettestate.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/roulette-btn-state-1.png\" class=\"img-fluid invisible\">";
            ltrroulettepin.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/roulette-pin.png\" class=\"img-fluid\">";
            ltrhowtoplay.Text = "<img src=\"https://media-web.playpark.com/lucky-spin-promotions/css/" + EventLogin.GameServiceID + "/images/title-howtoplay.png\" class=\"img-fluid\">";
            ltrEventDetailList.Text = EventLogin.EventDatail;
            ltrnote1.Text = "หมายเหตุ : ทีมงานขอสงวนสิทธิ์ในการเปลี่ยนแปลงเงื่อนไข และ ของรางวัลโดยไม่ต้องแจ้งให้ทราบล่วงหน้า";
            ltrnote2.Text = "หมายเหตุ : ทีมงานขอสงวนสิทธิ์ในการเปลี่ยนแปลงเงื่อนไข และ ของรางวัลโดยไม่ต้องแจ้งให้ทราบล่วงหน้า";
            ltrfooter.Text = "©2018 Asiasoft Corporation Public Company Limited. All rights reserved.";
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetClassImages : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error GetClassImages | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
        }
    }

    protected void lbtnGetItemCode_Click(object sender, EventArgs e)
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        FixItemCodeGame FixItemCodeGame = new FixItemCodeGame();
        ReturnDataItem GetItem = new ReturnDataItem();
        try
        {

            // ตรวจสอบ แต้มใน ระบบ กับ แต้มที่ได้มาจาก Ncash ต้อง >  0 
            if ((EventLogin.DisplayPoint > 0))// && EventLogin.NCashPoint > 0)
            {
                GetItem = wsluckyspin.UserGetItem(EventLogin.UserIdx, EventLogin.EventIdx);

                ShowMsgFixOwner(GetItem.ItemID, GetItem.ItemCode, GetItem.ItemName, GetItem.UserGetItem);
                DisplayPoint();
            }
            else
            {
                // lbtnGetItemCode.Visible = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** สิทธิการกดสุ่มไม่เพียงพอ **','')", true);
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGetItemCode : " + ex.Message.ToString() + " **'); window.location.href='LuckySpinTopUpCenter.aspx';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error lbtnGetItemCode | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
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
                MsgScript = "random_number(" + ItemID + ",'" + ItemCode + "','" + ItemName + "'," + EventLogin.TotalItemList + " )";
                break;
            case ResultUserGetItem.UserFound:
                MsgScript = "random_number('0','**GetItem Error Code -1  เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')";
                break;
            case ResultUserGetItem.PointNotUse:
                MsgScript = "random_number('0','**GetItem Error Code -2   สิทธิการกดสุ่มไม่เพียงพอ **','')";
                break;
            case ResultUserGetItem.PointFound:
                MsgScript = "random_number('0','**GetItem Error Code -3  สิทธิการกดสุ่มไม่เพียงพอ **','')";
                break;
            case ResultUserGetItem.NoITem:
                MsgScript = "random_number('0','**GetItem Error Code -4  เกิดข้อผิดพลาด ไอเท็มหมด **','')";
                break;
            case ResultUserGetItem.ItemOutofStock:
                MsgScript = "random_number('0','**GetItem Error Code -5  เกิดข้อผิดพลาด ไอเท็มหมด **','')";
                break;
            case ResultUserGetItem.UpdatePointError:
                MsgScript = "random_number('0','**GetItem Error Code -6  เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')";
                break;
            case ResultUserGetItem.UpdateStockError:
                MsgScript = "random_number('0','**GetItem Error Code -7  เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')";
                break;
            case ResultUserGetItem.UserGetItemError:
                MsgScript = "random_number('0','**GetItem Error Code -8  เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')";
                break;
            case ResultUserGetItem.ErrorOther:
            default:
                MsgScript = "random_number('0','** -9 เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')window.location.href='" + PageLuckySpinTopUpCenter + "'";
                break;
        }


        ScriptManager.RegisterStartupScript(this, base.GetType(), "Pop", MsgScript, true);


    }



    protected void BalancePoint()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        CheckRefill GetBilingPoint = new CheckRefill();
        ResultUPDBalancePoint resultBalance = new ResultUPDBalancePoint();

        try
        {

            EventLogin.NCashPoint = GetBilingPoint.GetCashpoint(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.Currency, EventLogin.RefillStartDate, EventLogin.RefillEndDate);
            resultBalance = wsluckyspin.UPDBalancePoint(EventLogin.UserIdx, EventLogin.NCashPoint, EventLogin.EventIdx);

            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Update BalancePoint | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | NCashPoint : " + resultBalance + " | result  : " + resultBalance.ToString());

        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error   BalancePoint : " + ex.Message.ToString() + " **'); window.location.href='" + PageLogin + "';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error Update BalancePoint | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + "| Desc  :" + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();

        }
    }

    protected void DisplayPoint()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        ReturnCheckUserInfo result = new ReturnCheckUserInfo();

        try
        {
            result = wsluckyspin.GetBalancePoint(EventLogin.UserIdx, EventLogin.EventIdx);
            EventLogin.DisplayPoint = result.Point;
            lblDisplayPoint.Text = Convert.ToString(result.Point);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error GetBalancePointTSM : " + ex.Message.ToString() + " **'); window.location.href='LuckySpinTopUpCenter.aspx';", true);
            Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error GetBalancePoint | UserIdx : " + EventLogin.UserIdx + " | EventIdx : " + EventLogin.EventIdx + "  | result " + result.Point + " | Exception : " + ex.Message.ToString());
        }
        finally
        {
            wsluckyspin.Close();
        }

    }

    protected void lblLogOut_Click(object sender, EventArgs e)
    {
        try
        {
            ClearCache();

            Response.Redirect(PageLogin + "?EventIdx=" + EventLogin.EncryptEventID, false);
            EventLogin = new EventSession();

        }
        catch (Exception ex)
        {

            throw ex;
        }


    }



    //protected void lbtnGetItemCode_Click_BK(object sender, EventArgs e)
    //{
    //    wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
    //    try
    //    {
    //        //GetBalancePointTSM(0, 0);
    //        switch (EventLogin.GameServiceID)
    //        {
    //            case 259:
    //                #region TSM
    //                if (EventLogin.Point >= EventLogin.UsePoint)
    //                {
    //                    ReturnDataItem GetItem = wsluckyspin.UserGetItemTSM(EventLogin.UserIdx, EventLogin.EventIdx);
    //                    switch (GetItem.UserGetItem)
    //                    {
    //                        case ResultUserGetItem.Success:
    //                            //GetBalancePointTSM(EventLogin.UsePoint, 2);
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number(" + GetItem.ItemID + ",'" + GetItem.ItemName + "','" + GetItem.ItemCode + "'," + EventLogin.Chanel + ")", true);
    //                            break;
    //                        case ResultUserGetItem.ItemOutofStock:
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** ไอเทมหมด กรุณาแจ้งผู้ดูแลระบบ **','')", true);
    //                            break;
    //                        case ResultUserGetItem.UpdateError:
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** UpdateError **','')", true);
    //                            break;
    //                        case ResultUserGetItem.InsertError:
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** InsertError **','')", true);
    //                            break;
    //                        case ResultUserGetItem.ErrorOther:
    //                        default:
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')", true);
    //                            break;
    //                    }
    //                    Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "lbtnGetItemCode | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ItemID : " + GetItem.ItemID + " | ItemName : " + GetItem.ItemName + " | ItemCode : " + GetItem.ItemCode + " | Point : " + EventLogin.Point + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + GetItem.UserGetItem.ToString());
    //                }
    //                else
    //                {
    //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** สิทธิการกดสุ่มไม่เพียงพอ **','')", true);
    //                }
    //                #endregion
    //                break;
    //            case 277:
    //                #region SWM
    //                if (EventLogin.Point >= EventLogin.UsePoint)
    //                {
    //                    ReturnDataItem GetItem = wsluckyspin.UserGetItemTSM(EventLogin.UserIdx, EventLogin.EventIdx);
    //                    switch (GetItem.UserGetItem)
    //                    {
    //                        case ResultUserGetItem.Success:
    //                            //GetBalancePointTSM(EventLogin.UsePoint, 2);
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number(" + GetItem.ItemID + ",'" + GetItem.ItemName + "','" + GetItem.ItemCode + "'," + EventLogin.Chanel + ")", true);
    //                            break;
    //                        case ResultUserGetItem.ItemOutofStock:
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** ไอเทมหมด กรุณาแจ้งผู้ดูแลระบบ **','')", true);
    //                            break;
    //                        case ResultUserGetItem.UpdateError:
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** UpdateError **','')", true);
    //                            break;
    //                        case ResultUserGetItem.InsertError:
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** InsertError **','')", true);
    //                            break;
    //                        case ResultUserGetItem.ErrorOther:
    //                        default:
    //                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** เกิดข้อผิดพลาด กรุณาลองใหม่อีกครั้ง **','')", true);
    //                            break;
    //                    }
    //                    Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "lbtnGetItemCode | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | GameServiceID : " + EventLogin.GameServiceID + " | ItemID : " + GetItem.ItemID + " | ItemName : " + GetItem.ItemName + " | ItemCode : " + GetItem.ItemCode + " | Point : " + EventLogin.Point + " | EventIdx : " + EventLogin.EventIdx + " | Return : " + GetItem.UserGetItem.ToString());
    //                }
    //                else
    //                {
    //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Pop", "random_number('0','** สิทธิการกดสุ่มไม่เพียงพอ **','')", true);
    //                }
    //                #endregion
    //                break;
    //            default:
    //                break;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('** Error lbtnGetItemCode : " + ex.Message.ToString() + " **'); window.location.href='LuckySpinTopUpCenter.aspx';", true);
    //        Insert_TransctLog("LuckySpinTopUpCenter.aspx ", "Error lbtnGetItemCode | UserIdx : " + EventLogin.UserIdx + " | UserID : " + EventLogin.UserID + " | EventIdx : " + EventLogin.EventIdx + " | Exception : " + ex.Message.ToString());
    //    }
    //    finally
    //    {
    //        wsluckyspin.Close();
    //    }
    //}


}