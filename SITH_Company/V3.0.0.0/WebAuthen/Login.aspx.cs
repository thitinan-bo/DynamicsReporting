using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Login : Webbase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {





            if (!Page.IsPostBack)
            {
                //Clearcache();

                //if (Request.QueryString["mac"] != null)
                //{
                //    if (!String.IsNullOrEmpty(Request.QueryString["mac"].ToString()))
                //    {
                //        Session["mac"] = HttpUtility.UrlDecode(Request.QueryString["mac"].ToString());
                //    }

                //    if (!String.IsNullOrEmpty(Request.QueryString["siteID"].ToString()))
                //    {
                //        Session["siteID"] = HttpUtility.UrlDecode(Request.QueryString["siteID"].ToString());
                //    }


                //}
                //else
                //{
                //    Session["siteID"] = "1";
                //    Session["mac"] = "00:00:00:00:00:00";

                //}



                ltrLoginTitel.Text = Resources.Resource.ltrLoginTitel;

                txtPhoneNo.Attributes.Add("placeholder", Resources.Resource.txtPhoneplaceholder);
                //Remove ltrLoginWelcome.Text = Resources.Resource.ltrLoginWelcome;
                lbtnLogin.Text = Resources.Resource.lbtnLogin;
                lbtnNotyetRegister.Text = Resources.Resource.lbtnNotyetRegister;
            }

        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {

        }


    }

    protected void lbtnLogin_Click(object sender, EventArgs e)
    {
        ConnDB connDB = new ConnDB();
        string phoneNo = String.Empty;
        UserInfo userInfo = new UserInfo();
        CheckExpUser checkExpUser = new CheckExpUser();
        //UserProfile = new UserAccount();
        try
        {





            phoneNo = txtPhoneNo.Text;

            if (String.IsNullOrEmpty(phoneNo))
            {
                AlterShowMsg("Alter_incomplete('Invalid phone number' )");
                return;
            }

            if (phoneNo.Length < 10)
            {
                AlterShowMsg("Alter_incomplete(' Invalid phone number ' )");
                return;
            }


            if (chkAccept.Checked == false)
            {
                AlterShowMsg("Alter_incomplete('Check Accept : กรุณากด ยินยอมให้เก็บข้อมูลที่จำเป็น' )");
                return;
            }


            CheckReturnUser checkReturnUser = new CheckReturnUser();
            userInfo = connDB.GetProfilePhone(phoneNo);
            if (userInfo.UserinfoIdx > 0) // Check ซ้ำ
            {
                UserProfile.UserinfoIdx = userInfo.UserinfoIdx;
                UserProfile.UserPhoneNo = userInfo.UserPhoneNo;
                //UserProfile.UserMacAddress = Session["mac"].ToString();

                checkExpUser = connDB.CheckUser_exp(UserProfile.UserinfoIdx);
                switch (checkExpUser)
                {
                    case CheckExpUser.NoExp:

                        checkReturnUser = connDB.UpdateUserinfo(UserProfile.UserinfoIdx, UserProfile.UserPhoneNo, UserProfile.UserMacAddress);

                        MikrotikApi mikrotikApi = new MikrotikApi();


                        mikrotikApi.AlloweMac(UserProfile.UserPhoneNo, UserProfile.UserMacAddress);
                        mikrotikApi.Clear_authorized();
                        mikrotikApi.GetAndRemove(UserProfile.UserMacAddress);
                        Response.Redirect(PageResult, false);



                        break;

                    case CheckExpUser.Exp:
                        Response.Redirect(PageVerifyOTP, true);
                        break;

                    default:
                        Response.Redirect(PageLogin, true);
                        break;
                }

            }
            else
            {
                AlterShowMsg("Alter_incomplete(' Data not found Phone No , ยังไม่เคยลงทะเบียนเบอร์ มือถือ กรุณาลงทะเบียน' )");

            }
        }
        catch (Exception)
        {

            throw;
        }



    }

    protected void lbtnNotyetRegister_Click(object sender, EventArgs e)
    {
        Response.Redirect(PageRegister, true);
    }



}