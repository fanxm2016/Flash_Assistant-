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
    public Service() {

        //如果使用设计的组件，请取消注释以下行 
        //InitializeComponent(); 
    }
    [WebMethod]
    public String UpOrders(String UserName, String PassWord, String StrXml)
    {
        strsql.BTN_ADDLOG(1, 1, StrXml);
        Conn.SetLog(UserName + System.DateTime.Now.ToString("yyyy-MM-dd") + "入库", System.DateTime.Now.ToString() + ":" + StrXml);
        try
        {
            PassWord = Conn.MD5Base64(PassWord);
            DataTable dt = strsql.V6_Login(UserName.Trim(), PassWord.Trim());
            if (dt.Rows.Count > 0)
            {
                //return StrSql.XmlStr(StrXml);
                return DataSetToXml(strsql.HIS_ORDERS_SAVE(int.Parse(dt.Rows[0]["P_LSM"].ToString()), StrSql.XmlStr(StrXml)));
            }
            else
            {
                return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>用户名密码错误</RETMSG></MESSAGE></GRIDDATA>";
            }
        }
        catch
        {
            return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>数据格式错误，请联系管理员</RETMSG></MESSAGE></GRIDDATA>";
        }
    }

    [WebMethod]
    public String UpOrdersXsdyrmyy(String UserName, String PassWord, String StrXml)
    {
        strsql.BTN_ADDLOG(1, 1, StrXml);
        Conn.SetLog(UserName + System.DateTime.Now.ToString("yyyy-MM-dd") + "入库", System.DateTime.Now.ToString() + ":" + StrXml);
        try
        {
            PassWord = Conn.MD5Base64(PassWord);
            DataTable dt = strsql.V6_Login(UserName.Trim(), PassWord.Trim());
            if (dt.Rows.Count > 0)
            {
                //return StrSql.XmlStr(StrXml);
                return DataSetToXml(strsql.HIS_ORDERS_SAVE_Xsdyrmyy(int.Parse(dt.Rows[0]["P_LSM"].ToString()), StrSql.XmlStr_Xsdyrmyy(StrXml)));
            }
            else
            {
                return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>用户名密码错误</RETMSG></MESSAGE></GRIDDATA>";
            }
        }
        catch
        {
            return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>数据格式错误，请联系管理员</RETMSG></MESSAGE></GRIDDATA>";
        }
    }
    [WebMethod]
    public String GetOrderByCustom(String UserName, String PassWord,String TypeId, String ProId,String AddressId)
    {
        try
        {
            Conn.SetLog(UserName + System.DateTime.Now.ToString("yyyy-MM-dd"), System.DateTime.Now.ToString() + ":" + "密码:" + PassWord + "," + "类型:" + TypeId + ",供应商" + ProId + ",地址" + AddressId);
            PassWord = Conn.MD5Base64(PassWord);
            DataTable dt = strsql.V6_Login(UserName.Trim(), PassWord.Trim());
            if (dt.Rows.Count > 0)
            {
              return  TXml(strsql.HIS_QN_ORDERRATION(int.Parse(dt.Rows[0]["P_LSM"].ToString()), TypeId, AddressId, ProId));
            }
            else
            {
                return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>用户名密码错误</RETMSG></MESSAGE></GRIDDATA>";
            }
        }
        catch
        {
            return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>数据格式错误，请联系管理员</RETMSG></MESSAGE></GRIDDATA>";
        }
    }
    [WebMethod]
    public String GetOrderByCustomLa(String UserName, String PassWord, String InvoiceID)
    {
        try
        {
            Conn.SetLog(UserName + System.DateTime.Now.ToString("yyyy-MM-dd"), System.DateTime.Now.ToString() + ":" + "密码:" + PassWord + "," + "发票号:" + InvoiceID);
            PassWord = Conn.MD5Base64(PassWord);
            DataTable dt = strsql.V6_Login(UserName.Trim(), PassWord.Trim());
            if (dt.Rows.Count > 0)
            {
                return TXml(strsql.HIS_QN_ORDERRATION_LA(int.Parse(dt.Rows[0]["P_LSM"].ToString()), InvoiceID));
            }
            else
            {
                return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>用户名密码错误</RETMSG></MESSAGE></GRIDDATA>";
            }
        }
        catch
        {
            return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>数据格式错误，请联系管理员</RETMSG></MESSAGE></GRIDDATA>";
        }
    }
    [WebMethod]
    public String GetOrderByInvoiceIDXsdyrmyy(String UserName, String PassWord, String InvoiceID , String ProId)
    {
        try
        {
            Conn.SetLog(UserName + System.DateTime.Now.ToString("yyyy-MM-dd"), System.DateTime.Now.ToString() + ":" + "密码:" + PassWord + "," + ",供应商" + ProId +",发票号:" + InvoiceID );
            PassWord = Conn.MD5Base64(PassWord);
            DataTable dt = strsql.V6_Login(UserName.Trim(), PassWord.Trim());
            DataTable dtResult =new DataTable();
            string[] InvoiceIDList = InvoiceID.Split(',').Distinct().ToArray();
            if (dt.Rows.Count > 0)
            {
                foreach (var Invoice in InvoiceIDList)
                {
                    DataTable dtTemp = strsql.HIS_QN_ORDERRATION_Xsdyrmyy(int.Parse(dt.Rows[0]["P_LSM"].ToString()), Invoice, ProId);
                    if (dtTemp.Rows.Count > 0)
                    {
                        // 如果第一次有数据，克隆结构
                        if (dtResult == null)
                        {
                            // 克隆 dtTemp 的结构（不复制数据）
                            dtResult = dtTemp.Clone();
                        }
                        else
                        {
                            // 确保dtResult中已有所有需要的列
                            foreach (DataColumn column in dtTemp.Columns)
                            {
                                if (!dtResult.Columns.Contains(column.ColumnName))
                                {
                                    dtResult.Columns.Add(new DataColumn(column.ColumnName, column.DataType));
                                }
                            }
                        }
                        // 导入行数据
                        foreach (DataRow row in dtTemp.Rows)
                        {
                            dtResult.ImportRow(row);
                        }
                    }
                   
                }
                DataView dv = dtResult.DefaultView;
                DataTable distinctTable = dv.ToTable(true);
                return TXml(distinctTable);
            }
            else
            {
                return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>用户名密码错误</RETMSG></MESSAGE></GRIDDATA>";
            }
        }
        catch
        {
            return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>数据格式错误，请联系管理员</RETMSG></MESSAGE></GRIDDATA>";
        }
    }
    [WebMethod]
    public String SetOrders(String UserName, String PassWord, String orderXML)
    {
        try
        {
            //if (UserName == "H33010900689")
            Conn.SetLog(UserName + System.DateTime.Now.ToString("yyyy-MM-dd") + "入库完成", System.DateTime.Now.ToString() + ":" + orderXML);
            PassWord = Conn.MD5Base64(PassWord);
            DataTable dt = strsql.V6_Login(UserName.Trim(), PassWord.Trim());
            if (dt.Rows.Count > 0)
            {
                DataTable dts = Conn.CXmlToDatatTable(orderXML, 0);
                if (dts.Rows.Count > 0)
                {
                    XmlWriterSettings settings = new XmlWriterSettings();
                    settings.Encoding = Encoding.GetEncoding("gb2312");
                    settings.OmitXmlDeclaration = true;
                    StringBuilder sb = new StringBuilder();
                    XmlWriter xw = XmlWriter.Create(sb, settings);
                    xw.WriteStartDocument();
                    xw.WriteStartElement("GRIDDATA");
                    for (int i = 0; i < dts.Rows.Count; i++)
                    {
                        xw.WriteStartElement("ITEM");
                        xw.WriteAttributeString("ORDERID", dts.Rows[i]["ORDERID"].ToString());
                        xw.WriteAttributeString("RECVAMOUNT", dts.Rows[i]["RECVAMOUNT"].ToString());
                        xw.WriteEndElement();
                    }
                    xw.Flush();
                    xw.Close();
                    String Xml = Conn.XmlHeader + sb.ToString();
		Conn.SetLog(UserName + System.DateTime.Now.ToString("yyyy-MM-dd") + "测试XML", System.DateTime.Now.ToString() + ":" + Xml);
                    DataTable returndt = strsql.HIS_REV_TBR_ORDERRATION(int.Parse(dt.Rows[0]["P_LSM"].ToString()), Xml);
                    return BtnToXml(returndt.Rows[0][0].ToString(), returndt.Rows[0][1].ToString());
                }
                return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>暂无数据</RETMSG></MESSAGE></GRIDDATA>";
            }
            else
            {
                return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>用户名密码错误</RETMSG></MESSAGE></GRIDDATA>";
            }
        }
        catch
        {
            return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>数据格式错误，请联系管理员</RETMSG></MESSAGE></GRIDDATA>";
        }

    }
    public String BtnToXml(String RET,String RETMSG)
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
        xw.WriteString(RET);
        xw.WriteEndElement();
        xw.Flush();
        xw.WriteStartElement("RETMSG");
        xw.WriteString(RETMSG);
        xw.WriteEndElement();
        xw.Flush();
        xw.Flush();
        xw.Flush();
        xw.Close();
        return sb.ToString();
    }
    public String DataSetToXml(DataSet ds)
    {
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        DataTable dt = ds.Tables[0];
        DataTable dts = ds.Tables[1];
        if (dt.Rows.Count > 0)
        {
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
        }
        if (dts.Rows.Count > 0)
        {
            for (int i = 0; i < dts.Rows.Count; i++)
            {
                xw.WriteStartElement("DATA");
                for (int j = 0; j < dts.Columns.Count; j++)
                {
                    xw.WriteStartElement(dts.Columns[j].ColumnName);
                    xw.WriteString(dts.Rows[i][dts.Columns[j].ColumnName].ToString());
                    xw.WriteEndElement();
                    xw.Flush();
                }
                xw.WriteEndElement();
                xw.Flush();
            }
        }
        xw.Close();
        String tXml1 = Conn.XmlHeader + sb.ToString();
        return tXml1;
    }
    //return "<GRIDDATA><MESSAGE><RET>0</RET><RETMSG>暂无数据</RETMSG></MESSAGE></GRIDDATA>";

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
            xw.WriteString("成功");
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
