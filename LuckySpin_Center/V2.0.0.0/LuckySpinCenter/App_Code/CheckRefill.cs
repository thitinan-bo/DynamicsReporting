using NSmartService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for CheckRefill
/// </summary>
public class CheckRefill : WebBase
{
    #region New PromotionRealTime

    public int CheckRefillByAmount_PlayMall_RealTime(string UserId, int GameServiceId, int Channel, int ChannelDistributor, int package, int StartDTRefill, int EndDTRefill, ref bool resultMsg)
    {
        int Return_Amount = 0;
        NSmartServiceClient nSmartService = new NSmartServiceClient();
        resultMsg = false;
        try
        {
            RefillByAmount_Playmall_RealTime result = new RefillByAmount_Playmall_RealTime();

            result = nSmartService.CheckRefillByAmount_Playmall_RealTime(UserId, GameServiceId, Channel, ChannelDistributor, package, StartDTRefill, EndDTRefill);

            switch (result.Result)
            {
                case ResultAmountRefill_Playmall_RealTime.Success:
                    resultMsg = true;
                    Return_Amount = result.AmountRefill;
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidChannelDistributorType:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidChannel:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidEndDT:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidGameserviceTypeID:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidPrice:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidStartDT:
                    break;
                case ResultAmountRefill_Playmall_RealTime.InvalidUserID:
                    break;
                case ResultAmountRefill_Playmall_RealTime.TransactionError:
                    break;
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            nSmartService.Close();
        }

        return Return_Amount;
    }

    public int CheckRefillByCash_PlayMall_RealTime(string UserId, int GameServiceId, string CurrencyCode, int ChannelDistributor, int StartDTRefill, int EndDTRefill, ref bool resultMsg)
    {
        int Return_Amount = 0;
        NSmartServiceClient nSmartService = new NSmartServiceClient();
        resultMsg = false;
        try
        {
            RefillByCash_Playmall_RealTime result = new RefillByCash_Playmall_RealTime();

            result = nSmartService.CheckRefillByCash_Playmall_RealTime(UserId, GameServiceId, CurrencyCode, ChannelDistributor, StartDTRefill, EndDTRefill);

            switch (result.Result)
            {
                case ResultCashRefill_Playmall_RealTime.Success:
                    resultMsg = true;
                    Return_Amount = result.CashRefill;
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidChannelDistributorType:
                    break;
                case ResultCashRefill_Playmall_RealTime.NotFoundUserID:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidEndDT:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidGameserviceTypeID:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidCurrencyCode:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidStartDT:
                    break;
                case ResultCashRefill_Playmall_RealTime.InvalidUserID:
                    break;
                case ResultCashRefill_Playmall_RealTime.TransactionError:
                    break;
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            nSmartService.Close();
        }

        return Return_Amount;
    }

    public int CheckRefillByChannelTotalCash_Playmall_RealTime(string UserId, int GameServiceId, int Channel, int ChannelDistributor, int StartDTRefill, int EndDTRefill, int package, ref bool resultMsg)
    {
        int Return_Amount = 0;
        NSmartServiceClient nSmartService = new NSmartServiceClient();
        resultMsg = false;
        try
        {
            RefillByChannelTotalCash_Playmall_RealTime result = new RefillByChannelTotalCash_Playmall_RealTime();

            result = nSmartService.CheckRefillByChannelTotalCash_Playmall_RealTime(UserId, GameServiceId, Channel, ChannelDistributor, StartDTRefill, EndDTRefill, package);

            switch (result.Result)
            {
                case ResultByChannelTotalCashRefill_Playmall_RealTime.Success:
                    resultMsg = true;
                    Return_Amount = result.CashRefill;
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidChannelDistributorType:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidChannel:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidEndDT:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidGameserviceid:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidPrice:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidStartDT:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.InvalidUserID:
                    break;
                case ResultByChannelTotalCashRefill_Playmall_RealTime.TransactionError:
                    break;
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            nSmartService.Close();
        }

        return Return_Amount;
    }

    #endregion
}