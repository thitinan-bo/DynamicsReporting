using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

[DataContract]
public class ReturnDataCheckLogin
{
    [DataMember]
    public int LoginTypeID { get; set; }
    [DataMember]
    public int GameServiceID { get; set; }
    [DataMember]
    public string LoginType { get; set; }
    [DataMember]
    public string Partner { get; set; }
    [DataMember]
    public string Domain { get; set; }
    [DataMember]
    public string Service_Code { get; set; }
    [DataMember]
    public string Signatrue { get; set; }
    [DataMember]
    public string Layout { get; set; }
    [DataMember]
    public string PrifixUserNsmart { get; set; }
    [DataMember]
    public string PrifixUserFixItem { get; set; }
}


[DataContract]
public class DataLoginTypeGame
{
    [DataMember]
    public string LoginType { get; set; }
}


[DataContract]
public class ReturnCheckEvent
{
    [DataMember]
    public int EventID { get; set; }
    [DataMember]
    public int GameServiceID { get; set; }
    [DataMember]
    public string EventName { get; set; }
    [DataMember]
    public string EventDetail { get; set; }
    [DataMember]
    public DateTime RefillStartDate { get; set; }
    [DataMember]
    public DateTime RefillEndDate { get; set; }
    [DataMember]
    public int GetPoint { get; set; }
    [DataMember]
    public int UsePoint { get; set; }
    [DataMember]
    public string Currency { get; set; }
    [DataMember]
    public int TypeTopUp { get; set; }
    [DataMember]
    public int PointExtra { get; set; }
    [DataMember]
    public int AwardExtraType { get; set; }
    [DataMember]
    public int EventStatus { get; set; }
    [DataMember]
    public ResultCheckEvent ChkEvent { get; set; }
}

[DataContract]
public class ReturnCheckUserInfo
{
    [DataMember]
    public int UserIdx { get; set; }
    [DataMember]
    public string UserID { get; set; }
    //[DataMember]
    //public int GameServiceID { get; set; }
    //[DataMember]
    //public int LoginTypeID { get; set; }
    //[DataMember]
    //public string DateTime { get; set; }
    //[DataMember]
    //public int EventIdx { get; set; }
    [DataMember]
    public int Point { get; set; }
    [DataMember]
    public ResultCheckUserInfo UserInfo { get; set; }
    //[DataMember]
    //public ResultGetBalancePoint GetBalancePoint { get; set; }
}

[DataContract]
public class ReturnDataItem
{
    [DataMember]
    public int Idx { get; set; }
    [DataMember]
    public int ItemID { get; set; }
    [DataMember]
    public int ItemCodeIdx { get; set; }
    [DataMember]
    public string ItemName { get; set; }
    [DataMember]
    public string ItemDesc { get; set; }
    [DataMember]
    public int ItemType { get; set; }
    [DataMember]
    public string ItemCode { get; set; }
    [DataMember]
    public string ItemImage { get; set; }
    [DataMember]
    public string ItemImageDesc { get; set; }
    [DataMember]
    public int ItemStatus { get; set; }
    [DataMember]
    public int Point { get; set; }
    [DataMember]
    public int EventIdx { get; set; }
    [DataMember]
    public int UserIdx { get; set; }
    [DataMember]
    public string UserID { get; set; }
    [DataMember]
    public int StatusGet { get; set; }
    [DataMember]
    public DateTime UserGetDate { get; set; }
    [DataMember]
    public ResultUserGetItem UserGetItem { get; set; }
}

[DataContract]
public class ReturnChkGameIDYG
{
    [DataMember]
    public ResultChkGameIDYG ChkGameIDYG { get; set; }
}

[DataContract]
public class ReturnMission
{
    [DataMember]
    public int Idx { get; set; }
    [DataMember]
    public int MissionID { get; set; }
    [DataMember]
    public string MissionName { get; set; }
    [DataMember]
    public string MissionDesc { get; set; }
    [DataMember]
    public int Condition { get; set; }
    [DataMember]
    public string ConditionDesc { get; set; }
    [DataMember]
    public string MissionMap { get; set; }
    [DataMember]
    public int MissionType { get; set; }
    [DataMember]
    public int MissionStatus { get; set; }
    [DataMember]
    public int EventIdx { get; set; }
    //[DataMember]
    //public int CountGet { get; set; }
    [DataMember]
    public int TotalItemList { get; set; }
    [DataMember]
    public int CountDailyMission { get; set; }
    [DataMember]
    public int TotalMission { get; set; }
    [DataMember]
    public int PointExtra { get; set; }
    [DataMember]
    public ResultInsMission InsMission { get; set; }

 
}

[DataContract]
public class ReturnEventAULuckySpin
{
    [DataMember]
    public int Condition { get; set; }
    [DataMember]
    public ResultEventAULuckySpin EventAULuckySpin { get; set; }
}

[DataContract]
public class ReturnChkLoginOnlineTimeRAN
{
    [DataMember]
    public int OnlineTime { get; set; }
    [DataMember]
    public ResultChkLoginOnlineTimeRAN LoginOnlineTimeRAN { get; set; }
}

[DataContract]
public class ReturnChkDungeonRAN
{
    [DataMember]
    public ResultChkDungeonRAN DungeonRAN { get; set; }
}

[DataContract]
public enum ResultCheckEvent
{
    ElseError = 99,
    CloseEvent = 1,
    Open = 0
}

[DataContract]
public enum ResultCheckUserInfo
{
    ErrorOther = 99,
    Already = 1,
    NewUser = 0
}

//[DataContract]
//public enum ResultUPDBalancePoint
//{
//    ErrorOther = 99,
//    SelPointError = 1,
//    GetPointError = 2,
//    UsePointError = 3,
//    Success = 0
//}

[DataContract]
public enum ResultUserGetItem
{

    ErrorOther = 99,
    UserFound = 1,
    PointNotUse = 2,
    PointFound = 3,
    NoITem = 4,
    ItemOutofStock = 5,
    UpdatePointError = 6,
    UpdateStockError = 7,
    UserGetItemError = 8,
    Success = 0
}

[DataContract]
public enum ResultChkGameIDYG
{
    ErrorOther = 99,
    NoUser = 1,
    Success = 0
}

[DataContract]
public enum ResultInsMission
{
    ElseError = 99,
    InsertError = 1,
    Success = 0
}

[DataContract]
public enum ResultEventAULuckySpin
{
    Fail = 1,
    UserNotFound = 2,
    EventNumInvalid = 3,
    Success = 0
}

[DataContract]
public enum ResultChkLoginOnlineTimeRAN
{
    ElseError = 99,
    DateInvalit = 4,
    EndDateInvalit = 3,
    StartDateInvalit = 2,
    UserIDInvalit = 1,
    Success = 0
}

[DataContract]
public enum ResultChkDungeonRAN
{
    ElseError = 99,
    DungInvalid = 5,
    NotFinish = 4,
    UserIDNotFound = 3,
    DateInvalid = 2,
    userIDInvalid = 1,
    Success = 0
}

/////////////////////////////

[DataContract]
public enum ResultUPDBalancePoint
{
    ErrorOther = 99,
    UserNotFound = 1,
    ConditionFail = 2,
    AlredyGetPoint = 3,
    InsertError = 4,
    UpdatePointErr = 5,
    Success = 0
}
