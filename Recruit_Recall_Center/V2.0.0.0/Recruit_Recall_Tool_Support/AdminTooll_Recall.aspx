<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminTooll_Recall.aspx.cs" Inherits="AdminTooll_Recall" %>

<!DOCTYPE html>


<html>
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
    <meta name="description" content="">
    <meta name="author" content="">
    <link href="img/logo/logo.png" rel="icon">
    <title>Recruit_Recall_Tool_Support  </title>


    <%--============ THEME--%>
    <link href="vendor/fontawesome-free/css/all.min.css" rel="stylesheet" type="text/css">
    <link href="vendor/bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css">
    <link href="css/ruang-admin.css" rel="stylesheet" />
    <link href="vendor/datatables/dataTables.bootstrap4.min.css" rel="stylesheet" />
    <%--=====================================================--%>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="col-lg-12">
                <div class="card mb-4">
                    <div class="card-header py-3">
                        <h6 class="m-0 font-weight-bold text-primary">เลือก กิจกรรม และ ใส่ไอดี </h6>
                    </div>

                    <div class="card-body">

                        <div class="form-group row">
                            <label for="inputEmail3" class="col-sm-2 col-form-label">กิจกรรม </label>
                            <div class="col-sm-3">
                                <asp:DropDownList ID="ddlEvent" CssClass="form-control" runat="server">
                                </asp:DropDownList>
                            </div>

                            <label for="inputEmail3" class="col-sm-2 col-form-label">ID </label>
                            <div class="col-sm-3">

                                <asp:TextBox ID="txtID" runat="server" class="form-control" placeholder="THPP.xx , INPP.xx , INFB.xx , INGG.xx "></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rqftxtID" runat="server" ErrorMessage="*" ControlToValidate="txtID" BorderColor="Red"></asp:RequiredFieldValidator>

                            </div>



                        </div>



                        <div class="form-group row">
                            <div class="col-sm-3">
                                <asp:LinkButton ID="lbtnSearch" runat="server" class="btn btn-primary" OnClick="lbtnSearch_Click"> Search </asp:LinkButton>
                            </div>

                            <label for="inputEmail3" class="col-sm-2 col-form-label">เงื่อนไขที่เข้าร่วมได้ </label>
                            <div class="col-sm-6">
                                <asp:Label ID="lblResultCheck" runat="server"></asp:Label>
                            </div>
                        </div>



                        <asp:Repeater ID="RptMissionList" runat="server" OnItemDataBound="RptMissionList_ItemDataBound">
                            <HeaderTemplate>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div class="col-12 col-md-6 card-body alert alert-light">

                                    <div class="col-12 col-md-6">
                                        <div class="row mission-wrapper  no-gutters">
                                            <div class="col-12">
                                                <div class="row">
                                                    <div class="col-12 ">
                                                        <div class="counter-wp">
                                                            สำเร็จแล้ว :      
                                                        <asp:Label ID="lblConditionPoint" runat="server" Text="-"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row text-center">
                                                    <div class="col-6">
                                                        <asp:Image ID="ImgBanner" runat="server" class="img-fluid" />
                                                    </div>
                                                </div>
                                                <div class="row mt-2">
                                                    <div class="col-12">
                                                        <asp:Label ID="lblItemCode" runat="server" Text="Label"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                            <FooterTemplate>
                            </FooterTemplate>

                        </asp:Repeater>


                    </div>
                      <div class="card-body">
                        <div class="form-group row">
                            <div class="col-sm-10">
                            <div class="row theme-section-ps-box mt-5 ps-1 alert alert-light" runat="server" id="DIVinComplete"  >
                                
                            </div>
                        </div>
                    </div>
  </div>
                    <div class="card-body">
                        <div class="form-group row">
                            <div class="col-sm-10">
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </form>
</body>
</html>
