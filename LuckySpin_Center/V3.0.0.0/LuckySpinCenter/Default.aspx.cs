using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using wsLoginAmount;
using wsLuckySpinCenter;
using wsTREventCenter;

public partial class _Default : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        EventLogin = new EventSession();
        EventLogin.UserID = "THPP.501794201";//"INPP.20181220FF04F56";//"THPP.501794201";// "THPP.runtarao";
        EventLogin.Domain = "THPP";
        EventLogin.EventIdx = 21;
        EventLogin.IsLogin = true;
        // int GameServiceID = 269;
        LoadConfigEvent(EventLogin.EventIdx);
        GetUserInfoByEvent();

        //wsLoginAmount.LoginAmountCenterServiceSoapClient wsloginAmount = new wsLoginAmount.LoginAmountCenterServiceSoapClient();
        //ReturnCheckHourOnline resultCheckHourOnline = new ReturnCheckHourOnline();
        //resultCheckHourOnline = wsloginAmount.GetCheckHourOnline(EventLogin.UserID, "2020-01-29", "2020-01-29",GameServiceID);



        //BalancePoint();
        //GetMissionPoint();
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        EventLogin = new EventSession();
        EventLogin.UserID = "INPP.20190401F5CA3CD";
        EventLogin.EventIdx = 21;
        EventLogin.IsLogin = true;

        LoadConfigEvent(EventLogin.EventIdx);
        GetUserInfoByEvent();

    }



    protected ReturnCheckEvent LoadConfigEvent(int EventIdx)
    {

        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        ReturnCheckEvent data = new ReturnCheckEvent();

        try
        {
            data = wsluckyspin.ChkEvent(EventIdx);
            EventLogin.TypeTopUp = data.TypeTopUp;
            EventLogin.GameServiceID = data.GameServiceID;
            EventLogin.RefillStartDate = data.RefillStartDate;
            EventLogin.RefillEndDate = data.RefillEndDate;
            EventLogin.TypeTopUp = data.TypeTopUp;
            EventLogin.EventDatail = data.EventDetail;
            EventLogin.AwardExtraType = data.AwardExtraType;
            EventLogin.Currency = data.Currency;
            EventLogin.ItemPontExtra = data.PointExtra;

        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            wsluckyspin.Close();

        }
        return data;

    }

    private void GetUserInfoByEvent()
    {

        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();

        ReturnCheckUserInfo dataUserInfo = new ReturnCheckUserInfo();

        dataUserInfo = wsluckyspin.ChkUserInfo(EventLogin.UserID, EventLogin.EventIdx);
        EventLogin.UserIdx = dataUserInfo.UserIdx;


        try
        {

            if (EventLogin.TypeTopUp == 0)
            {
                Response.Redirect("Event.aspx", true);
            }
            else
            {
                Response.Redirect(PageLuckySpinTopUpCenter, false);
            }

        }
        catch (Exception ex)
        {

            throw;
        }
        finally
        {
            wsluckyspin.Close();

        }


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


    protected int GetMissionPoint()
    {
        wsLuckySpinCenter.ServiceSoapClient wsluckyspin = new wsLuckySpinCenter.ServiceSoapClient();
        CheckRefill GetBilingPoint = new CheckRefill();
        CheckLogin Getlogin = new CheckLogin();
        int MissionPoint = 0;
        int MissionType = 1;

        try
        {
            string UserID = "THPP.runtarao";
            string Domain = "THPP";
            int GameServiceID = 277;


            switch (MissionType)
            {
                case 1://เช็คล็อคอิน
                    MissionPoint = Getlogin.CheckLoginGame(GameServiceID, Domain, UserID);
                    break;
                case 2://เช็คเวลาออนไลน์
                    MissionPoint = 0;
                    break;
                case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                    MissionPoint = 3;
                    break;
                case 4://เช็คเติมเงิน        
                    DateTime RefillDate = DateTime.Now;
                    MissionPoint = GetBilingPoint.GetCashpoint(EventLogin.UserID, EventLogin.GameServiceID, EventLogin.Currency, RefillDate, RefillDate);
                    break;
                default:
                    break;
            }




        }
        catch (Exception ex)
        {

            throw;
        }


        return MissionPoint;

    }

}