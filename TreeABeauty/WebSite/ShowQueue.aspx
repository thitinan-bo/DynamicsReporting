<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ShowQueue.aspx.cs" Inherits="ShowQueue" %>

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
                                    <asp:Label ID="Label1" runat="server" Text="Queue"></asp:Label>
                                </div>

                            </div>

                        </div>
                    </div>
                    <div class="table-responsive p-3">

                        <asp:Repeater ID="RptShowQueue" runat="server" OnItemDataBound="RptShowQueue_ItemDataBound">
                            <HeaderTemplate>

                                <table class="table align-items-center table-flush table-hover" id="dataTableHover">

                                    <thead class="thead-light">
                                        <tr>
                                            <th>Queue No</th>
                                            <th>วันเวลา </th>
                                            <th>HN NO</th>
                                            <th>ชื่อ</th>
                                            <th>นามสกุล </th>
                                            <th>ชื่อเล่น  </th>
                                            <th>Cancel  </th>
                                        </tr>
                                    </thead>

                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>

                                <tr>
                                    <th>
                                        <asp:LinkButton ID="lblQueueNo" class="btn btn-info mb-1" runat="server" OnClick="lblQueueNo_Click">รับคิว </asp:LinkButton>
                                    </th>
                                    <th>
                                        <asp:Label ID="lblQueueDate" runat="server" Text="Label"></asp:Label>
                                    </th>
                                    <th>
                                        <asp:Label ID="lblHNNO" runat="server" Text="Label"></asp:Label></th>
                                    <th>
                                        <asp:Label ID="lblName" runat="server" Text=""></asp:Label></th>
                                    <th>
                                        <asp:Label ID="lblLastName" runat="server" Text=""></asp:Label></th>
                                    <th>
                                        <asp:Label ID="lblNickName" runat="server" Text=""></asp:Label></th>
                                    <th>
                                        <asp:LinkButton ID="lbtnCencelQ" class="btn btn-danger mb-1" runat="server" OnClick="lbtnCencelQ_Click"> ยกเลิกคิว </asp:LinkButton>
                                    </th>
                                </tr>



                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>



                        <div class="alert alert-secondary" role="alert" runat="server" visible="false">
                            <asp:Label ID="lblalert" runat="server" Text="Label"></asp:Label>
                        </div>



                    </div>
                </div>
            </div>
        </div>






    </div>
</asp:Content>

