<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="NewOrder.aspx.cs" Inherits="NewOrder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">



    <!-- ข้อมูลทั่วไป -->
    <div class="col-lg-12">
        <div class="card mb-4">
            <div class="card-header py-3">
                <h6 class="m-0 font-weight-bold text-primary">ข้อมูลลูกค้า : ข้อมูลทั่วไป </h6>
            </div>
            <div class="card-body">
                <div class="form-group row">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">HN</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtHNno" runat="server" class="form-control" ReadOnly></asp:TextBox>
                    </div>
                </div>

                <div class="form-group row">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">ชื่อ</label>
                    <div class="col-sm-3">

                        <asp:TextBox ID="txtName" runat="server" class="form-control" ReadOnly></asp:TextBox>
                    </div>
                    <label for="inputEmail3" class="col-sm-2 col-form-label">นามสกุล</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtlastName" runat="server" class="form-control" ReadOnly></asp:TextBox>
                    </div>

                </div>
                <div class="form-group row">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">ชื่อเล่น</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtNickName" runat="server" class="form-control" ReadOnly></asp:TextBox>
                    </div>


                </div>



            </div>

        </div>
    </div>


    <!-- ผ้ให้บริการ -->
    <div class="col-lg-12">
        <div class="card mb-4">
            <div class="card-header py-3">
                <h6 class="m-0 font-weight-bold text-primary">ผู้ให้บริการ</h6>
            </div>
            <div class="card-body">

                <div class="form-group row">

                    <asp:Label ID="Label3" runat="server" Text="ประเภทผู้ให้บริการ :" class="col-sm-2 col-form-label"></asp:Label>
                    <div class="col-sm-3">
                        <asp:DropDownList ID="ddlSaleType" class="col-sm-12 col-form form-control" runat="server">
                        </asp:DropDownList>
                    </div>

                    <asp:Label ID="Label4" runat="server" Text="เลือก พนักงาน :" class="col-sm-2 col-form-label"></asp:Label>

                    <div class="col-sm-3">
                        <asp:DropDownList ID="ddlEmp" class="col-sm-12 col-form form-control" runat="server">
                        </asp:DropDownList>
                    </div>

                </div>
                <div class="form-group row">
                    <asp:Button ID="btnAddSale" runat="server" Text="Save" class="btn btn-primary" OnClick="btnAddSale_Click" />
                </div>

                <asp:Repeater ID="RptSale" runat="server">
                    <HeaderTemplate>

                        <table class="table align-items-center table-flush table-hover" id="dataTableHover">

                            <thead class="thead-light">
                                <tr>
                                    <th>ประเภทผู้ให้บริการ</th>
                                    <th>ชื่อผู้ให้บริการ</th>
                                    <th>ค่าคอม </th>
                                    <th>ลบ </th>
                                </tr>
                            </thead>

                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>

                        <tr>
                            <th>
                                <asp:LinkButton ID="lblSaleType" class="btn btn-info mb-1" runat="server"> ประเภทผู้ให้บริการ </asp:LinkButton>
                            </th>
                            <th>
                                <asp:Label ID="lblEmpName" runat="server" Text="Label"></asp:Label>
                            </th>
                            <th>
                                <asp:Label ID="lblCom" runat="server" Text="Label"></asp:Label></th>

                            <th>
                                <asp:LinkButton ID="lbtnqueue" class="btn btn-sm btn-primary" runat="server"> ลบ </asp:LinkButton>
                            </th>
                        </tr>



                    </ItemTemplate>
                    <FooterTemplate>
                        </tbody>  </table>
                    </FooterTemplate>
                </asp:Repeater>

            </div>

        </div>
    </div>

    <!-- Order Detail -->
    <div class="col-lg-12">
        <div class="card mb-4">
            <div class="card-header py-3">
                <h6 class="m-0 font-weight-bold text-primary">รายละเอียดการใช้ บริการ </h6>
            </div>
            <div class="card-body">

                <div class="form-group row">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">Order No :</label>

                    <div class="col-sm-3">
                        <asp:TextBox ID="txtOrder" runat="server" class="form-control" ReadOnly></asp:TextBox>
                    </div>


                    <label for="inputEmail3" class="col-sm-2 col-form-label">Invoice No :</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtInvoice" runat="server" class="form-control"></asp:TextBox>
                    </div>

                </div>


                <div class="form-group row">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">ประเภท คลอส  </label>
                    <div class="col-sm-3">
                        <asp:DropDownList ID="ddlCourseType" class="col-sm-12 col-form form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged">
                        </asp:DropDownList>

                    </div>
                    <label for="inputEmail3" class="col-sm-2 col-form-label">เลือก คลอส </label>
                    <div class="col-sm-3">
                        <asp:DropDownList ID="ddlCourse" class="col-sm-12 col-form form-control" runat="server">
                        </asp:DropDownList>
                    </div>
                </div>



                <asp:Repeater ID="RptCourseDetail" runat="server">
                    <HeaderTemplate>

                        <table class="table align-items-center table-flush table-hover" id="dataTableHover">

                            <thead class="thead-light">
                                <tr>
                                    <th>HN</th>
                                    <th>ชื่อ</th>
                                    <th>นามสกุล</th>
                                    <th>ชื่อเล่น</th>
                                    <th>เบอร์โทร </th>
                                    <th>ค้างชำระ </th>
                                    <th>ส่งเข้าคิวตรวจ </th>
                                </tr>
                            </thead>

                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>

                        <tr>
                            <th>
                                <asp:LinkButton ID="lbtnHNno" class="btn btn-info mb-1" runat="server">HN No</asp:LinkButton>
                            </th>
                            <th>
                                <asp:Label ID="lblName" runat="server" Text="Label"></asp:Label>
                            </th>
                            <th>
                                <asp:Label ID="lblLastName" runat="server" Text="Label"></asp:Label></th>
                            <th>
                                <asp:Label ID="lblNickName" runat="server" Text=""></asp:Label></th>
                            <th>
                                <asp:Label ID="lblTel" runat="server" Text=""></asp:Label></th>
                            <th>
                                <asp:Label ID="lblOverdue" runat="server" Text="0"></asp:Label></th>
                            <th>
                                <asp:LinkButton ID="lbtnqueue" class="btn btn-sm btn-primary" runat="server"> ส่งเข้าคิวตรวจ </asp:LinkButton>
                            </th>
                        </tr>



                    </ItemTemplate>
                    <FooterTemplate>
                        </tbody>  </table>
                    </FooterTemplate>
                </asp:Repeater>

            </div>
        </div>
    </div>



    <%-- Group btn--%>
    <div class="card-body">
        <div class="form-group row">
            <div class="col-sm-10">
                <asp:Button ID="btnAddNew" runat="server" Text="Save" class="btn btn-primary" OnClick="btnAddNew_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" class="btn btn-primary" OnClick="btnClear_Click" />
            </div>
        </div>
    </div>
    </div>
    </div>








</asp:Content>
