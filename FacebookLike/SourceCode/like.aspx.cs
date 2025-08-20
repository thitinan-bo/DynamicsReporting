using Facebook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class like : WebBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(this.LoginEventSession.AccessToken))
        {
            var accessToken = this.LoginEventSession.AccessToken;
            var client = new FacebookClient(accessToken);
            dynamic me = client.Get("me");
            if (CheckUserLikesPage(me.id, pageId, accessToken))
            {
                Response.Redirect("betakey.aspx");
            }
            else
            {
                dvLike.InnerHtml = "<div class='fb-like-box' data-href='https://www.facebook.com/PSO2PLAYPARK' data-colorscheme='light' data-show-faces='false' data-header='false' data-stream='false' data-show-border='false'></div>";
            }
        }
    }

    private bool CheckUserLikesPage(string fbid, string pageid, string accesstoken)
    {
        bool result = false;
        string url = "https://graph.facebook.com/" + fbid + "/likes/" + pageid + "?access_token=" + accesstoken;
        try
        {
            string jsonString = new System.Net.WebClient().DownloadString(url);
            FBData objDic = new FBData();
            JavaScriptSerializer obj1 = new JavaScriptSerializer();
            objDic = obj1.Deserialize<FBData>(jsonString);
            if (objDic.data.Count > 0)
            {
                result = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }
}