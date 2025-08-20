<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RecruitRecallEvent.aspx.cs" Inherits="RecruitRecallEvent" %>

<!DOCTYPE html>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Recruit RecallEvent</title>
    <meta name="description" content="PlayPark Evevt">
    <meta name="keywords" content="">
    <meta name="author" content="Playpark Co.,Ltd Thailand">
    <meta name="copyright" content="Playpark Co.,Ltd Thailand">

    <!-- START: Facebook Meta -->
    <meta property="og:title" content="">
    <meta property="og:type" content="game">
    <meta property="og:url" content="">
    <meta property="og:image" content="">
    <meta property="og:site_name" content="">
    <meta property="og:description" content="">
    <!-- END: Facebook Meta -->

    <link rel="shortcut icon" href="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/ico/favicon.png">
    <!-- Bootstrap core CSS -->
    <link rel="stylesheet" href="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/bootstrap.min.css">
    <script src="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/js/popper.min.js"></script>
    <link href="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/playpark.custom.css" rel="stylesheet">
    <link href="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/hover.css" rel="stylesheet">

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
<script src="js/html5shiv.min.js"></script>
<script src="js/respond.min.js"></script>
<![endif]-->

    <!-- Google Tag Manager -->
    <script>(function (w, d, s, l, i) {
    w[l] = w[l] || []; w[l].push({
        'gtm.start':
            new Date().getTime(), event: 'gtm.js'
    }); var f = d.getElementsByTagName(s)[0],
        j = d.createElement(s), dl = l != 'dataLayer' ? '&l=' + l : ''; j.async = true; j.src =
            'https://www.googletagmanager.com/gtm.js?id=' + i + dl; f.parentNode.insertBefore(j, f);
})(window, document, 'script', 'dataLayer', 'GTM-MTRVMX');</script>
    <!-- End Google Tag Manager -->

</head>
<body>

    <!-- Google Tag Manager (noscript) -->
    <noscript><iframe src="https://www.googletagmanager.com/ns.html?id=GTM-MTRVMX"
  height="0" width="0" style="display:none;visibility:hidden"></iframe></noscript>
    <!-- End Google Tag Manager (noscript) -->
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="body-font sec-body-bg  ff-kn" style="overflow: hidden;">
                    <div class="container">
                        <div class="row">
                            <div class="col-12 col-md-6 header-title-size">
                                <div class="row text-center pt-4 my-3">
                                    <div class="col-12 ">
                                        <div class="row">
                                            <div class="col-12  ">
                                                <%--    <img src="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/images/title-header.png" class="img-fluid">--%>
                                                <asp:Image ID="ImgTitleHeader" runat="server" class="img-fluid" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="row justify-content-center">
                                    <div class="col-12">
                                        <div class="row mt-3 ">
                                            <div class="col px-3">
                                                <div class=" text-left header-user-bar">
                                                    <div class="row">
                                                        <div class="col-12 col-lg">
                                                            ID :
                                                    <asp:Label ID="lblMasterID" runat="server" Text="navakarn@asiasoft.co.th"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-2 px-3 ">
                                            <div class="col px-1 my-1">
                                                <a href="#l1" class=" text-center header-btn-main get-rewars smoothScroll">Get Reward </a>
                                            </div>
                                            <div class="col px-1 my-1">
                                                <%--<a href="#l2" class=" text-center header-btn-main use-itemcode smoothScroll">Use ItemCode </a>--%>
                                                <asp:LinkButton ID="lbtnUseItemCode" runat="server" class=" text-center header-btn-main use-itemcode smoothScroll">Use ItemCode</asp:LinkButton>
                                            </div>
                                            <div class="col px-1 my-1">
                                                <a href="#l3" class=" text-center header-btn-main howto-play smoothScroll">How to play </a>
                                            </div>
                                            <div class="col px-1 my-1">
                                                <%--   <a href="#" class=" text-center header-btn-main logout">Logout </a>--%>
                                                <asp:LinkButton ID="lbtnLogout" runat="server" class=" text-center header-btn-main logout" OnClick="lbtnLogout_Click">Logout </asp:LinkButton>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!-- section daily quest -->
                        <div class="row  position-relative">
                            <div class="col">
                                <div class="row  mx-0 theme-section-wrapper banner-mission-section-wrapper text-center mt-5" id="l1">
                                    <div class="col">
                                        <div class="row  mt-3">
                                            <!-- เงื่อนไขที่ ... -->
                                            <asp:Repeater ID="RptMissionList" runat="server" OnItemDataBound="RptMissionList_ItemDataBound">
                                                <HeaderTemplate>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <div class="col-12 col-md-6">
                                                        <div class="row mission-wrapper  no-gutters">
                                                            <div class="col-12">
                                                                <div class="row">
                                                                    <div class="col-12 ">
                                                                        <div class="counter-wp">
                                                                            สำเร็จแล้ว : 
                                                                    <asp:Label ID="lblConditionPoint" runat="server" Text="สามารถรับได้ทันที"></asp:Label>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row text-center">
                                                                    <div class="col-12">
                                                                        <%--<img src="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/images/banner-4.png" class="img-fluid">--%>
                                                                        <asp:Image ID="ImgBanner" runat="server" class="img-fluid" />
                                                                    </div>
                                                                </div>
                                                                <div class="row mt-2">
                                                                    <div class="col-12">
                                                                        <asp:LinkButton ID="lbtnGetItem" class="w-100  theme-btn-clame-reward disable" runat="server" OnClick="lbtnGetItem_Click">Get Reward</asp:LinkButton>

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

                                        <div class="row theme-section-ps-box mt-5 ps-1" runat="server" id="DIVinComplete" visible="false">
                                            <div class="col">
                                                ขออภัยค่ะ ไอดี ของลูกค้าไม่อยู่ในเงื่อนไข ของกิจกรรมค่ะ
                                                <br />
                                                กรุณาติดต่อเจ้าหน้าที่ เพื่อทำการตรวจสอบค่ะ
                                            </div>
                                        </div>
                                        <div class="row theme-section-ps-box mt-5 ps-1">
                                            <div class="col">
                                                หมายเหตุ : ผู้เล่นสามารถทำภารกิจที่กำหนดได้ ภารกิจละ 1 ครั้ง เท่านั้น
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row  position-relative">
                            <div class="col">


                                <div class="row  mx-0  theme-section-wrapper howto-play-section-wrapper text-center" id="l3">
                                    <asp:Literal ID="ltlEventDesc" runat="server"></asp:Literal>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div style="height: 50px">
                    </div>
                    <div class="theme-footer-wrapper py-4">
                        <div class="container">
                            <div class="row text-center">
                                <div class="col-12 ">
                                    ©2020 Asiasoft Corporation Public Company Limited. All rights reserved.
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
    <!--jQuery-->
    <script src="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/js/jquery.min.js"></script>
    <!--Bootstrap-->
    <script src="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/js/bootstrap.min.js"></script>
    <!-- Javascript Custom -->
    <script src="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/js/playpark.custom.js"></script>
    <script src="https://cdn.polyfill.io/v2/polyfill.min.js"></script>
    <script src="https://npmcdn.com/es6-promise@3.2.1"></script>
    <script src="https://media-web.playpark.com/recruit-recall/css/<%=this.GameServiceID%>/js/sweetalert2.all.js"></script>
    <script>

        function reward_complete(ItemCode) {
            swal({
                type: 'success',
                title: 'รับรางวัลสำเร็จ <br>' + ItemCode
            })
        }

        function reward_incomplete() {
            swal({
                type: 'error',
                title: 'ไม่สามารถรับได้',
                text: 'คุณยังไม่ผ่านเงื่อนไขที่กำหนด',
            })
        }

    </script>
    <script defer src="https://use.fontawesome.com/releases/v5.0.13/js/all.js"></script>
</body>
</html>
