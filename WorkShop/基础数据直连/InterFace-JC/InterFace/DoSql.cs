using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterFace
{
    public class DoSql
    {
        public DataTable V6_Login(String UserName, String PassWord)
        {
            String Mysql = "v6_Login_JK " + Conn.QuotedStr(UserName) + "," + Conn.QuotedStr(PassWord);
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
        public DataTable GETPERSON()
        {
            String Mysql = "select WORK_NO,PASSWORD from PERSON WHERE P_TYPE=3";
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
        public String PT_JK_BTNCORPGOODSINFO(int UserId, String Items)
        {
            String Mysql = "PT_JK_BTNCORPGOODSINFO " + UserId + "," + Conn.QuotedStr(Items) + "," + Conn.QuotedStr("GRIDDATA/ITEM");
            DataTable dt= SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            if (dt.Rows.Count > 0)
                return dt.Rows[0][1].ToString();
            return "";
        }
        public DataTable JK_BTNADDRESS(int UserId, String Items)
        {
            String Mysql = "JK_BTNADDRESS " + UserId + "," + Conn.QuotedStr(Items) + "," + Conn.QuotedStr("GRIDDATA/ITEM");
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }
        public DataTable QN_UPDATEDPVCORPGOODSINFO()
        {
            String Mysql = "QN_UPDATEDPVCORPGOODSINFO ";
            DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
            return dt;
        }

    }
}
