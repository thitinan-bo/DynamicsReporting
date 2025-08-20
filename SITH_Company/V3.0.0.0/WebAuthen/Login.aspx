<%@ Page Title="" Language="C#" MasterPageFile="~/Main.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login"
    EnableEventValidation="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%--   <div class="login-wrapper my-auto">--%>
    <h1 class="login-title">
        <asp:Literal ID="ltrLoginTitel" runat="server"></asp:Literal>
    </h1>
    <form>
        <div class="form-group">
            <label for="email">
                <asp:Literal ID="ltrLoginWelcome" runat="server"></asp:Literal>
            </label>

            <asp:TextBox ID="txtPhoneNo" runat="server" type="tel" class="form-control" placeholder="0800000000" MaxLength="10"
                onkeypress="if(this.value.match(/\D/)) this.value=this.value.replace(/\D/g,'')"
                onkeyup="if(this.value.match(/\D/)) this.value=this.value.replace(/\D/g,'')"> </asp:TextBox>

            <%--required--%>


            <asp:Label ID="Label1" runat="server" lass="form-control" Text=" การใช้งานระบบ Hotspot/WiFi ทางระบบมีการเก็บรวมรวบข้อมูลเพื่อปฏิบัติตามพ.ร.บ.คอมพิวเตอร์  
พ.ร.บ.คุ้มครองข้อมูลส่วนบุคคล และเป็นข้อมูลของทางร้าน โดยไม่มีการเพื่อแพร่ข้อมูลหรือเอาไปใช้ประโยชน์ในเชิงอื่นๆ "> </asp:Label>


            <a href="Consents.aspx" target="_blank">คลิกเพิ่มอ่านเพิ่มเติม </a>



            <br />
            <br />
            <asp:CheckBox ID="chkAccept" runat="server" class="form-control" required />

            <asp:Label ID="Label2" runat="server" lass="form-control" Text="ข้าพเจ้าได้อ่านและยินยอมให้เก็บข้อมูลที่จำเป็น "></asp:Label>


            <asp:LinkButton ID="lbtnLogin" runat="server" class="btn btn-block login-btn" type="button" value="Login" OnClick="lbtnLogin_Click"> </asp:LinkButton>

            <br />
            <br />
            <br />


            <asp:LinkButton ID="lbtnNotyetRegister" runat="server" class="login-wrapper-footer-text" OnClick="lbtnNotyetRegister_Click"> </asp:LinkButton>

        </div>
    </form>
    <%--   </div>--%>
</asp:Content>

