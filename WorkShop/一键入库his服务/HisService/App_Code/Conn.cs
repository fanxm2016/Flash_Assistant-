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
using System.IO;
using System.Xml;
using System.Security.Cryptography;

/// <summary>
///Conn 的摘要说明
/// </summary>
public class Conn
{
    public static String XmlHeader = "<?xml version=\"1.0\" encoding=\"gb2312\" ?>";
    public static String XmlHeader1 = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>";
    public static String connection = ConfigurationManager.ConnectionStrings["Database"].ToString();
    public static string MD5Base64(string pwd)
    {
        char[] array = pwd.ToCharArray();
        int num = array.Length;
        byte[] array2 = new byte[num];
        for (int i = 0; i < num; i++)
        {
            array2[i] = (byte)array[i];
        }
        MD5 md = new MD5CryptoServiceProvider();
        md.ComputeHash(array2);
        return Convert.ToBase64String(md.Hash);
    }
    public static DataSet CXmlToDataSet(string xmlStr)
    {
        if (!string.IsNullOrEmpty(xmlStr))
        {
            StringReader StrStream = null;
            XmlTextReader Xmlrdr = null;
            try
            {
                DataSet ds = new DataSet();
                //读取字符串中的信息  
                StrStream = new StringReader(xmlStr);
                //获取StrStream中的数据  
                Xmlrdr = new XmlTextReader(StrStream);
                //ds获取Xmlrdr中的数据                  
                ds.ReadXml(Xmlrdr);
                return ds;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                //释放资源  
                if (Xmlrdr != null)
                {
                    Xmlrdr.Close();
                    StrStream.Close();
                    StrStream.Dispose();
                }
            }
        }
        else
        {
            return null;
        }
    }
    public static DataTable CXmlToDatatTable(string xmlStr, int tableIndex)
    {
        return CXmlToDataSet(xmlStr).Tables[tableIndex];
    }
    public static String DoSql(String Mysql)
    {
        int Nret = 0;
        String Message = "";
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        if (dt.Rows.Count > 0)
        {
            Nret = Convert.ToInt32(dt.Rows[0][0]);
            Message = dt.Rows[0][1].ToString();
        }
        return Message;
    }
    public static void SetLog(String Name, String logcontent)
    {
        string path = "~/Log/" + Name + ".txt";
        if (!Path.IsPathRooted(path))
        {
            path = HttpContext.Current.Server.MapPath(path);
        }
        try
        {
            //判断文件是否存在，没有则创建。
            if (!System.IO.File.Exists(path))
            {
                FileStream stream = System.IO.File.Create(path);
                stream.Close();
                stream.Dispose();
            }
            using (StreamWriter writer = new StreamWriter(path, true))
            {
                writer.WriteLine(logcontent);
            }
        }
        catch
        {

        }
    }

}
