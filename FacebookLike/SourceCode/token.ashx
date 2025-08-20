<%@ WebHandler Language="C#" Class="token" %>

using System;
using System.Web;

public class token : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        var accessToken = context.Request["accessToken"];
        context.Session["AccessToken"] = accessToken;

        context.Response.Redirect("like.aspx");
    }
    public bool IsReusable
    {
        get { return false; }
    }
}