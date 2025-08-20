using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ConDB
/// </summary>
public class ConDB
{
    string connectionString = String.Empty;
    public ConDB()
    {
        connectionString = "Data Source=DESKTOP-U6JKOJU\\SQLEXPRESS;Initial Catalog=TreeABeautyDB;User ID=sa;Password=p@ssw0rd";
        //connectionString = "Data Source=TASPMIS-ASSTHI\\SQLEXPRESS;Initial Catalog=TreeABeautyDB;Integrated Security=SSPI;";
    }


    public DataSet Search_Customer(int searchType, string dataSearch)
    {

        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_Search_Customer", sqlConn);
        try
        {
            sqlComm.Parameters.Add("@i_searchType", SqlDbType.Int).Value = searchType;
            sqlComm.Parameters["@i_searchType"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_Data", SqlDbType.VarChar, 100).Value = dataSearch;
            sqlComm.Parameters["@i_Data"].Direction = ParameterDirection.Input;


            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            return resultData;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }
    public Customer GetDataCustomer(int Cusid)
    {
        Customer customer = new Customer();
        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_SEL_Customer", sqlConn);
        try
        {

            sqlComm.Parameters.Add("@i_CusID", SqlDbType.Int).Value = Cusid;
            sqlComm.Parameters["@i_CusID"].Direction = ParameterDirection.Input;

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            if (resultData.Tables[0].Rows.Count != 0)
            {
                foreach (DataRow row in resultData.Tables[0].Rows)
                {
                    customer.CusHN = row["CusHN"].ToString();
                    customer.CusID = Convert.ToInt32(row["CusID"]);
                    customer.CusName = row["CusName"].ToString();
                    customer.CusLastName = row["CusLastName"].ToString();
                    customer.CusNickname = row["CusNickname"].ToString();
                    customer.CusBirthDay = Convert.ToString(Convert.ToDateTime(row["CusBirthDay"].ToString()).ToString("dd-MMM-yyyy"));
                    customer.CusSex = row["CusSex"].ToString();
                    customer.CusTel = row["CusTel"].ToString();
                    customer.CustomerTypeID = Convert.ToInt32(row["CustomerTypeID"]);
                    customer.CustomerTypeName = row["CustomerTypeName"].ToString();
                    customer.Address = row["Address"].ToString();
                    customer.CusPassportID = row["CusPassportID"].ToString();
                    customer.District = row["District"].ToString();
                    customer.SubDistrict = row["SubDistrict"].ToString();
                    customer.Province = row["Province"].ToString();
                    customer.ZipCode = row["ZipCode"].ToString();
                    customer.Overdue = 0;
                }
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
        return customer;
    }


    public DataSet Search_Course(int searchType, string dataSearch)
    {

        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_Search_Course", sqlConn);
        try
        {

            sqlComm.Parameters.Add("@i_searchType", SqlDbType.Int).Value = searchType;
            sqlComm.Parameters["@i_searchType"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_Data", SqlDbType.VarChar, 100).Value = dataSearch;
            sqlComm.Parameters["@i_Data"].Direction = ParameterDirection.Input;

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            return resultData;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }

    public ResultCustomer AddNewCustomer(string CusName, string CusLastName, string CusNickname, string CusTel, string CusPassportID, string sex, DateTime CusBirthDay, string Address, string District, string SubDistrict, string Province, string ZipCode, int CusType)
    {
        ResultCustomer returnValue = new ResultCustomer();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_INS_Customer", sqlConn);
        SqlDataAdapter sqlAdap = new SqlDataAdapter();

        try
        {
            sqlComm.Parameters.Add("@i_CusName", SqlDbType.VarChar, 50).Value = CusName;
            sqlComm.Parameters["@i_CusName"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusLastName", SqlDbType.VarChar, 50).Value = CusLastName;
            sqlComm.Parameters["@i_CusLastName"].Direction = ParameterDirection.Input; ;

            sqlComm.Parameters.Add("@i_CusNickname", SqlDbType.VarChar, 50).Value = CusNickname;
            sqlComm.Parameters["@i_CusNickname"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusTel", SqlDbType.VarChar, 50).Value = CusTel;
            sqlComm.Parameters["@i_CusTel"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusPassportID", SqlDbType.VarChar, 13).Value = CusPassportID;
            sqlComm.Parameters["@i_CusPassportID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusSex", SqlDbType.VarChar, 10).Value = sex;
            sqlComm.Parameters["@i_CusSex"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusBirthDay", SqlDbType.Date).Value = CusBirthDay;
            sqlComm.Parameters["@i_CusBirthDay"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_Address", SqlDbType.VarChar, 100).Value = Address;
            sqlComm.Parameters["@i_Address"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_District", SqlDbType.VarChar, 50).Value = District;
            sqlComm.Parameters["@i_District"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_SubDistrict", SqlDbType.VarChar, 100).Value = SubDistrict;
            sqlComm.Parameters["@i_SubDistrict"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_Province", SqlDbType.VarChar, 50).Value = Province;
            sqlComm.Parameters["@i_Province"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_ZipCode", SqlDbType.VarChar, 50).Value = ZipCode;
            sqlComm.Parameters["@i_ZipCode"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusType", SqlDbType.Int).Value = CusType;
            sqlComm.Parameters["@i_CusType"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@o_CusHN", SqlDbType.VarChar, 50);
            sqlComm.Parameters["@o_CusHN"].Direction = ParameterDirection.Output;

            sqlComm.Parameters.Add("@o_CusId", SqlDbType.Int);
            sqlComm.Parameters["@o_CusId"].Direction = ParameterDirection.Output;

            sqlComm.Parameters.Add("@o_return", SqlDbType.Int);
            sqlComm.Parameters["@o_return"].Direction = ParameterDirection.Output;

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }
            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            if (sqlComm.Parameters["@o_return"].Value != null)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        returnValue.HNno = sqlComm.Parameters["@o_CusHN"].Value.ToString();
                        returnValue.CusId = Convert.ToInt32(sqlComm.Parameters["@o_CusId"].Value);
                        returnValue.result = CheckReturnCus.Success;
                        break;
                    case 1:

                        returnValue.result = CheckReturnCus.ErrorAcount;
                        break;

                    default:

                        returnValue.result = CheckReturnCus.Other;
                        break;
                }
            }
            return returnValue;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }

    public ResultCustomer UpdateCustomer(int CusId, string CusHN, string CusName, string CusLastName, string CusNickname, string CusTel, string CusPassportID, string sex, DateTime CusBirthDay, string Address, string District, string SubDistrict, string Province, string ZipCode, int CusType)
    {
        ResultCustomer returnValue = new ResultCustomer();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_UPD_Customer", sqlConn);
        SqlDataAdapter sqlAdap = new SqlDataAdapter();

        try
        {
            sqlComm.Parameters.Add("@i_CusID", SqlDbType.Int).Value = CusId;
            sqlComm.Parameters["@i_CusID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusHN", SqlDbType.VarChar, 50).Value = CusHN;
            sqlComm.Parameters["@i_CusHN"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusName", SqlDbType.VarChar, 50).Value = CusName;
            sqlComm.Parameters["@i_CusName"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusLastName", SqlDbType.VarChar, 50).Value = CusLastName;
            sqlComm.Parameters["@i_CusLastName"].Direction = ParameterDirection.Input; ;

            sqlComm.Parameters.Add("@i_CusNickname", SqlDbType.VarChar, 50).Value = CusNickname;
            sqlComm.Parameters["@i_CusNickname"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusTel", SqlDbType.VarChar, 50).Value = CusTel;
            sqlComm.Parameters["@i_CusTel"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusPassportID", SqlDbType.VarChar, 13).Value = CusPassportID;
            sqlComm.Parameters["@i_CusPassportID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusSex", SqlDbType.VarChar, 10).Value = sex;
            sqlComm.Parameters["@i_CusSex"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusBirthDay", SqlDbType.Date).Value = CusBirthDay;
            sqlComm.Parameters["@i_CusBirthDay"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_Address", SqlDbType.VarChar, 100).Value = Address;
            sqlComm.Parameters["@i_Address"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_District", SqlDbType.VarChar, 50).Value = District;
            sqlComm.Parameters["@i_District"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_SubDistrict", SqlDbType.VarChar, 100).Value = SubDistrict;
            sqlComm.Parameters["@i_SubDistrict"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_Province", SqlDbType.VarChar, 50).Value = Province;
            sqlComm.Parameters["@i_Province"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_ZipCode", SqlDbType.VarChar, 50).Value = ZipCode;
            sqlComm.Parameters["@i_ZipCode"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CusType", SqlDbType.Int).Value = CusType;
            sqlComm.Parameters["@i_CusType"].Direction = ParameterDirection.Input;


            sqlComm.Parameters.Add("@o_return", SqlDbType.Int);
            sqlComm.Parameters["@o_return"].Direction = ParameterDirection.Output;

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }
            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            if (sqlComm.Parameters["@o_return"].Value != null)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        returnValue.result = CheckReturnCus.Success;
                        break;
                    case 1:

                        returnValue.result = CheckReturnCus.ErrorAcount;
                        break;

                    default:

                        returnValue.result = CheckReturnCus.Other;
                        break;
                }
            }
            return returnValue;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }

    public DataSet ShowQueue()
    {

        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_SEL_Queue_Watting", sqlConn);
        try
        {

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            return resultData;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }

    public DataSet ShowCourseDetail(int CourseTypeID, int CourseID)
    {

        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_SEL_CourseDetail", sqlConn);
        try
        {

            sqlComm.Parameters.Add("@i_CourseTypeID", SqlDbType.Int).Value = CourseTypeID;
            sqlComm.Parameters["@i_CourseTypeID"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@i_CourseID", SqlDbType.Int).Value = CourseID;
            sqlComm.Parameters["@i_CourseID"].Direction = ParameterDirection.Input;


            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            return resultData;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }

    public DataSet ShowCourseType(int courseID)
    {

        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_SEL_CourseType", sqlConn);
        try
        {

            sqlComm.Parameters.Add("@i_CourseID", SqlDbType.Int).Value = courseID;
            sqlComm.Parameters["@i_CourseID"].Direction = ParameterDirection.Input;


            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            return resultData;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }

    public DataSet ShowDrug(int drugID)
    {

        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_SEL_Drug", sqlConn);
        try
        {

            sqlComm.Parameters.Add("@i_DrugID", SqlDbType.Int).Value = drugID;
            sqlComm.Parameters["@i_DrugID"].Direction = ParameterDirection.Input;

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            return resultData;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }




    public CheckReturnQueue AddNewnQueue(int CusId)
    {
        CheckReturnQueue returnValue = new CheckReturnQueue();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_INS_Queue", sqlConn);
        SqlDataAdapter sqlAdap = new SqlDataAdapter();

        try
        {
            sqlComm.Parameters.Add("@i_CusId", SqlDbType.VarChar, 50).Value = CusId;
            sqlComm.Parameters["@i_CusId"].Direction = ParameterDirection.Input;

            sqlComm.Parameters.Add("@o_return", SqlDbType.Int);
            sqlComm.Parameters["@o_return"].Direction = ParameterDirection.Output;

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }
            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();
            if (sqlComm.Parameters["@o_return"].Value != null)
            {
                switch (Convert.ToInt32(sqlComm.Parameters["@o_return"].Value))
                {
                    case 0:
                        returnValue = CheckReturnQueue.Success;
                        break;
                    case 1:

                        returnValue = CheckReturnQueue.ErrorAcount;
                        break;

                    default:

                        returnValue = CheckReturnQueue.ErrorIns;
                        break;
                }
            }
            return returnValue;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }


    public DataSet ShowSaleType()
    {

        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_SEL_SaleType", sqlConn);
        try
        {

            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            return resultData;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }


    public OrderDetail GenOrder()
    {
        OrderDetail returnValue = new OrderDetail();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_GEN_OrderNo", sqlConn);
        SqlDataAdapter sqlAdap = new SqlDataAdapter();

        try
        {

            sqlComm.Parameters.Add("@o_OrderNo", SqlDbType.VarChar, 50);
            sqlComm.Parameters["@o_OrderNo"].Direction = ParameterDirection.Output;

            sqlComm.Parameters.Add("@o_OrderIdx", SqlDbType.Int);
            sqlComm.Parameters["@o_OrderIdx"].Direction = ParameterDirection.Output;



            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }
            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlComm.ExecuteNonQuery();



            if (sqlComm.Parameters["@o_return"].Value != null)
            {
                returnValue.OrderIdx = Convert.ToInt32(sqlComm.Parameters["@o_OrderIdx"].Value);
                returnValue.OrderNo = sqlComm.Parameters["@o_OrderNo"].Value.ToString();
            }

            return returnValue;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }

    public DataSet ShowEmp(int EmpID)
    {

        DataSet resultData = new DataSet();
        SqlDataAdapter sqlAdap = new SqlDataAdapter();
        SqlConnection sqlConn = new SqlConnection(connectionString);
        SqlCommand sqlComm = new SqlCommand("usp_SEL_Emp", sqlConn);
        try
        {
            sqlComm.Parameters.Add("@i_EmpID", SqlDbType.VarChar, 50).Value = EmpID;
            sqlComm.Parameters["@i_EmpID"].Direction = ParameterDirection.Input;



            if (sqlConn.State == ConnectionState.Closed)
            {
                sqlConn.Open();
            }

            sqlComm.CommandType = CommandType.StoredProcedure;
            sqlAdap = new SqlDataAdapter(sqlComm);
            sqlAdap.Fill(resultData);

            return resultData;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            sqlConn.Close();
            sqlConn.Dispose();
            sqlComm.Dispose();
            sqlAdap.Dispose();
        }
    }

}