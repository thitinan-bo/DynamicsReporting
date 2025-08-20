using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Facebook;

public partial class login : WebBase
{

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void imgbtnGateWay_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton imgbtnGateWay = (ImageButton)sender;
            string domainID = imgbtnGateWay.ID.Substring(11);
            string[] code = new string[4];
            switch (domainID)
            {
                case "PP":
                    code = ConfigurationManager.AppSettings["PSO2INPP"].ToString().Split('|');
                    break;
                case "FB":
                    code = ConfigurationManager.AppSettings["PSO2INFB"].ToString().Split('|');
                    break;
                default:
                    code[0] = String.Empty;
                    code[1] = String.Empty;
                    code[2] = String.Empty;
                    code[3] = String.Empty;
                    break;
            }
            if (!String.IsNullOrEmpty(code[0]) && !String.IsNullOrEmpty(code[1]) && !String.IsNullOrEmpty(code[2]) && !String.IsNullOrEmpty(code[3]) && !String.IsNullOrEmpty(code[4]))
            {
                this.AuthenGateWay(code[0].ToString(), code[1].ToString(), code[2].ToString(), code[3].ToString(), code[4].ToString());
            }
            else
            {
                ClientScript.RegisterClientScriptBlock(typeof(Page), "", "alert('can not found partnerCode.');window.close();", true);
                return;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

}