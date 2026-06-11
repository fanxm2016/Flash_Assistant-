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
using System.Xml;
using System.Text;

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
    public static String XmlStr(String orderXML)
    {
        orderXML = orderXML.Replace("&", "").Replace("&", "");
        DataTable dt = Conn.CXmlToDatatTable(orderXML, 0);
        if (dt.Rows.Count > 0)
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = Encoding.GetEncoding("gb2312");
            settings.OmitXmlDeclaration = true;
            StringBuilder sb = new StringBuilder();
            XmlWriter xw = XmlWriter.Create(sb, settings);
            xw.WriteStartDocument();
            xw.WriteStartElement("GRIDDATA");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                xw.WriteStartElement("ITEM");
                xw.WriteAttributeString("ORDERCODE", dt.Rows[i]["ORDERCODE"].ToString());
                xw.WriteAttributeString("GOODSID", dt.Rows[i]["GOODSID"].ToString());
                xw.WriteAttributeString("PROGOODSID", dt.Rows[i]["PROGOODSID"].ToString());
                xw.WriteAttributeString("ORDERAMOUNT", dt.Rows[i]["ORDERAMOUNT"].ToString());
                xw.WriteAttributeString("ADDRESSID", dt.Rows[i]["ADDRESSID"].ToString());
                xw.WriteAttributeString("PROID", dt.Rows[i]["PROID"].ToString());
                xw.WriteAttributeString("MEMO", dt.Rows[i]["MEMO"].ToString());
                xw.WriteAttributeString("GOODSNAME", dt.Rows[i]["GOODSNAME"].ToString());
                xw.WriteAttributeString("SPEC", dt.Rows[i]["SPEC"].ToString());
                xw.WriteAttributeString("PRODUCER", dt.Rows[i]["PRODUCER"].ToString());
                xw.WriteEndElement();
            }
            xw.Flush();
            xw.Close();
            String Xml = Conn.XmlHeader + sb.ToString();
            return Xml;
        }
        return "";
    }
    public static String XmlStr_Xsdyrmyy(String orderXML)
    {
        orderXML = orderXML.Replace("&", "").Replace("&", "");
        DataTable dt = Conn.CXmlToDatatTable(orderXML, 0);
        if (dt.Rows.Count > 0)
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = Encoding.GetEncoding("gb2312");
            settings.OmitXmlDeclaration = true;
            StringBuilder sb = new StringBuilder();
            XmlWriter xw = XmlWriter.Create(sb, settings);
            xw.WriteStartDocument();
            xw.WriteStartElement("GRIDDATA");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                xw.WriteStartElement("ITEM");
                xw.WriteAttributeString("ORDERCODE", dt.Rows[i]["ORDERCODE"].ToString());
                xw.WriteAttributeString("GOODSID", dt.Rows[i]["GOODSID"].ToString());
                xw.WriteAttributeString("PROGOODSID", dt.Rows[i]["PROGOODSID"].ToString());
                xw.WriteAttributeString("ORDERAMOUNT", dt.Rows[i]["ORDERAMOUNT"].ToString());
                xw.WriteAttributeString("ADDRESSID", dt.Rows[i]["ADDRESSID"].ToString());
                xw.WriteAttributeString("PROID", dt.Rows[i]["PROID"].ToString());
                xw.WriteAttributeString("HISPRICE", dt.Rows[i]["HISPRICE"].ToString());
                xw.WriteAttributeString("DRUGCODE", dt.Rows[i]["DRUGCODE"].ToString());
                xw.WriteAttributeString("MEMO", dt.Rows[i]["MEMO"].ToString());
                xw.WriteAttributeString("GOODSNAME", dt.Rows[i]["GOODSNAME"].ToString());
                xw.WriteAttributeString("SPEC", dt.Rows[i]["SPEC"].ToString());
                xw.WriteAttributeString("PRODUCER", dt.Rows[i]["PRODUCER"].ToString());
                xw.WriteEndElement();
            }
            xw.Flush();
            xw.Close();
            String Xml = Conn.XmlHeader + sb.ToString();
            return Xml;
        }
        return "";
    }
    public DataSet HIS_ORDERS_SAVE(int UserId,String Items)
    {
        String Mysql = "HIS_ORDERS_SAVE " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataSet ds = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql);
        return ds;
    }

    public DataSet HIS_ORDERS_SAVE_Xsdyrmyy(int UserId, String Items)
    {
        String Mysql = "HIS_ORDERS_SAVE_Xsdyrmyy " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataSet ds = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql);
        return ds;
    }
    public DataTable HIS_QN_ORDERRATION(int UserId,String TypeId,String AddressId,String ProId)
    {
        String Mysql = "HIS_QN_ORDERRATION " + UserId + "," + PubFunc.QuotedStr(TypeId) + "," + PubFunc.QuotedStr(AddressId) + "," + PubFunc.QuotedStr(ProId);
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable HIS_REV_TBR_ORDERRATION(int UserId, String Items)
    {
        String Mysql = "HIS_REV_TBR_ORDERRATION " + UserId + "," + PubFunc.QuotedStr(Items) + "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable BTN_ADDLOG(int UserId, int Type,String Content)
    {
        String Mysql = "BTN_ADDLOG " + UserId + "," + Type + "," + PubFunc.QuotedStr(Content);
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable HIS_QN_ORDERRATION_LA(int UserId, String InvoiceID)
    {
        String Mysql = "HIS_QN_ORDERRATION_LA " + UserId + "," + PubFunc.QuotedStr(InvoiceID);
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
    public DataTable HIS_QN_ORDERRATION_Xsdyrmyy(int UserId, String InvoiceID,String ProId)
    {
        String Mysql = "HIS_QN_ORDERRATION_Xsdyrmyy " + UserId + "," + PubFunc.QuotedStr(InvoiceID) + "," + PubFunc.QuotedStr(ProId);
        DataTable dt = SqlHelper.ExecuteDataset(Conn.connection, CommandType.Text, Mysql).Tables[0];
        return dt;
    }
}
