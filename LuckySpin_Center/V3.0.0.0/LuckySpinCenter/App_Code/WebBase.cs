using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using wsLoginAmount;

/// <summary>
/// Summary description for WebBase
/// </summary>
public class WebBase : System.Web.UI.Page
{
    public const string KEY = "vpkdi^h]v'5k,googlef^lb8iy[55555";
    public const string SULT = ",u-o,vp^j.9hF9Ut";
    protected string SESSION_NAME = "EventCenter";
    public string PageLogin = "Login.aspx";
    public string PageHistory = "History.aspx";
    public string PageEvent = "Event.aspx";
    public string PageLuckySpinTopUpCenter = "LuckySpinTopUpCenter.aspx";
    public string PageAwardExtra = "AwardExtra.aspx";
    public string PageLogout = "";
    public WebBase()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void ClearCache()
    {
        Response.Expires = 0;
        Response.Cache.SetNoStore();
        Response.AppendHeader("Pragma", "no-cache");
        Response.CacheControl = "no-cache";
    }

    public void Insert_TransctLog(string Page, string LogMessage)
    {
        wsLuckySpinCenter.ServiceSoapClient wscenter = new wsLuckySpinCenter.ServiceSoapClient();
        try
        {
            //string UserID = "-";
            //if (!String.IsNullOrEmpty(EventLogin.UserID))
            //{
            //    UserID = EventLogin.UserID;
            //}

            wscenter.LogUser(EventLogin.UserID, Page, LogMessage, HttpContext.Current.Request.UserHostAddress, HttpContext.Current.Request.Browser.Browser);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            wscenter.Close();
        }
    }

    public EventSession EventLogin
    {
        get
        {
            EventSession session = new EventSession();
            if (this.Session[this.SESSION_NAME] != null)
            {
                session = (EventSession)this.Session[this.SESSION_NAME];
            }
            return session;

        }
        set
        {
            this.Session[this.SESSION_NAME] = value;
        }
    }

    public class EventSession
    {
        public bool IsLogin { get; set; }
        public string UserID { get; set; }
        public string Email { get; set; }
        public string IpAddress { get; set; }
        public string Username { get; set; }
        public string Prefix { get; set; }
        public int UserIdx { get; set; }
        public string EncryptEventID { get; set; }

        //public DateTime StartDate { get; set; }
        //public DateTime EndDate { get; set; }
        public DateTime RefillStartDate { get; set; }
        public DateTime RefillEndDate { get; set; }

        public int TotalItemList { get; set; }
        //public int CountDaliyMission { get; set; }
        //public int TotalMission { get; set; }

        public int NCashPoint { get; set; }

        public int Level { get; set; }
        public string EventDatail { get; set; }


        public int DisplayPoint { get; set; }
        //public int GetPoint { get; set; }
        //public int UsePoint { get; set; }
        public string Currency { get; set; }
        public int TypeTopUp { get; set; }
        public int AwardExtraType { get; set; }

        public int MissionPoint { get; set; }


        public int ItemPontExtra { get; set; }
        public int CountExtra { get; set; }
        public int CountDailyMission { get; set; }
        public int LoginTypeID { get; set; }
        public string LoginType { get; set; }
        public string Partner { get; set; }
        public string Domain { get; set; }
        public string Service_Code { get; set; }
        public string Signatrue { get; set; }
        public string Layout { get; set; }
        public int EventIdx { get; set; }
        public int GameServiceID { get; set; }
    }

    public int GetMemberType(string Prefix)
    {
        int Member = 0;

        switch (Prefix)
        {
            case "INPP":
                Member = 17;//MemberType.INPP_Playpark_Inter;
                break;
            case "THPP":
                Member = 1; // MemberType.THPP_Playpark;
                break;
            case "INFB":
                Member = 3;// MemberType.INFB_Facebook;
                break;
            case "INGG":
                Member = 19;// MemberType.INGG_Google_Inter;
                break;
            case "THAS":
                Member = 2;// MemberType.THAS_AID;
                break;
            default:
                break;
        }
        return Member;
    }

    public MemberType Member { get; set; }
    public enum MemberType
    {
        THPP_Playpark = 1,
        THAS_AID = 2,
        INFB_Facebook = 3,
        THTC_ThaiCyberGame = 4,
        RO_Ragnarok = 5,
        AU_Audition = 6,
        CB_Cabal = 7,
        YG_Yulgang = 8,
        GE_GranadoEspada = 9,
        MYPP_Playpark_Malaysia = 10,
        IDPP_Playpark_Indonesia = 11,
        PHPP_Playpark_Philipines = 12,
        VNPP_Playpark_Vietnam = 13,
        SGPP_Playpark_Singapore = 14,
        VNDZ_Vietnam = 15,
        OTPP_Plarpark_Other = 16,
        INPP_Playpark_Inter = 17,
        INMD_MobileID = 18,
        INGG_Google_Inter = 19,
        INLI_Line_Inter = 20,
        Other = 99
    }

    public GameService Service { get; set; }
    public enum GameService
    {
        Ragnarok = 1,
        Yulgang = 8,
        Audition = 10,
        GranadoEspada = 11,
        Cabal = 13,
        Ghost = 15,
        TwelveSky2 = 71,
        KingNaresuan = 78,
        Inw = 80,
        Rohan = 85,
        GigaSlave = 94,
        AVA = 96,
        DragonNest = 102,
        LostSaga = 105,
        S4League = 106,
        SuperStarKing = 115,
        EverPlanet = 117,
        SuddenAttack = 118,
        CounterStrike = 120,
        StarProject = 124,
        Elsword = 125,
        Audition2 = 128,
        FootballClubManager = 133,
        ShinChan = 134,
        Chaos = 136,
        PhantasyStarOnline2 = 143,
        Ragnarok2 = 144,
        TheExorcist = 146,
        DCUniverseOnline = 147,
        RagnarokMobile = 162,
        Yulgang2 = 165,
        AuditionWorld = 168,
        Strife = 169,
        Kritika = 175,
        Onimusha = 180,
        AdvanceDino = 188,
        HeartCastle = 189,
        DestinyOfThrones = 196,
        Dragonica = 197,
        PocketMapleStory = 200,
        Cabal2 = 202,
        LineOfSight = 203,
        QuestMasterV = 205,
        PuzzleGuardian = 208,
        DragonEncounter = 209,
        Gulong = 211,
        TalesRunner = 213,
        SuperSlug = 219,
        DragonicaPlayPark = 220,
        DisneyCatch = 223,
        ToyKart = 236,
        Luna = 237,
        AuditionS2 = 239,
        WarofHeroes = 241,
        Ran = 244
    }
}