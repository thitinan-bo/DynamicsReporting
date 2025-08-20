<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HistoryTopUpCenter.aspx.cs" Inherits="HistoryTopUpCenter" %>

<html lang="en">

<head>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>LuckySpinTopUpCenter</title>
    <meta name="description" content="TS Online ลักกี้เกมมหาสนุก">
    <meta name="keywords" content="TSM tsonline tsonlinemobile mmorpg mmo playpark Asiasoft">
    <meta name="author" content="Playpark Co.,Ltd Thailand">
    <meta name="copyright" content="Playpark Co.,Ltd Thailand">

    <!-- START: Facebook Meta -->
    <meta property="og:title" content="TS Online Mobile">
    <meta property="og:type" content="game">
    <meta property="og:url" content="">
    <meta property="og:image" content="images/fb-share.jpg">
    <meta property="og:site_name" content="playpark.com">
    <meta property="og:description" content="TS Online ลักกี้เกมมหาสนุก">
    <!-- END: Facebook Meta -->

    <asp:Literal ID="ltrfavicon" runat="server"></asp:Literal>
    <!-- Bootstrap core CSS -->
    <asp:Literal ID="ltrbootstrap" runat="server"></asp:Literal>
    <asp:Literal ID="ltrpopper" runat="server"></asp:Literal>
    <!-- Custom styles for this template -->
    <asp:Literal ID="ltrawesome" runat="server"></asp:Literal>
    <asp:Literal ID="ltrplaypark" runat="server"></asp:Literal>
    <asp:Literal ID="ltrtemplate" runat="server"></asp:Literal>
    <asp:Literal ID="ltrhover" runat="server"></asp:Literal>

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
    <noscript>
        <iframe src="https://www.googletagmanager.com/ns.html?id=GTM-MTRVMX" height="0" width="0"
            style="display: none; visibility: hidden"></iframe>
    </noscript>
    <!-- End Google Tag Manager (noscript) -->
    <div class="body-font sec-body-bg  ff-kn" style="overflow: hidden">
        <div class="container">
            <div class="row text-center pt-4">
                <div class="col-12 col-md-6">
                    <div class="row">
                        <div class="col-12 my-4">
                            <asp:Literal ID="ltrheader" runat="server"></asp:Literal>
                        </div>
                    </div>
                    <div class="row ">
                        <asp:Literal ID="ltrlinkusditemcode" runat="server"></asp:Literal>                             
                        <div class="col">
                            <a href="LuckySpinTopUpCenter.aspx" class="smoothScroll template-btn-header1 ">กลับสู่หน้ากิจกรรม
                            </a>
                        </div>
                    </div>
                </div>
                <div class="col">
                </div>
            </div>
            <div class="row mt-4 position-relative">
                <div class="col">
                    <div class="row  mx-0 theme-box-outer-section text-center" id="l1">
                        <div class="col">
                            <div class="row">
                                <div class="col-12 ">
                                    <asp:Literal ID="ltrtitleitemcode" runat="server"></asp:Literal>
                                </div>
                                <div class="col-12 mt-4">
                                    <div class="table-responsive">
                                        <table class="table table-hover sec1-hist-desc-ts text-left">
                                            <asp:Repeater ID="rptHistoryGetItem" runat="server" OnItemDataBound="rptHistoryGetItem_ItemDataBound">
                                                <HeaderTemplate>
                                                    <thead>
                                                        <tr>
                                                            <th scope="col" class="pl-4">ไอเทมที่ได้รับ </th>
                                                            <th scope="col" class="text-center" style="width: 110px">วันที่ </th>
                                                            <th scope="col" class="text-center" style="width: 110px">เวลา </th>
                                                            <th scope="col" class="text-center" style="width: 160px">Item Code </th>
                                                        </tr>
                                                    </thead>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tbody>
                                                        <tr>
                                                            <td class="pl-4">
                                                                <asp:Label ID="lblItemName" runat="server" Text="-"></asp:Label></td>
                                                            <td class="text-center">
                                                                <asp:Label ID="lblItemDate" runat="server" Text="-"></asp:Label></td>
                                                            <td class="text-center">
                                                                <asp:Label ID="lblItemTime" runat="server" Text="-"></asp:Label></td>
                                                            <td class="text-center">
                                                                <asp:Label ID="lblItemCode" runat="server" Text="-"></asp:Label></td>
                                                        </tr>
                                                    </tbody>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                </FooterTemplate>
                                            </asp:Repeater>
                                        </table>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div style="height: 50px">
        </div>
        <div class="sec-footer py-4">
            <div class="container">
                <div class="row text-center">
                    <div class="col-12 ">
                        <asp:Literal ID="ltrfooter" runat="server"></asp:Literal>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!--jQuery-->
    <asp:Literal ID="ltrjquery" runat="server"></asp:Literal>
    <!--Bootstrap-->
    <asp:Literal ID="ltrbootsrapJS" runat="server"></asp:Literal>
    <!-- Javascript Custom -->
    <asp:Literal ID="ltrplayparkJS" runat="server"></asp:Literal>
    <script defer src="https://use.fontawesome.com/releases/v5.0.6/js/all.js"></script>
</body>

</html>
