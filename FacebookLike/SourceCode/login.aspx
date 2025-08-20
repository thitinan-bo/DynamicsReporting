<%@ Page Title="" Language="C#" MasterPageFile="~/theme.master" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table width="100%" border="0" cellpadding="0" cellspacing="0" style="height: 250px">
        <tr id="trLoginGateWay" runat="server" visible="true">
            <td>
                <ul id="double" runat="server">
                    <li id="liPPLogin" runat="server" visible="true">
                        <table>
                            <tr>
                                <td>
                                    <img src="images/txt-login-pp.jpg" alt="" /></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:ImageButton ID="imgbtnLoginPP" runat="server" ImageUrl="~/images/btn-pp-id.jpg" ToolTip="Login With PlayPark ID !!" OnClick="imgbtnGateWay_Click" />
                                </td>
                            </tr>
                        </table>
                    </li>
                    <li id="liFBLogin" runat="server" visible="true">
                        <table>
                            <tr>
                                <td>
                                    <img src="images/txt-login-fb.jpg" alt="" /></td>
                            </tr>
                            <tr align="center">
                                <td>
                                    <asp:ImageButton ID="imgbtnLoginFB" runat="server" ImageUrl="~/images/btn-fb-login.jpg" ToolTip="Login With Facebook ID !!" OnClick="imgbtnGateWay_Click" />
                                </td>
                            </tr>
                        </table>
                    </li>
                </ul>
            </td>
        </tr>
    </table>
</asp:Content>

