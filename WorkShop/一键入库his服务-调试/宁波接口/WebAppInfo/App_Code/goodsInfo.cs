using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using ZhongBaoTech.PublicBLL;
using ZhongBaoTech.UDQQuery;

/// <summary>
/// goodsInfo 的摘要说明
/// </summary>
public class goodsInfo
{
    public DataTable QN_CORPGOODSINFO_WEB(String par, String webpar)
    {
        String Mysql = "QN_CORPGOODSINFO_WEB " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(webpar);
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public bool BTN_HISGOODSINFO_WEB(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_HISGOODSINFO_WEB " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public bool BTN_HISGOODSINFO_DET(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_HISGOODSINFO_DET " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public DataTable QN_CORPCORPINFO_WEB(String par, String webpar)
    {
        String Mysql = "QN_CORPCORPINFO_WEB " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(webpar);
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public bool BTN_HISCORPINFO(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_HISCORPINFO " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }//BTN_HISCORPINFOEDIT
    public bool BTN_HISCORPINFOEDIT(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_HISCORPINFOEDIT " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public DataTable QN_CORPADDRESS()
    {
        String Mysql = "QN_CORPADDRESS " + UdqPub.P_lsm;
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public DataTable QN_CORPPRODUCER()
    {
        String Mysql = "QN_CORPPRODUCER " + UdqPub.P_lsm;
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public DataTable QN_CORPORDERCECECK(String par, String webpar)
    {
        String Mysql = "QN_CORPORDERCECECK " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(webpar);
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public bool BTN_EDITORDER(System.Web.UI.Control control, int Opcode, String Item)
    {
        String Mysql = "BTN_EDITORDER " + UdqPub.P_lsm + "," + Opcode;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public DataTable QN_JKORDERRETURN()
    {
        String Mysql = "QN_JKORDERRETURN " + UdqPub.P_lsm;
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public DataTable QN_CORPORDERINFO(String par, String webpar)
    {
        String Mysql = "QN_CORPORDERINFO " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(webpar);
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public DataTable QN_GETHISORDERS()
    {
        String Mysql = "QN_GETHISORDERS " + UdqPub.P_lsm;
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }//
    public bool BTN_DELETEHISORDER(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_DELETEHISORDER " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public bool BTN_ORDERHISGOODSINFO(System.Web.UI.Control control, String ORDERID,int TYPEID)
    {
        String Mysql = "BTN_ORDERHISGOODSINFO " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(ORDERID);
        Mysql += "," + TYPEID;
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public DataTable QN_TBR_ORDERS_CHECK()
    {
        String Mysql = "QN_TBR_ORDERS_CHECK " + UdqPub.P_lsm + "," + PubFunc.QuotedStr("") + "," + PubFunc.QuotedStr("");
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public bool BTN_TBR_ORDERS_CHECK(System.Web.UI.Control control, String OrderNO)
    {
        String Mysql = "BTN_TBR_ORDERS_CHECK " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(OrderNO);
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }

    public string GetMemoByOrderId(System.Web.UI.Control control, int orderId)
    {
        string memo = string.Empty;
        string sql = "SELECT Memo FROM TBR_ORDERS WHERE ORDERID = @OrderId";

        // 使用数据库连接执行 SQL 查询
        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["Database"].ToString()))
        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@OrderId", orderId); // 防止 SQL 注入

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar(); // 返回查询结果的第一个值

                if (result != null && result != DBNull.Value)
                {
                    memo = result.ToString(); // 将结果转换为字符串
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "获取 Memo 时发生错误: " + ex.Message;
                // 异常处理，前端弹出错误信息
                System.Web.UI.ScriptManager.RegisterClientScriptBlock(control, control.GetType(), "error", "alert('" + errorMessage + "')", true);
            }
        }

        return memo; // 返回 Memo
    }


    public void UpdateSomeAttribute(int orderId, string newValue)
    {
        string sql = "UPDATE TBR_ORDERS SET ATTRIBUTEVALUE = @NewValue WHERE ORDERID = @OrderId";

        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["Database"].ToString()))
        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            // 使用参数防止 SQL 注入
            cmd.Parameters.AddWithValue("@NewValue", newValue);
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery(); // 执行更新语句
            }
            catch (Exception ex)
            {
                // 异常处理，可以根据需要记录日志或进行其他处理
                Console.WriteLine(ex.Message);
            }
        }
    }



}