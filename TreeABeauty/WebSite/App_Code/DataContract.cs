using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;




public class ResultCustomer
{
    public string HNno { get; set; }
    public int CusId { get; set; }
    public CheckReturnCus result { get; set; }
}

public class OrderDetail
{
    public string OrderNo { get; set; }
    public int OrderIdx { get; set; }
}


public class Customer
{
    public int CusID { get; set; }
    public string CusHN { get; set; }
    public string CusName { get; set; }
    public string CusLastName { get; set; }
    public string CusNickname { get; set; }
    public string CusTel { get; set; }
    public string CusPassportID { get; set; }
    public string CusSex { get; set; }
    public string CusBirthDay { get; set; }
    public string Address { get; set; }
    public string District { get; set; }
    public string SubDistrict { get; set; }
    public string Province { get; set; }
    public string ZipCode { get; set; }
    public int Overdue { get; set; }
    public int TotalPay { get; set; }
    public int CustomerTypeID { get; set; }
    public string CustomerTypeName { get; set; }

}




public enum CheckReturnCus
{
    Other = -99,
    ErrorAcount = 2,
    ErrorIns = 1,
    Success = 0
}


public enum CheckReturnQueue
{
    Other = -99,
    ErrorAcount = 2,
    ErrorIns = 1,
    Success = 0
}
