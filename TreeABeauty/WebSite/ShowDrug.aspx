<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ShowDrug.aspx.cs" Inherits="ShowDrug" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
                                    <asp:Label ID="Label1" runat="server" Text="ค้นหาจากชื่อยา :" class="col-sm-2 col-form-label"></asp:Label>
                                  
                                    <asp:TextBox ID="txtsearch" class="col-sm-3 col-form form-control" runat="server"></asp:TextBox>
                                    <asp:Button ID="btnSearch" class="btn btn-primary mb-1" runat="server" Text="ค้นหา" OnClick="btnSearch_Click"/>

                                    <asp:Button ID="btnAddNew" class="btn btn-success mb-1" runat="server" Text="เพิ่มใหม่" OnClick="btnAddNew_Click"/>


                                </div>

                            </div>

                        </div>
                    </div>
                    <div class="table-responsive p-3">

                        <asp:Repeater ID="RptDrug" runat="server"  >
                            <HeaderTemplate>
                              <table class="table align-items-center table-flush table-hover" id="dataTableHover">
                                    <thead class="thead-light">
                                        <tr>
                                            <th>HN</th>
                                            <th>ชื่อ</th>                                          
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <th>
                                        <asp:LinkButton ID="lbtnHNno" class="btn btn-info mb-1" runat="server"  >HN No</asp:LinkButton>
                                    </th>
                                    <th>
                                        <asp:Label ID="lblName" runat="server" Text="Label"></asp:Label>
                                    </th>                                    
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
        <!--Row-->
    </div>
</asp:Content>

