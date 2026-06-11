using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using ZhongBaoTech.PublicBLL;

/// <summary>
///StrSql 的摘要说明
/// </summary>
public class StrSql
{
    public DataTable V6_Login(String UserName,String PassWord)
    {
        String Mysql = "v6_Login " + PubFunc.QuotedStr(UserName) + "," + PubFunc.QuotedStr(PassWord);
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        //DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public DataTable GETPERSON()
    {
        String Mysql = "select WORK_NO,PASSWORD from PERSON WHERE P_TYPE=3";
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        //DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public String PT_JK_BTNCORPGOODSINFO(int UserId,String Items)
    {
        String Mysql = "PT_JK_BTNCORPGOODSINFO " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        String Nret = Conn.DoSql(Mysql);
        return Nret;
    }
    public DataTable QN_CORPGOODSINFO(int UserId,String Parastr)
    {
        String Mysql = "QN_CORPGOODSINFO " + UserId + "," + PubFunc.QuotedStr(Parastr);
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable BTN_HISGOODSINFO(int UserId, String Items)
    {
        String Mysql = "BTN_HISGOODSINFO " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable JK_BTNADDRESS(int UserId, String Items)
    {
        String Mysql = "JK_BTNADDRESS " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable QN_CORPADDRESS(int UserId)
    {
        String Mysql = "QN_CORPADDRESS " + UserId;
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable BTN_HISADDRESSINFO(int UserId, String Items)
    {
        String Mysql = "BTN_HISADDRESSINFO " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable QN_CORPCORPINFO(int UserId, String Parastr)
    {
        String Mysql = "QN_CORPCORPINFO " + UserId + "," + PubFunc.QuotedStr(Parastr);
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable BTN_HISCORPINFO(int UserId, String Items)
    {
        String Mysql = "BTN_HISCORPINFO " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable QN_TBR_ORDERS(int UserId, String Parastr,String WebPar)
    {
        String Mysql = "QN_TBR_ORDERS " + UserId + "," + PubFunc.QuotedStr(Parastr) + "," + PubFunc.QuotedStr(WebPar);
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable PT_JK_BTNRETURNORDERNO(int UserId, int Opcode, String Items)
    {
        String Mysql = "PT_JK_BTNRETURNORDERNO " + UserId + "," + Opcode + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable QN_TBR_ORDERS_QR(int UserId)
    {
        String Mysql = "QN_TBR_ORDERS_QR " + UserId;
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable PT_JK_BTNSETORDERQR(int UserId, String Items)
    {
        String Mysql = "PT_JK_BTNSETORDERQR " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable QN_GETORDERATION(int UserId, int Par, String WebPar)
    {
        String Mysql = "QN_GETORDERATION " + UserId + "," + Par + "," + PubFunc.QuotedStr(WebPar);
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable PT_JK_BTNORDERRETURNADD(int UserId, String Items)
    {
        String Mysql = "PT_JK_BTNORDERRETURNADD " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable BTN_EDITPASS(int UserId, String Items)
    {
        String Mysql = "BTN_EDITPASS " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
}
