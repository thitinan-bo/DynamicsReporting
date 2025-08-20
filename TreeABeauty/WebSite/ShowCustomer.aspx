<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ShowCustomer.aspx.cs" Inherits="ShowCustomer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <div class="container-fluid" id="container-wrapper">
        <div class="d-sm-flex align-items-center justify-content-between mb-4">
        </div>

        <!-- Row -->
        <div class="row">


            <!-- DataTable with Hover -->
            <div class="col-lg-12">
                <div class="card mb-4">

                    <div class="col-lg-12">
                        <div>

                            <div class="card-body">

                                <div class="form-group row">
                                    <asp:Label ID="Label1" runat="server" Text="ค้นหาจาก :" class="col-sm-2 col-form-label"></asp:Label>
                                    <asp:DropDownList ID="ddlsearchType" class="col-sm-3 col-form form-control" runat="server">
                                        <asp:ListItem Value="0">HN No</asp:ListItem>
                                        <asp:ListItem Value="1">ชื่อ</asp:ListItem>
                                        <asp:ListItem Value="2">นามสกุล</asp:ListItem>
                                        <asp:ListItem Value="3">ชื่อเล่น</asp:ListItem>
                                        <asp:ListItem Value="4">เบอร์โทร</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtsearch" class="col-sm-3 col-form form-control" runat="server"></asp:TextBox>
                                    <asp:Button ID="btnSearch" class="btn btn-primary mb-1" runat="server" Text="ค้นหา" OnClick="btnSearch_Click" />

                                    <asp:Button ID="btnAddNew" class="btn btn-success mb-1" runat="server" Text="เพิ่มใหม่" OnClick="btnAddNew_Click" />


                                </div>

                            </div>

                        </div>
                    </div>
                    <div class="table-responsive p-3">

                        <asp:Repeater ID="RptCustomer" runat="server" OnItemDataBound="RptCustomer_ItemDataBound">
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
                                        <asp:LinkButton ID="lbtnHNno" class="btn btn-info mb-1" runat="server" OnClick="lbtnHNno_Click">HN No</asp:LinkButton>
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
                                        <asp:LinkButton ID="btnAddQueue" class="btn btn-sm btn-primary" runat="server" OnClick="btnAddQueue_Click"> ส่งเข้าคิวตรวจ </asp:LinkButton>
                                    </th>
                                </tr>



                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>



                        <%--   <div class="alert alert-secondary" role="alert" runat="server" visible="false">
                            <asp:Label ID="lblalert" runat="server" Text="Label"></asp:Label>
                        </div>--%>
                    </div>
                </div>
            </div>
        </div>
        <!--Row-->





    </div>

    <script>
        function Alter_complete(msg) {

            Swal.fire({
                position: 'center',
                icon: 'success',
                title: 'Your work has been saved',
                text: msg,
                showConfirmButton: false,
                timer: 3000
            })
        }

        function Alter_incomplete(msg) {
            Swal.fire({
                position: 'center',
                icon: 'error',
                title: 'Oops...',
                text: msg,
                timer: 3000
            })
        }
    </script>




</asp:Content>

