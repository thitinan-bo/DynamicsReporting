<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AwardExtra.aspx.cs" Inherits="AwardExtra" %>

<html lang="en">
<head>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Lucky Spin Event</title>
    <meta name="description" content="">
    <meta name="keywords" content="">
    <meta name="author" content="Playpark Co.,Ltd Thailand">
    <meta name="copyright" content="Playpark Co.,Ltd Thailand">

    <meta property="og:title" content="PlayPark Lucky Spin">
    <meta property="og:type" content="game">
    <meta property="og:url" content="">
    <meta property="og:image" content="images/fb-share.jpg">
    <meta property="og:site_name" content="">
    <meta property="og:description" content="">

    <asp:Literal ID="ltrfavicon" runat="server"></asp:Literal>
    <asp:Literal ID="ltrbootstrap" runat="server"></asp:Literal>
    <asp:Literal ID="ltrpopper" runat="server"></asp:Literal>

    <asp:Literal ID="ltrawesome" runat="server"></asp:Literal>
    <asp:Literal ID="ltrplaypark" runat="server"></asp:Literal>
    <asp:Literal ID="ltrtemplate" runat="server"></asp:Literal>
    <asp:Literal ID="ltrhover" runat="server"></asp:Literal>

    <script>(function (w, d, s, l, i) {
            w[l] = w[l] || []; w[l].push({
                'gtm.start':
                    new Date().getTime(), event: 'gtm.js'
            }); var f = d.getElementsByTagName(s)[0],
                j = d.createElement(s), dl = l != 'dataLayer' ? '&l=' + l : ''; j.async = true; j.src =
                    'https://www.googletagmanager.com/gtm.js?id=' + i + dl; f.parentNode.insertBefore(j, f);
        })(window, document, 'script', 'dataLayer', 'GTM-MTRVMX');</script>

    <script>
        function GetItemExtra(ItemID, Point) {
            $('#hidItemID').val(ItemID);
            $('#hidPoint').val(Point);
            var btn = document.getElementById('<%=lbtnGetItemExtra.ClientID%>');
            btn.click();
        }
    </script>

</head>

<body>
    <noscript>
        <iframe src="https://www.googletagmanager.com/ns.html?id=GTM-MTRVMX"
            height="0" width="0" style="display: none; visibility: hidden"></iframe>
    </noscript>

    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="body-font sec-body-bg  ff-kn" style="overflow: hidden">
                    <div class="container">
                        <div class="row text-center pt-5">
                            <div class="col-12 col-md-6">
                                <div class="row">
                                    <div class="col-12 my-3 ">
                                        <div class="template-header-title" style="">
                                            <asp:Literal ID="ltrheader" runat="server"></asp:Literal>
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-3 mt-sm-5">
                                    <div class="col-12">
                                        <a href="Event.aspx">
                                            <div class="template-btn-back">
                                                <asp:Literal ID="ltrbtnback" runat="server"></asp:Literal>
                                            </div>
                                        </a>
                                    </div>
                                </div>
                            </div>
                            <div class="col">
                            </div>
                        </div>
                        <div class="row mt-4 position-relative">
                            <div class="col">
                                <div class="row  mx-0  theme-box-outer-section  text-center" id="s3">
                                    <div class="col">
                                        <div class="row">
                                            <div class="col-12">
                                                <div class="template-title-section-select-reward">
                                                    <asp:Literal ID="ltrsectionhist" runat="server"></asp:Literal>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-5 justify-content-center">
                                            <div class="col-12 col-md-9 col-lg-9">
                                                <div class="row mx-0 theme-box-inner-section p-4 text-left justify-content-center">
                                                    <asp:Literal ID="ltritemextralist" runat="server"></asp:Literal>
                                                    <asp:HiddenField ID="hidItemID" runat="server" />
                                                    <asp:HiddenField ID="hidPoint" runat="server" />
                                                    <asp:LinkButton ID="lbtnGetItemExtra" runat="server" ClientIDMode="Static" OnClick="lbtnGetItemExtra_Click"></asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row theme-box-ps mt-5">
                                            <div class="col">
                                                ** ทีมงานขอสงวนสิทธิ์ในการเปลี่ยนแปลงเงื่อนไขโดยไม่ต้องแจ้งให้ทราบล่วงหน้า **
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
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>

    <asp:Literal ID="ltrjquery" runat="server"></asp:Literal>
    <asp:Literal ID="ltrbootsrapJS" runat="server"></asp:Literal>
    <asp:Literal ID="ltrplayparkJS" runat="server"></asp:Literal>
    <asp:Literal ID="ltrsweetalert2" runat="server"></asp:Literal>
    <script defer src="https://use.fontawesome.com/releases/v5.0.6/js/all.js"></script>
    <script>

        function reward_complete(ItemCode) {
            if (ItemCode == 0) {
                alert("** ไอเทมหมด กรุณาแจ้งผู้ดูแลระบบ **");
                return;
            }
            swal({
                type: 'success',
                title: 'รับของรางวัลสำเร็จ',
                text: 'Item Code : ' + ItemCode,
            })
        }

    </script>
</body>
</html>
