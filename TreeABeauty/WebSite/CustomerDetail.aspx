<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CustomerDetail.aspx.cs" Inherits="CustomerDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function openModalShowMsg() {
            $('#exampleModalCenter').modal({ show: true });
        }
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('#ContentPlaceHolder1_txtTel').mask('000-0000-000');
            $('#ContentPlaceHolder1_txtpassportID').mask('000-000-000-00-0');
        });
    </script>


    <%-- <script type="text/javascript">
        function update(startDate) {
            $('#ContentPlaceHolder1_txtBirthDay').val("'<%=this.DateValue%>'").datepicker("update");
        }
    </script>--%>

    <%--  <script>
        $('#ContentPlaceHolder1_txtBirthDay').datepicker({
            //format: 'dd-MMM-yyyy'
            //value: '2017-12-15',
            //minDate: '2017-12-12',
            //uiLibrary: 'bootstrap4'
        });
    </script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- Basic Button -->
    <div class="col-lg-12">
        <div class="card mb-4">
            <div class="card-header py-3">
                <h6 class="m-0 font-weight-bold text-primary">Manu</h6>
            </div>
            <div class="card-body">

                <button type="button" class="btn btn-secondary">ข้อมูลทั่วไป</button>
                <button type="button" class="btn btn-primary mb-1">ประวัติการักษา</button>
                <button type="button" class="btn btn-primary mb-1">ประวัติการใช้บริการ</button>
                <button type="button" class="btn btn-primary mb-1">รายการค้างชำระ</button>
                <button type="button" class="btn btn-primary mb-1">รูปภาพ</button>
                <button type="button" class="btn btn-primary mb-1">Note</button>
                <button type="button" class="btn btn-primary mb-1">เงินมัดจำ</button>
                <button type="button" class="btn btn-primary mb-1">บัตรสมาชิก</button>

            </div>
        </div>
    </div>

    <!-- Outline Buttons -->
    <div class="col-lg-12">
        <div class="card mb-4">
            <div class="card-header py-3">
                <h6 class="m-0 font-weight-bold text-primary">ข้อมูลลูกค้า : ข้อมูลทั่วไป </h6>
            </div>

            <div class="card-body">


                <div class="form-group row">
                    <asp:Label ID="lblHN" runat="server" for="inputEmail3" class="col-sm-2 col-form-label" Text="HN"></asp:Label>
                    <div class="col-sm-3">

                        <asp:TextBox ID="txtHNno" runat="server" class="form-control"></asp:TextBox>


                    </div>
                    <div class="col-sm-3">

                        <asp:Button ID="btnAddQueue" runat="server" class="btn btn-primary mb-1" Text="ส่งเข้า คิวจตรวจ" OnClick="btnAddQueue_Click" />
                    </div>
                </div>

                <div class="form-group row">

                    <label for="inputEmail3" class="col-sm-2 col-form-label">ชื่อ</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtName" runat="server" class="form-control"></asp:TextBox>
                    </div>

                    <label for="inputEmail3" class="col-sm-2 col-form-label">นามสกุล</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtlastName" runat="server" class="form-control"></asp:TextBox>
                    </div>

                </div>
                <div class="form-group row">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">ชื่อเล่น</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtNickName" runat="server" class="form-control"></asp:TextBox>
                    </div>
                    <label for="inputEmail3" class="col-sm-2 col-form-label">เบอร์โทร</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtTel" runat="server" class="form-control" placeholder="Phone Number"></asp:TextBox>
                    </div>


                </div>

                <div class="form-group row">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">วันเกิด</label>
                    <div class="col-sm-3">
                         <asp:TextBox ID="txtBirthDay" runat="server" CssClass="input-group date"></asp:TextBox>
                        <script>
                            $('#ContentPlaceHolder1_txtBirthDay').datepicker({
                                format: 'dd-mmm-yyyy',
                                uiLibrary: 'bootstrap4'
                            });
                        </script>

                    </div>

                    <label for="inputEmail3" class="col-sm-2 col-form-label">บัตรประชาชน</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtpassportID" runat="server" class="form-control"></asp:TextBox>
                    </div>


                </div>



                <div class="form-group row">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">เพศ </label>
                    <div class="col-sm-3">

                        <asp:RadioButtonList ID="RdoSex" class="custom-control custom-radio" runat="server">
                            <asp:ListItem Value="1" Text="ชาย"></asp:ListItem>
                            <asp:ListItem Value="2" Text="หญิง"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>


                <div class="form-group row">
                    <label for="inputEmail3" class="col-sm-2 col-form-label">ประเภท ลูกค้า </label>
                    <div class="col-sm-3">
                        <asp:DropDownList ID="ddlCusType" CssClass="form-control" runat="server">
                            <asp:ListItem Value="1" Text="ลูกค้าทั่วไป"> </asp:ListItem>
                            <asp:ListItem Value="2" Text="ลูกค้าสมาชิกบัตรเติมเงิน"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>


            </div>




            <div class="card-header py-3">
                <h6 class="m-0 font-weight-bold text-primary">ข้อมูลลูกค้า : ข้อมูลที่อยู่ </h6>
            </div>

            <div class="card-body">

                <div class="form-group row">

                    <label for="inputEmail3" class="col-sm-2 col-form-label">ที่อยู่</label>
                    <div class="col-sm-3">

                        <asp:TextBox ID="txtAddress" runat="server" class="form-control"></asp:TextBox>
                    </div>
                    <label for="inputEmail3" class="col-sm-2 col-form-label">ตำบล / แขวง</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtDistrict" runat="server" class="form-control"></asp:TextBox>
                    </div>

                </div>
                <div class="form-group row">
                    <label for="lblSubDistrict" class="col-sm-2 col-form-label">อำเภอ / เขต </label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtSubDistrict" runat="server" class="form-control"></asp:TextBox>
                    </div>
                    <label for="inputEmail3" class="col-sm-2 col-form-label">จังหวัด</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtProvince" runat="server" class="form-control"></asp:TextBox>
                    </div>

                </div>

                <div class="form-group row">
                    <label for="txtZipCode" class="col-sm-2 col-form-label">รหัสไปรณีย์</label>
                    <div class="col-sm-3">
                        <asp:TextBox ID="txtzipCode" runat="server" class="form-control"></asp:TextBox>
                    </div>


                </div>


            </div>

            <div class="card-body">
                <div class="form-group row">
                    <div class="col-sm-10">

                        <asp:Button ID="btnAddNew" runat="server" Text="Save" class="btn btn-primary" OnClick="btnAddNew_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" class="btn btn-primary" />
                    </div>
                </div>
            </div>

        </div>
    </div>






    <script>
        function Alter_complete(msg) {

            Swal.fire({
                position: 'center',
                icon: 'success',
                title: 'Your work has been saved',
                text: msg,
                showConfirmButton: false,
                timer: 3000
            })
        }

        function Alter_incomplete(msg) {
            Swal.fire({
                position: 'center',
                icon: 'error',
                title: 'Oops...',
                text: msg,
                timer: 3000
            })
        }
    </script>


</asp:Content>

