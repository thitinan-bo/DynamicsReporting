<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CourseDetail.aspx.cs" Inherits="CourseDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- Basic Button -->


    <!-- Outline Buttons -->
    <div class="col-lg-12">
        <div class="card mb-4">
            <div class="card-header py-3">
                <h6 class="m-0 font-weight-bold text-primary">ข้อมูลคลอส </h6>
            </div>

            <div class="card-body">

                <div class="form-group row">

                    <label for="inputEmail3" class="col-sm-2 col-form-label">ชื่อคลอส   </label>
                    <div class="col-sm-3">

                        <asp:TextBox ID="txtName" runat="server" class="form-control"></asp:TextBox>
                    </div>
                    <label for="inputEmail3" class="col-sm-2 col-form-label">ราคา </label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtlastName" runat="server" class="form-control"></asp:TextBox>
                    </div>

                </div>
                <div class="form-group row">
                    <div class="col-sm-10">

                        <asp:Button ID="btnAddNew" runat="server" Text="Save" class="btn btn-primary" OnClick="btnAddNew_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" class="btn btn-primary" OnClick="btnClear_Click" />
                    </div>
                </div>
 

            </div>


<%--            <div class="card-header py-3">
                <h6 class="m-0 font-weight-bold text-primary">รายการยาที่ใช้ </h6>

            </div>--%>

         

            <div class="card-header py-3">
                <h6 class="m-0 font-weight-bold text-primary">รายการยาที่ใช้  </h6>
            </div>

            <div class="card-body">
       
                <div class="form-group row">
                   
                        <label for="inputEmail3" class="col-sm-3 col-form-label">ยาที่ใช้</label>
                        <div class="col-sm-3">
                            <asp:DropDownList ID="ddlsearchType" class="col-sm-6 col-form form-control" runat="server">
                                <asp:ListItem Value="0">ยา 1001 </asp:ListItem>
                                <asp:ListItem Value="1">ยา 1002 </asp:ListItem>
                                <asp:ListItem Value="2">ยา 1003</asp:ListItem>
                                <asp:ListItem Value="3">ยา 1004 </asp:ListItem>
                                <asp:ListItem Value="4">ยา 1005 </asp:ListItem>
                            </asp:DropDownList>
                        </div>

    <asp:Button ID="Add" runat="server" Text="Add" class="btn btn-primary" OnClick="btnAddNew_Click" />
                    
                </div>
            
            </div>
         
               

            <div class="card-body">

                <div class="form-group row">

                    <div class="table-responsive p-3">

                        <asp:Repeater ID="RptCourseDetail" runat="server" OnItemDataBound="RptCourseDetail_ItemDataBound">
                            <HeaderTemplate>

                                <table class="table align-items-center table-flush table-hover" id="dataTableHover">

                                    <thead class="thead-light">
                                        <tr>
                                            <th>ชื่อยา</th>
                                            <th>Remove </th>
                                        </tr>
                                    </thead>

                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>

                                <tr>

                                    <th>
                                        <asp:Label ID="lblDrugName" runat="server" Text=""></asp:Label>
                                    </th>
                                    <th>
                                        <asp:LinkButton ID="lbtnCancel" class="btn btn-danger mb-1" runat="server"> เอาออก </asp:LinkButton>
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
    </div>






    <!--  myModalShowMsg #9-->

    <div id="myModalShowMsg" class="modal fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="exampleModalLabel">
                        <asp:Label ID="lblModalHead" runat="server"></asp:Label>
                    </h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="alert alert-success" role="alert">

                        <h6><i class="fas fa-check"></i><b>
                            <asp:Label ID="lblModalMsg" runat="server" Text="Success! บันทึก ข้อมูลสำเร็จ"></asp:Label>

                        </b></h6>

                    </div>


                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>

                </div>
            </div>
        </div>
    </div>




</asp:Content>
