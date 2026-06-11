using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace InterFace
{
    public class Conn
    {
        public static string XmlHeader = "<?xml version=\"1.0\" encoding=\"gb2312\" ?>";
        public static string connection = ConfigurationManager.ConnectionStrings["Database"].ToString();
        public static string HttpUrlToken = ConfigurationManager.AppSettings["UrlToken"].ToString();
        public static string HttpUrlNew = ConfigurationManager.AppSettings["UrlNew"].ToString();
        public static string QuotedStr(string str)
        {
            return "'" + str + "'";
        }
        public static DataSet CXmlToDataSet(string xmlStr)
        {
            bool flag = !string.IsNullOrEmpty(xmlStr);
            if (flag)
            {
                StringReader StrStream = null;
                XmlTextReader Xmlrdr = null;
                try
                {
                    DataSet ds = new DataSet();
                    StrStream = new StringReader(xmlStr);
                    Xmlrdr = new XmlTextReader(StrStream);
                    ds.ReadXml(Xmlrdr);
                    return ds;
                }
                catch (Exception e)
                {
                    throw e;
                }
                finally
                {
                    bool flag2 = Xmlrdr != null;
                    if (flag2)
                    {
                        Xmlrdr.Close();
                        StrStream.Close();
                        StrStream.Dispose();
                    }
                }
            }
            return null;
        }
        public static DataTable CXmlToDatatTable(string xmlStr, int tableIndex)
        {
            return Conn.CXmlToDataSet(xmlStr).Tables[tableIndex];
        }
        public static void SetLog(string Name, string logcontent)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "/log/" + Name + ".txt";
            try
            {
                bool flag = !File.Exists(path);
                if (flag)
                {
                    FileStream stream = File.Create(path);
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
}
