using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterFace
{
    public class Dosql
    {
        public DataTable V6_Login(String UserName, String PassWord)
        {
            String Mysql = "v6_Login " + Conn.QuotedStr(UserName) + "," + Conn.QuotedStr(PassWord);
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
        public DataTable GETPERSON()
        {
            String Mysql = "select WORK_NO,PASSWORD from PERSON WHERE P_TYPE=3";
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
        public DataTable QN_CORPADDRESS(int UserId)
        {
            String Mysql = "QN_CORPADDRESS " + UserId;
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
        public DataTable QN_TBR_ORDERS(int UserId, String Parastr, String WebPar)
        {
            String Mysql = "QN_TBR_ORDERS " + UserId + "," + Conn.QuotedStr(Parastr) + "," + Conn.QuotedStr(WebPar);
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
        public DataTable PT_JK_BTNRETURNORDERNO(int UserId, int Opcode, String Items)
        {
            String Mysql = "PT_JK_BTNRETURNORDERNO " + UserId + "," + Opcode + "," + Conn.QuotedStr(Items) + "," + Conn.QuotedStr("GRIDDATA/ITEM");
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
            String Mysql = "PT_JK_BTNSETORDERQR " + UserId + "," + Conn.QuotedStr(Items) + "," + Conn.QuotedStr("GRIDDATA/ITEM");
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
        public DataTable QN_GETORDERATION(int UserId, int Par, String WebPar)
        {
            String Mysql = "QN_GETORDERATION " + UserId + "," + Par + "," + Conn.QuotedStr(WebPar);
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
        public DataTable PT_JK_BTNORDERRETURNADD(int UserId, String Items)
        {
            String Mysql = "PT_JK_BTNORDERRETURNADD " + UserId + "," + Conn.QuotedStr(Items) + "," + Conn.QuotedStr("GRIDDATA/ITEM");
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
    }
}
