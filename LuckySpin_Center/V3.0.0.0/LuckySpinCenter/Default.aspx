<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" />

        </div>


        <div class="col px-0">
            <div class="row my-2">
                <div class="col-12 col-lg-auto sec3-role-title-width"><i class="fas fa-clock"></i>ระยะเวลากิจกรรม</div>
                <div class="col">4 มีนาคม-2 เมษายน 2563</div>
            </div>
            <div class="row my-2">
                <div class="col-12 col-lg-auto sec3-role-title-width"><i class="fas fa-flag"></i>กติกา</div>
                <div class="col">
                    <ol class="sec3-role-list-ps">
                        <li>ผู้เล่นทำการล็อคอินเข้าเกม และทำภารกิจตามเงื่อนไขที่กำหนดจะได้รับสิทธิในการหมุนวงล้อ เพื่อลุ้นรับของรางวัลมากมาย</li>
                        <li>ภารกิจจะถูกรีเซ็ตทุกวันเวลา 23.59 น. ผู้เล่นต้องกดรับสิทธิสุ่มหลังทำภารกิจสำเร็จ วันต่อวัน</li>
                        <li>สิทธิสุ่มวงล้อ สามารถกดใช้เมื่อไหร่ก็ได้ตลอดระยะเวลากิจกรรม</li>
                    </ol>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
