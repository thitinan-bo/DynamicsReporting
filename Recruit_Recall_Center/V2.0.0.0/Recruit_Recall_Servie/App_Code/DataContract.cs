using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;


[DataContract]
public enum ReturnCheckRegister
{
    OtherError = 99,
    CanNotJoin = 1,
    CanJoin = 0
}


public class ReturnDataEvent
{
    [DataMember]
    public int EventID { get; set; }
    [DataMember]
    public int GameServiceID { get; set; }
    [DataMember]
    public string EventName { get; set; }
    [DataMember]
    public string StatusEvent { get; set; }
    [DataMember]
    public ResultEventStatus EventStatus { get; set; }
    [DataMember]
    public string TitleNewUserUrl { get; set; }
    [DataMember]
    public string TitleWelcomeUrl { get; set; }
    [DataMember]
    public string EventDesc { get; set; }

    [DataMember]
    public string LinkGetItem { get; set; }

}

[DataContract]
public enum EventType
{
    OtherError = 99,
    NewUsers = 1,
    WelcomeBackReFill = 2,
    WelcomeBackNoReFill = 3,
}

[DataContract]
public class ReturnCheckUserInfo
{
    [DataMember]
    public int UserIdx { get; set; }

    [DataMember]
    public int EventTypeID { get; set; }


    [DataMember]
    public ResultCheckUserInfo UserInfo { get; set; }

}


[DataContract]
public enum ResultCheckUserInfo
{
    ErrorOther = 99,
    Already = 1,
    NewUser = 0
}


[DataContract]
public class ReturnHistoryUser_Condition
{
    [DataMember]
    public int HistoryUser_GetItemID { get; set; }
    [DataMember]
    public int GetItemConditionID { get; set; }
    [DataMember]
    public int EventTypeID { get; set; }

    [DataMember]
    public int EventID { get; set; }
    [DataMember]
    public int ConditionID { get; set; }

    [DataMember]
    public int ItemID { get; set; }
    [DataMember]
    public int StarusGetItem { get; set; }

    [DataMember]
    public int UserPoint { get; set; }


    [DataMember]
    public string ConditionBannerDisplay { get; set; }
    [DataMember]
    public DateTime StartDateCondition { get; set; }
    [DataMember]
    public DateTime EndDateCondition { get; set; }

    [DataMember]
    public int ConditionPoint { get; set; }

    [DataMember]
    public string ItemCode { get; set; }

}




[DataContract]
public class ReturnDataEventCondition
{
    [DataMember]
    public int EventConditionID { get; set; }
    [DataMember]
    public int EventID { get; set; }

    [DataMember]
    public int ConditionID { get; set; }

    [DataMember]
    public int EventTypeID { get; set; }

    [DataMember]
    public string ConditionBannerDisplay { get; set; }


    [DataMember]
    public DateTime StartDateCondition { get; set; }
    [DataMember]
    public DateTime EndDateCondition { get; set; }
    [DataMember]
    public int ConditionPoint { get; set; }
    [DataMember]
    public string StatusCondition { get; set; }

    [DataMember]
    public Condition ConditionDetail { get; set; }
    [DataMember]
    public EventType EventTypeDetail { get; set; }





}
//[DataContract]

//public enum EventType
//{
//    OtherError = 99,
//    NewUsers = 1,
//    WelcomeBackReFill = 2,
//    WelcomeBackNoReFill = 3,

//}

[DataContract]
public enum Condition
{
    OtherError = 99,
    CheckTotalOnline = 9,
    CheckTotalLoginDate = 8,
    CheckNoTopupRefill = 7,
    CheckTopupRefill = 6,
    CheckLogLogin = 5,
    RecruitRecall = 4,
    CheckLV = 3,
    CheckRefill = 2,
    CheckRegister = 1
}


[DataContract]
public enum ResultEventStatus
{
    ElseError = 99,
    CloseEvent = 0,
    Open = 1
}

[DataContract]
public class ReturnDataGame
{
    [DataMember]
    public int gameServiceID { get; set; }
    [DataMember]
    public string gameName { get; set; }
    [DataMember]
    public string loginType { get; set; }
    [DataMember]
    public string partner { get; set; }
    [DataMember]
    public string domain { get; set; }
    [DataMember]
    public string service_Code { get; set; }
    [DataMember]
    public string signatrue { get; set; }
    [DataMember]
    public string layout { get; set; }
    [DataMember]
    public string game_Images { get; set; }
}


[DataContract]
public class ReturnDataUserPrifix
{
    [DataMember]
    public string UserNsmart { get; set; }
    [DataMember]
    public string UserFixItem { get; set; }
}



[DataContract]
public enum ResultLogTopup
{
    ElseError = 99,
    NoData = 0,
    HaveData = 1
}

[DataContract]
public class ReturnDataGetItem
{
    [DataMember]
    public string itemCode { get; set; }
    [DataMember]
    public ResultGetItem resultGet { get; set; }
}


[DataContract]
public enum ResultGetItem
{


    ElseError = 99,
    UpdateHostoryError = 5,
    UpdateStockItemError = 4,
    ItemOutOfStock = 3,
    NoInCondition = 2,
    AlredyGetItem = 1,
    Success = 0
}

[DataContract]
public enum ResultLogRecall
{
    ElseError = 99,
    NotJoine = 1,
    Joine = 0
}

//-- 1 Alredy Get ITem 1 --เคยรับไปแล้ว	
//-- 2 -- ไม่ผ่านเงือ่นไข
//-- 3 --ไอเท็มหมด
//-- 4  --- Update Error

public class ReturnDataRan
{

    [DataMember]
    public string Chaname { get; set; }
    [DataMember]
    public string MaxLevel { get; set; }

    [DataMember]
    public ResultDataRan resultData { get; set; }
}

[DataContract]
public enum ResultDataRan
{
    ElseError = 99,
    CharacterNotFound = 3,
    UserNotFound = 2,
    UserInvalid = 1,
    success = 0

}

