using System;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Data;
using System.Xml;
using System.Text;
using System.Web.Services.Description;
using System.Net;
using System.Net.Cache;
using System.IO;
using ZhongBaoTech.PublicBLL;

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// 若要允许使用 ASP.NET AJAX 从脚本中调用此 Web 服务，请取消对下行的注释。
// [System.Web.Script.Services.ScriptService]
public class Service : System.Web.Services.WebService
{
    private StrSql strsql = new StrSql();
    public Service () {

        //如果使用设计的组件，请取消注释以下行 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld() {
        return "Hello World";
    }
    [WebMethod]
    public String V6_Login(String UserName,String PassWord)
    {
        try
        {
            //PassWord = Conn.MD5Base64(PassWord);
            DataTable dt = strsql.V6_Login(UserName.Trim(), PassWord.Trim());
            return TXml(dt);
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    [WebMethod]
    public String PT_JK_BTNCORPGOODSINFO(int UserId, String orderXML)
    {
        try
        {
            String Xml = Conn.XmlHeader + orderXML;
            return strsql.PT_JK_BTNCORPGOODSINFO(UserId, Xml);
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    [WebMethod]
    public String JK_BTNADDRESS(int UserId, String Items)
    {
        try
        {
            return BtnXml(strsql.JK_BTNADDRESS(UserId, Items));
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    [WebMethod]
    public String QN_CORPADDRESS(int UserId)
    {
        try
        {
            return TXml(strsql.QN_CORPADDRESS(UserId));
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    [WebMethod]
    public String QN_TBR_ORDERS(int UserId, String Parastr,String WebPar)
    {
        try
        {
            return TXml(strsql.QN_TBR_ORDERS(UserId, Parastr, WebPar));
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    [WebMethod]
    public String PT_JK_BTNRETURNORDERNO(int UserId,int Opcode, String Items)
    {
        try
        {
            return BtnXml(strsql.PT_JK_BTNRETURNORDERNO(UserId, Opcode, Items));
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    [WebMethod]
    public String QN_TBR_ORDERS_QR(int UserId)
    {
        try
        {
            return TXml(strsql.QN_TBR_ORDERS_QR(UserId));
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    [WebMethod]
    public String PT_JK_BTNSETORDERQR(int UserId, String Items)
    {
        try
        {
            return BtnXml(strsql.PT_JK_BTNSETORDERQR(UserId, Items));
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    [WebMethod]
    public String QN_GETORDERATION(int UserId,int Par, String WebPar)
    {
        try
        {
            return TXml(strsql.QN_GETORDERATION(UserId, Par, WebPar));
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    [WebMethod]
    public String PT_JK_BTNORDERRETURNADD(int UserId, String Items)
    {
        try
        {
            return BtnXml(strsql.PT_JK_BTNORDERRETURNADD(UserId, Items));
        }
        catch
        {
            return "<GRIDDATA><DATA>数据格式错误，请联系管理员</DATA></GRIDDATA>";
        }
    }
    public String BtnXml(DataTable dt)
    {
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
                xw.WriteStartElement("MESSAGE");
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    xw.WriteStartElement(dt.Columns[j].ColumnName);
                    xw.WriteString(dt.Rows[i][dt.Columns[j].ColumnName].ToString());
                    xw.WriteEndElement();
                    xw.Flush();
                }
                xw.WriteEndElement();
                xw.Flush();
            }
            xw.Close();
            String tXml1 = Conn.XmlHeader + sb.ToString();
            return tXml1;
        }
        return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>暂无数据</RETMSG></MESSAGE></GRIDDATA>";
    }
    public String TXml(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = Encoding.GetEncoding("gb2312");
            settings.OmitXmlDeclaration = true;
            StringBuilder sb = new StringBuilder();
            XmlWriter xw = XmlWriter.Create(sb, settings);
            xw.WriteStartDocument();
            xw.WriteStartElement("GRIDDATA");
            xw.WriteStartElement("MESSAGE");
            xw.WriteStartElement("RET");
            xw.WriteString("1");
            xw.WriteEndElement();
            xw.Flush();
            xw.WriteStartElement("RETMSG");
            xw.WriteString("获取成功");
            xw.WriteEndElement();
            xw.Flush();
            xw.WriteEndElement();
            xw.Flush();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                xw.WriteStartElement("DATA");
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    xw.WriteStartElement(dt.Columns[j].ColumnName);
                    xw.WriteString(dt.Rows[i][dt.Columns[j].ColumnName].ToString());
                    xw.WriteEndElement();
                    xw.Flush();
                }
                xw.WriteEndElement();
                xw.Flush();
            }
            xw.Close();
            String tXml1 = Conn.XmlHeader + sb.ToString();
            return tXml1;
        }
        return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>暂无数据</RETMSG></MESSAGE></GRIDDATA>";
    }
}
