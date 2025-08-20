<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Event.aspx.cs" Inherits="Event" %>

<!DOCTYPE html>
<html lang="en">

<head>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Lucky Spin Event</title>
    <meta name="description" content="Lucky Spin Event">
    <meta name="keywords" content="">
    <meta name="author" content="Playpark Co.,Ltd Thailand">
    <meta name="copyright" content="Playpark Co.,Ltd Thailand">

    <meta property="og:title" content="">
    <meta property="og:type" content="game">
    <meta property="og:url" content="">
    <meta property="og:image" content="">
    <meta property="og:site_name" content="">
    <meta property="og:description" content="">

    <asp:Literal ID="ltrfavicon" runat="server"></asp:Literal>
    <asp:Literal ID="ltrbootstrap" runat="server"></asp:Literal>
    <asp:Literal ID="ltrpopper" runat="server"></asp:Literal>
    <asp:Literal ID="ltrplaypark" runat="server"></asp:Literal>
    <asp:Literal ID="ltrtemplate" runat="server"></asp:Literal>
    <asp:Literal ID="ltrhover" runat="server"></asp:Literal>
    <asp:Literal ID="ltrcarousel" runat="server"></asp:Literal>
    <asp:Literal ID="ltrdefault" runat="server"></asp:Literal>

    <script>(function (w, d, s, l, i) {
    w[l] = w[l] || []; w[l].push({
        'gtm.start':
            new Date().getTime(), event: 'gtm.js'
    }); var f = d.getElementsByTagName(s)[0],
        j = d.createElement(s), dl = l != 'dataLayer' ? '&l=' + l : ''; j.async = true; j.src =
            'https://www.googletagmanager.com/gtm.js?id=' + i + dl; f.parentNode.insertBefore(j, f);
})(window, document, 'script', 'dataLayer', 'GTM-MTRVMX');</script>

    <script>
        function random_number(get_random_number, ItemName, ItemCode, Chanel) {
            if (get_random_number == 0) {
                alert(ItemName);
                return;
            }
            $('#btn-roulette').attr('class', 'p-event-none roulette-btn-state-2');
            var value = 0;
            var amount_reward = Chanel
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

    <%--    <script>
        function GetPoint(MissionID) {
            $('#hidMissionID').val(MissionID);
            var btn = document.getElementById('<%=lbtnGetPoint.ClientID%>');
            btn.click();
        }
    </script>--%>
</head>

<body>
    <noscript>
        <iframe src="https://www.googletagmanager.com/ns.html?id=GTM-MTRVMX" height="0" width="0"
            style="display: none; visibility: hidden"></iframe>
    </noscript>

    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="lbtnGetItemCode" EventName="Click" />
            </Triggers>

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
                                    <div class="col-6 my-1 col-sm px-1">
                                        <a href="#s1" class=" smoothScroll">
                                            <div class="template-btn-header1">
                                                <asp:Literal ID="ltrheader1" runat="server"></asp:Literal>
                                            </div>
                                        </a>
                                    </div>
                                    <div class="col-6 my-1 col-sm px-1">
                                        <a href="#s2" class=" smoothScroll">
                                            <div class="template-btn-header2">
                                                <asp:Literal ID="ltrheader2" runat="server"></asp:Literal>
                                            </div>
                                        </a>
                                    </div>
                                    <div class="col-6 my-1 col-sm px-1">
                                        <a href="History.aspx" class=" smoothScroll">
                                            <div class="template-btn-header3">
                                                <asp:Literal ID="ltrheader3" runat="server"></asp:Literal>
                                            </div>
                                        </a>
                                    </div>
                                    <div class="col-6 my-1 col-sm px-1">
                                        <a href="Login.aspx?EventIdx=<%=EventLogin.EncryptEventID %>">
                                            <div class="template-btn-header4">
                                                <asp:Literal ID="ltrheader4" runat="server"></asp:Literal>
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
                                <div class="row  mx-0 theme-box-outer-section text-center" id="s1">
                                    <div class="col">
                                        <div class="row">
                                            <div class="col-12">
                                                <div class="template-title-section-listitem">
                                                    <asp:Literal ID="ltrsectionlistitem" runat="server"></asp:Literal>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row position-relative align-items-center justify-content-center mt-5">
                                            <div class="col-10 reward-overflow">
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
                        <div class="row " id="s2">
                            <div class="col">
                                <div class="row  mx-0  theme-box-outer-section text-center">
                                    <div class="col">
                                        <div class="row">
                                            <div class="col-12">
                                                <div class="template-title-section-get-reward">
                                                    <asp:Literal ID="ltrsectiongetreward" runat="server"></asp:Literal>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row justify-content-center text-center align-items-center position-relative  pt-5 px-4">
                                            <div class="col-12 col-lg-7 ">
                                                <div class="row position-relative">
                                                    <div class="col-12">
                                                        <asp:Literal ID="ltrroulette" runat="server"></asp:Literal>
                                                    </div>
                                                    <div class="col-12 position-absolute roulette-btn-state-center">
                                                        <div id="btn-roulette" class="roulette-btn-state-1">
                                                            <asp:LinkButton ID="lbtnGetItemCode" runat="server" OnClick="lbtnGetItemCode_Click">
                                                                <asp:Literal ID="ltrroulettestate" runat="server"></asp:Literal>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="col-12 position-absolute roulette-pin-center">
                                                        <asp:Literal ID="ltrroulettepin" runat="server"></asp:Literal>
                                                    </div>
                                                </div>
                                                <div class="row mt-3">
                                                    <div class="col c-coin-ts">
                                                        เหลือสิทธิ์กดสุ่มอีก
                                                        <span>
                                                            <asp:Label ID="lblDisplayPoint" runat="server" Text="0"> </asp:Label>

                                                        </span>
                                                        ครั้ง
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col mt-5 mt-lg-0">
                                                <div class="row mx-0 theme-box-inner-section p-3 text-left">
                                                    <div class="col-12">
                                                        <div class="template-title-section-server-reward">
                                                            <asp:Literal ID="ltrsectionreward" runat="server"></asp:Literal>
                                                        </div>
                                                        <asp:Literal ID="ltrMissionCount" runat="server"></asp:Literal>
                                                    </div>
                                                    <div class="col-12 mt-3 theme-scroll-overflow mission-overflow-h">
                                                        <div class="row ">
                                                            <%-- <asp:Literal ID="ltrmissionlist" runat="server"></asp:Literal>--%>
                                                            <asp:Repeater ID="RptMissionList" runat="server" OnItemDataBound="RptMissionList_ItemDataBound">
                                                                <HeaderTemplate>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <div class="col-12  mb-4">

                                                                        <div class="row mission-wrapper h-100 mx-0 py-3">

                                                                            <div class="col-12 align-self-start mission-mission-title">

                                                                                <div class="row">

                                                                                    <div class="col-12">

                                                                                        <i class="fas fa-flag-checkered"></i>ภารกิจที่ <span>
                                                                                            <asp:Label ID="lblMissionNo" runat="server" Text="1"></asp:Label>
                                                                                        </span>
                                                                                        <ul class="mission-desc m-0">

                                                                                            <li>
                                                                                                <asp:Label ID="lblMissionName" runat="server" Text="lblMissionName"></asp:Label>
                                                                                                (สำเร็จเเล้ว  <span>
                                                                                                    <asp:Label ID="lblUserMission" runat="server" Text="0"></asp:Label>
                                                                                                </span>/1<span>

                                                                                                    <asp:Label ID="lblMissionPoint" runat="server" Text="0" Visible="false"></asp:Label>
                                                                                                </span>
                                                                                                <asp:Label ID="lblMissionDesc" runat="server" Text="desc"></asp:Label>
                                                                                            </li>
                                                                                        </ul>
                                                                                    </div>
                                                                                </div>
                                                                            </div>
                                                                            <div class="col-12 align-self-end mt-2">
                                                                                <asp:Button ID="btnGetPoint" runat="server" Text="รับ 1 สิทธิ์" OnClick="btnGetPoint_Click" />
                                                                                <%-- <input type="button\" onclick="GetPoint('" + EventLogin.MissionPoint + "')\" id="btnGetPoint\" value="รับ 1 สิทธิ์\" class="w-100 theme-btn-clame-reward active"/> --%>
                                                                            </div>
                                                                        </div>
                                                                    </div>

                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                </FooterTemplate>

                                                            </asp:Repeater>


                                                            <%-- <asp:HiddenField ID="hidMissionID" runat="server" />--%>
                                                            <%--<asp:LinkButton ID="lbtnGetPoint" runat="server" ClientIDMode="Static" OnClick="lbtnGetPoint_Click"></asp:LinkButton>--%>
                                                        </div>
                                                    </div>
                                                    <div class="col-12 mt-3" id="divAwardExtra" runat="server">
                                                        <div class="row ">
                                                            <div class="col-12  mb-4 ">
                                                                <div class="row   mission-wrapper special-reward-wrapper h-100 mx-0 py-3">
                                                                    <asp:Literal ID="ltrAwardExtra" runat="server"></asp:Literal>
                                                                </div>
                                                            </div>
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
                        <div class="row  position-relative">
                            <div class="col">
                                <div class="row  mx-0  theme-box-outer-section  text-center" id="s3">
                                    <div class="col">
                                        <div class="row">
                                            <div class="col-12">
                                                <div class="template-title-section-role">
                                                    <asp:Literal ID="ltrsectionrole" runat="server"></asp:Literal>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row mt-5 justify-content-center">
                                            <div class="col-12 col-md-9 col-lg-9 col-xl-8">
                                                <div class="row mx-0 theme-box-inner-section p-3 text-left">
                                                    <asp:Literal ID="ltrEventDetailList" runat="server"></asp:Literal>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row theme-box-ps mt-5">
                                            <div class="col">
                                                <asp:Literal ID="ltrnote3" runat="server"></asp:Literal>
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
    <asp:Literal ID="ltrcarouselJS" runat="server"></asp:Literal>
    <script defer src="https://use.fontawesome.com/releases/v5.0.6/js/all.js"></script>
    <asp:Literal ID="ltrjqueryrotate" runat="server"></asp:Literal>
</body>

</html>
