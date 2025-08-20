using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Net;
using System.Xml;
using System.Data;
using Newtonsoft.Json;

namespace FacebookLogin
{
    public partial class login : System.Web.UI.Page
    {
        string appId = ConfigurationManager.AppSettings["AppId"];
        string appSecret = ConfigurationManager.AppSettings["AppSecret"];
        string redirectUrl = ConfigurationManager.AppSettings["RedirectUrl"];
        string scope = ConfigurationManager.AppSettings["scope"];
        private string access_token = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["code"] != null)
            {
                // Response.Redirect(string.Format("https://graph.facebook.com/oauth/access_token?client_id={0}&redirect_uri={1}&client_secret={2}&code={3}", appId, redirectUrl, appSecret, Request.QueryString["code"]));
                GetAccessTokenFromCode(appId, appSecret, redirectUrl, Request.QueryString["code"]);
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect(string.Format("https://www.facebook.com/dialog/oauth?client_id={0}&redirect_uri={1}&scope={2}", appId, redirectUrl, scope));
        }

        public string GetAccessTokenFromCode(string AppID, string AppSecret, string RedirectURL, string Code)
        {
            WebClient wc = new WebClient();
            string u2 = "https://graph.facebook.com/oauth/access_token?client_id=" + AppID + "&redirect_uri=" + RedirectURL + "&client_secret=" + AppSecret + "&code=" + Code + "&state=anytexthere";
            string access = wc.DownloadString(u2);
            access = access.Substring(access.IndexOf("access_token") + 13);
            if (access.Contains("&"))
            {
                string accesstoken = access.Substring(0, access.IndexOf("&"));
                string data = wc.DownloadString(string.Format("https://graph.facebook.com/v2.2/me/?access_token={0}", accesstoken));
                //           
                try
                {
                    string jsonString = string.Empty;
                    jsonString = data;

                    XmlDocument xd = new XmlDocument();
                    jsonString = "{ \"rootNode\": {" + jsonString.Trim().TrimStart('{').TrimEnd('}') + "} }";

                    xd = (XmlDocument)JsonConvert.DeserializeXmlNode(jsonString);
                    DataSet ds = new DataSet();
                    ds.ReadXml(new XmlNodeReader(xd));
                    GridView1.DataSource = ds;
                    GridView1.DataBind();

                }
                catch (Exception ex)
                {
                    Response.Write(ex.Message);
                }
            }

            return access;
        }


    }
}