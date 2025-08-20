using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

[DataContract]
public class ReturnDataEvent
{
    [DataMember]
    public int EventIdx { get; set; }
    [DataMember]
    public int GameServiceID { get; set; }
    [DataMember]
    public string EventName { get; set; }
    [DataMember]
    public string EventDetail { get; set; }
    [DataMember]
    public DateTime EventStart { get; set; }
    [DataMember]
    public DateTime EventEnd { get; set; }
    [DataMember]
    public DateTime RefillStartDate { get; set; }
    [DataMember]
    public DateTime RefillEndDate { get; set; }
    [DataMember]
    public string PointItem { get; set; }
    [DataMember]
    public string Currency { get; set; }

    [DataMember]
    public string TypeTopUp { get; set; }

    [DataMember]
    public string PointExtra { get; set; }
    [DataMember]
    public string AwardExtraType { get; set; }
    [DataMember]
    public string EventStatus { get; set; }




}
