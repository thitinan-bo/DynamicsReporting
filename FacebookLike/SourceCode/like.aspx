<%@ Page Title="" Language="C#" MasterPageFile="~/theme.master" AutoEventWireup="true" CodeFile="like.aspx.cs" Inherits="like" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table width="100%" border="0" cellpadding="0" cellspacing="0" style="height: 250px">
        <tr align="center">
            <td>
                <div id="fb-root"></div>
                <script>
                    window.fbAsyncInit = function () {
                        FB.init({
                            appId: '524790774222649', // App ID
                            status: true, // check login status
                            cookie: true, // enable cookies to allow the server to access the session
                            xfbml: true  // parse XFBML
                        });

                        /*var page_like_or_unlike_callback = function (url, html_element) {
                            console.log("page_like_or_unlike_callback");
                            console.log(url);
                            console.log(html_element);
                        }*/

                        // In your onload handler
                        FB.Event.subscribe('edge.create', function (url, html_element) {
                            var form = document.createElement("form");
                            form.setAttribute("method", 'post');
                            form.setAttribute("action", '/SourceCode/betakey.aspx');
                            form.submit();
                        });
                        

                        // Additional initialization code here
                        FB.Event.subscribe('auth.authResponseChange', function (response) {
                            if (response.status === 'connected') {
                                // the user is logged in and has authenticated your
                                // app, and response.authResponse supplies
                                // the user's ID, a valid access token, a signed
                                // request, and the time the access token 
                                // and signed request each expire
                                var uid = response.authResponse.userID;
                                var accessToken = response.authResponse.accessToken;

                                // TODO: Handle the access token
                                // Do a post to the server to finish the logon
                                // This is a form post since we don't want to use AJAX
                                var form = document.createElement("form");
                                form.setAttribute("method", 'post');
                                form.setAttribute("action", '/SourceCode/token.aspx');

                                var field = document.createElement("input");
                                field.setAttribute("type", "hidden");
                                field.setAttribute("name", 'accessToken');
                                field.setAttribute("value", accessToken);
                                form.appendChild(field);

                                document.body.appendChild(form);
                                form.submit();

                            } else if (response.status === 'not_authorized') {
                                // the user is logged in to Facebook, 
                                // but has not authenticated your app
                            } else {
                                // the user isn't logged in to Facebook.
                            }
                        });
                    };

                    // Load the SDK Asynchronously
                    (function (d) {
                        var js, id = 'facebook-jssdk', ref = d.getElementsByTagName('script')[0];
                        if (d.getElementById(id)) { return; }
                        js = d.createElement('script'); js.id = id; js.async = true;
                        js.src = "//connect.facebook.net/en_US/all.js";
                        ref.parentNode.insertBefore(js, ref);
                    }(document));
                </script>
                <div id="dvLike" runat="server"></div>
            </td>
        </tr>
    </table>
</asp:Content>

