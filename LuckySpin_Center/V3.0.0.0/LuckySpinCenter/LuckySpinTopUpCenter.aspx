<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LuckySpinTopUpCenter.aspx.cs" Inherits="LuckySpinTopUpCenter" %>

<!DOCTYPE html>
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
})(window, document, 'script', 'dataLayer', 'GTM-MTRVMX');

    </script>
    <!-- End Google Tag Manager -->

</head>

<body>
    <!-- Google Tag Manager (noscript) -->
    <noscript>
        <iframe src="https://www.googletagmanager.com/ns.html?id=GTM-MTRVMX" height="0" width="0"
            style="display: none; visibility: hidden"></iframe>
    </noscript>

    <!-- End Google Tag Manager (noscript) -->
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" >
            <Triggers >
                <asp:AsyncPostBackTrigger ControlID="lbtnGetItemCode" EventName="Click" />
            </Triggers>
            <ContentTemplate >
                <div class="body-font sec-body-bg  ff-kn" style="overflow: hidden">
                    <div class="container">
                        <div class="row text-center pt-4">
                            <div class="col-12 col-md-6">
                                <div class="row">
                                    <div class="col-12 my-4 ">
                                        <asp:Literal ID="ltrheader" runat="server"></asp:Literal>
                                    </div>
                                </div>
                                <div class="row  ">
                                    <div class="col-6 col-xl ">
                                        <a href="#s1" class="smoothScroll template-btn-header1 ">ของรางวัล </a>
                                    </div>
                                    <div class="col-6 col-xl ">
                                        <a href="#s2" class="smoothScroll template-btn-header1 ">Lucky Spin </a>
                                    </div>
                                    <div class="col-6 col-xl ">
                                        <a href="HistoryTopUpCenter.aspx" class="smoothScroll template-btn-header1 ">Item Code </a>
                                    </div>
                                    <div class="col-6 col-xl">
                                        <asp:LinkButton ID="lblLogOut" class="smoothScroll template-btn-header1 " runat="server" OnClick="lblLogOut_Click"> ออกจากระบบ </asp:LinkButton>

                                    </div>
                                </div>
                            </div>
                            <div class="col">
                            </div>
                        </div>
                        <div class="row mt-4 position-relative">
                            <div class="col">
                                <div class="row  mx-0 theme-box-outer-section text-center" id="s1">
                                    <div class="col">
                                        <div class="row">
                                            <div class="col-12">
                                                <asp:Literal ID="ltrsectionlistitem" runat="server"></asp:Literal>
                                            </div>
                                        </div>
                                        <div class="row position-relative align-items-center justify-content-center ">
                                            <div class="col-11 reward-overflo">
                                                <asp:Literal ID="ltritemlist" runat="server"></asp:Literal>
                                            </div>
                                        </div>
                                        <div class="row theme-box-ps mt-5">
                                            <div class="col">
                                                <asp:Literal ID="ltrnote1" runat="server"></asp:Literal>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row mt-4" id="s2">
                            <div class="col">
                                <div class="row  mx-0  theme-box-outer-section text-center">
                                    <div class="col">
                                        <div class="row">
                                            <div class="col-12">
                                                <asp:Literal ID="ltrtitleluckyspin" runat="server"></asp:Literal>
                                            </div>
                                        </div>
                                        <div class="row justify-content-center text-center align-items-center position-relative  pt-5 px-4 mt-3">
                                            <div class="col-12 col-lg-7 ">
                                                <div class="row position-relative">
                                                    <div class="col-12">
                                                        <asp:Literal ID="ltrroulette" runat="server"></asp:Literal>
                                                    </div>
                                                    <div class="col-12 position-absolute roulette-btn-state-center ">
                                                        <div id="btn-roulette" class="roulette-btn-state-1">
                                                            <asp:LinkButton ID="lbtnGetItemCode" runat="server" OnClick="lbtnGetItemCode_Click">
                                                                <asp:Literal ID="ltrroulettestate" runat="server"></asp:Literal>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="col-12 position-absolute roulette-pin-center ">
                                                        <asp:Literal ID="ltrroulettepin" runat="server"></asp:Literal>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col mt-5 mt-lg-0">
                                                <div class="row mx-0 theme-box-inner-section p-3 ">
                                                    <div class="col-12 c-coin-ts">
                                                        <i class="fas fa-dice"></i>แต้มคงเหลือ :
                                                        <asp:Label ID="lblDisplayPoint" runat="server" Text="0"></asp:Label>

                                                        แต้ม
                                                    </div>
                                                </div>
                                                <div class="row mx-0 theme-box-inner-section p-3 text-left mt-4">
                                                    <div class="col-12 my-3">
                                                        <asp:Literal ID="ltrhowtoplay" runat="server"></asp:Literal>
                                                    </div>
                                                    <div class="col-12 mt-3 theme-scroll-overflow mission-overflow-h">
                                                        <div class="row ">
                                                            <asp:Literal ID="ltrEventDetailList" runat="server"></asp:Literal>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row theme-box-ps mt-5">
                                            <div class="col">
                                                <asp:Literal ID="ltrnote2" runat="server"></asp:Literal>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div style="height: 100px">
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
    <!--jQuery-->
    <asp:Literal ID="ltrjquery" runat="server"></asp:Literal>
    <!--Bootstrap-->
    <asp:Literal ID="ltrbootsrapJS" runat="server"></asp:Literal>
    <!-- Javascript Custom -->
    <asp:Literal ID="ltrplayparkJS" runat="server"></asp:Literal>
    <asp:Literal ID="ltrsweetalert2" runat="server"></asp:Literal>
    <script defer src="https://use.fontawesome.com/releases/v5.0.13/js/all.js"></script>
    <asp:Literal ID="ltrjqueryrotate" runat="server"></asp:Literal>



    <script>
        function random_number(get_random_number, ItemName, ItemCode, Chanel) {
            if (get_random_number == 0) {
                alert(ItemName);
                return;
            }
            $('#btn-roulette').attr('class', 'p-event-none roulette-btn-state-2');
            var value = 0;
            var amount_reward = Chanel
            //var amount_reward = 10
            value = 2520 + 360 / amount_reward * get_random_number;
            $("#roulette").rotate({
                angle: 0,
                animateTo: value,
                duration: 6000,
                callback: function () {
                    alert("คุณได้รับ : " + ItemName + " : " + ItemCode);
                    $('#btn-roulette').attr('class', 'roulette-btn-state-1');
                }
            })
        }

    </script>
    <script>
        function tier_reward_complete() {
            swal({
                type: 'success',
                title: 'รับสิทธิ์กดสุ่มสำเร็จ',
                text: 'ผู้เล่นสามารถใช้สิทธิกดสุ่มวงล้อได้ทันที',
            })
        }

        function tier_reward_incomplete() {
            swal({
                type: 'error',
                title: 'ไม่สามารถรับได้',
                text: 'ผู้เล่นยังไม่ผ่านเงื่อนไขที่กำหนดไว้',
            })
        }
    </script>





</body>
</html>
