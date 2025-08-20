using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
 

public class CheckMission : WebBase
{
    public int GetPointMission(int MissionType, int GameServiceID, string Domain, string UserID, string Currency, int MissionMapId,int MissionMap)
    {
        CheckRefill GetBilingPoint = new CheckRefill();
        CheckLogin Getlogin = new CheckLogin();
        CheckDungeonGame CheckDungeonGame = new CheckDungeonGame();
        CheckOnlineGame CheckOnlineGame = new CheckOnlineGame();

        int MissionPoint = 0;
       
        DateTime RefillDailyDate = DateTime.Now;
        try
        {


            switch (MissionType)
            {
                case 1://เช็คล็อคอิน
                    MissionPoint = Getlogin.CheckLoginGame(GameServiceID, Domain, UserID);
                    break;
                case 2://เช็คเวลาออนไลน์
                    MissionPoint = CheckOnlineGame.CheckOnline(GameServiceID, Domain, UserID);
                    break;
                case 3://เช็ครอบวิ่ง/รอบเต้น/ลงดัน
                    MissionPoint = CheckDungeonGame.CheckDungeon(GameServiceID, Domain, UserID, MissionMapId, MissionMap);
                    break;
                case 4://เช็คเติมเงิน        
                    MissionPoint = GetBilingPoint.GetCashpoint(UserID, GameServiceID, Currency, RefillDailyDate, RefillDailyDate);
                    break;
                default:
                    break;
            }


        }
        catch (Exception ex)
        {

            Insert_TransctLog("CheckMission", "CheckMission Error Exception | UserIdx : " + EventLogin.UserIdx + " | EventIdx : " + EventLogin.EventIdx + "| MissionType : " + MissionType + " | Exception : " + ex.Message.ToString());
        }
        finally
        {

        }

        return MissionPoint;

    }
}