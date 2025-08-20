<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ShowCourse.aspx.cs" Inherits="ShowCourse" %>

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
                                        <asp:ListItem Value="0">รหัส คลอส </asp:ListItem>
                                        <asp:ListItem Value="1">ชื่อ คลอส</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtsearch" class="col-sm-3 col-form form-control" runat="server"></asp:TextBox>
                                    <asp:Button ID="btnSearch" class="btn btn-primary mb-1" runat="server" Text="ค้นหา" OnClick="btnSearch_Click" />

                                    <asp:Button ID="btnAddNew" class="btn btn-success mb-1" runat="server" Text="เพิ่มใหม่" OnClick="btnAddNew_Click" />


                                </div>

                            </div>

                        </div>
                    </div>
                    <div class="table-responsive p-3">

                        <asp:Repeater ID="RptResultSearch" runat="server" OnItemDataBound="RptResultSearch_ItemDataBound">
                            <HeaderTemplate>

                                <table class="table align-items-center table-flush table-hover" id="dataTableHover">

                                    <thead class="thead-light">
                                        <tr>
                                            <th>รหัส คลอส</th>
                                            <th>ประเถท คลอส</th>
                                            <th>ชื่อ คลอส</th>
                                            <th>ราคา</th>
                                            <th>หน่วย </th>

                                        </tr>
                                    </thead>

                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>

                                <tr>
                                    <th>
                                        <asp:LinkButton ID="lbtnCourseCode" class="btn btn-info mb-1" runat="server" OnClick="lbtnCourseCode_Click">    </asp:LinkButton>
                                    </th>
                                    <th>
                                        <asp:Label ID="lblCourseType" runat="server" Text="Label"></asp:Label>
                                    </th>
                                    <th>
                                        <asp:Label ID="lblName" runat="server" Text="Label"></asp:Label>
                                    </th>
                                    <th>
                                        <asp:Label ID="lblprice" runat="server" Text="Label"></asp:Label></th>
                                    <th>
                                        <asp:Label ID="lblUnit" runat="server" Text=""></asp:Label></th>

                                </tr>



                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>



                    </div>
                </div>
            </div>
        </div>






    </div>
</asp:Content>

