<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!doctype html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">

    <!-- Required meta tags -->
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">

    <meta name="description" content="Login เข้าสู่ระบบ กิจกรรม">
    <meta name="keywords" content="">
    <meta name="author" content="Playpark Co.,Ltd Thailand">
    <meta name="copyright" content="Playpark Co.,Ltd Thailand">
    <link rel="shortcut icon" href="https://media-web.playpark.com/login-center/ico/favicon.png">
    <!-- Bootstrap CSS -->
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/css/bootstrap.min.css" integrity="sha384-Gn5384xqQ1aoWXA+058RXPxPg6fy4IWvTNh0E263XmFcJlSAwiGgFAW/dAiS6JXm" crossorigin="anonymous">
    <title>Event Login Center</title>
    <!-- Custom styles for this template -->
    <link href="https://media-web.playpark.com/login-center/css/game-login.css" rel="stylesheet">

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
		      <script src="js/html5shiv.min.js"></script>
		      <script src="js/respond.min.js"></script>
		    <![endif]-->
</head>

<body>

    <!-- Google Tag Manager -->
    <noscript>
        <iframe src="//www.googletagmanager.com/ns.html?id=GTM-MTRVMX" height="0" width="0" style="display: none; visibility: hidden"></iframe>
    </noscript>
    <script>
        (function (w, d, s, l, i) {
            w[l] = w[l] || [];
            w[l].push({
                'gtm.start': new Date().getTime(),
                event: 'gtm.js'
            });
            var f = d.getElementsByTagName(s)[0],
                j = d.createElement(s),
                dl = l != 'dataLayer' ? '&l=' + l : '';
            j.async = true;
            j.src =
                '//www.googletagmanager.com/gtm.js?id=' + i + dl;
            f.parentNode.insertBefore(j, f);
        })(window, document, 'script', 'dataLayer', 'GTM-MTRVMX');
    </script>
    <!-- End Google Tag Manager -->

    <!-- Border Top / Can custom and disable in CSS -->
    <div class="border-top-header"></div>

    <!-- Body -->
    <div class="body-container">

        <!-- Login Logo  -->
        <div class="container">
            <!-- Logo -->
            <div class="row justify-content-center">
                <div class="col-12">
                    <div class="game-logo">
                        <img src="https://media-web.playpark.com/login-center/images/pp-logo.png" class="img-fluid mx-auto d-block" alt="">
                    </div>
                </div>
            </div>
        </div>
        <!-- Event Top Rank  -->

        <!-- Login Button -->
        <form id="form1" runat="server">
            <div class="login-container">
                <div class="container">
                    <div class="row mt-5 justify-content-center">
                        <div class="col-12 col-sm-10 col-md-8 col-lg-6 col-xl-5">
                            <div class="col" id="divShowLogin" runat="server" style="display: none">
                                <div class="game-login-button">
                                    <h2>EVENT LOGIN</h2>
                                    <h4>เข้าสู่ระบบ</h4>
                                    <div id="divPlayID" runat="server" style="display: none">
                                        <asp:LinkButton ID="lbtnPlayID" runat="server" class="play-id" OnClick="lbtnPlayID_Click">PLAY ID LOGIN</asp:LinkButton>
                                    </div>
                                    <div id="divFBID" runat="server" style="display: none">
                                        <asp:LinkButton ID="lbtnFBID" runat="server" class="face-id" OnClick="lbtnFBID_Click">FACEBOOK LOGIN</asp:LinkButton>
                                    </div>
                                    <div id="divGGID" runat="server" style="display: none">
                                        <asp:LinkButton ID="lbtnGGID" runat="server" class="g-id" OnClick="lbtnGGID_Click">GOOGLE LOGIN</asp:LinkButton>
                                    </div>
                                    <div id="divGameID" runat="server" style="display: none">
                                        <asp:LinkButton ID="lbtnGameID" runat="server" class="game-id" OnClick="lbtnGameID_Click">GAME ID LOGIN</asp:LinkButton>
                                    </div>
                                    <div id="divAID" runat="server" style="display: none">
                                        <asp:LinkButton ID="lbtnAID" runat="server" class="at-id" OnClick="lbtnAID_Click">@ID LOGIN</asp:LinkButton>
                                    </div>
                                    <div id="divTCGID" runat="server" style="display: none">
                                        <asp:LinkButton ID="lbtnTCGID" runat="server" class="tcg-id" OnClick="lbtnTCGID_Click">TCG LOGIN</asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                            <div id="divURLError" runat="server" style="display: none">
                                <h3>ขออภัย เกิดข้อผิดพลาด เนื่องจาก URL ไม่ถูกต้อง</h3>
                            </div>
                            <div id="divEndEvent" runat="server" style="display: none">
                                <h3>ขออภัย กิจกรรมนี้ยังไม่ได้อยู่ในระยะเวลาที่สามารถเข้าร่วมได้</h3>
                            </div>
                            <div id="divStatusEvent" runat="server" style="display: none">
                                <h3>ขออภัย กิจกรรมปิดปรับปรุง ไม่สามารถเข้าร่วมได้</h3>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </form>
    </div>

    <!-- Border Bottom / Can custom and disable in CSS -->
    <div class="border-bottom-footer"></div>

    <!-- footer -->
    <footer>
        <div class="container">
            <div class="row">
                <div class="col-12">
                    <p class="text-center">©2017 Asiasoft Corporation Public Company Limited. All rights reserved.</p>
                </div>
            </div>
        </div>
    </footer>

    <!--jQuery-->
    <script src="https://media-web.playpark.com/login-center/js/jquery.min.js"></script>
    <!--Bootstrap-->
    <script src="https://media-web.playpark.com/login-center/js/bootstrap.min.js"></script>

    <!-- Javascript Custom -->
    <script src="https://media-web.playpark.com/login-center/js/playpark.custom.js"></script>
    <!-- Fontawesome -->
    <script defer src="https://use.fontawesome.com/releases/v5.0.6/js/all.js"></script>
</body>
</html>
