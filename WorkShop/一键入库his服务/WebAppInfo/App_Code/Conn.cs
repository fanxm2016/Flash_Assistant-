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
using ZhongBaoTech.Apps;
using System.Security.Cryptography;
using ZhongBaoTech.UDQQuery;
using System.IO;

/// <summary>
///Conn 的摘要说明
/// </summary>
public class Conn
{
    public static String XmlHeader = "<?xml version=\"1.0\" encoding=\"gb2312\" ?>";
    public static String connection = ConfigurationManager.ConnectionStrings["Database"].ToString();
    public static string MD5Encrypt(string strText)
    {
        MD5 md5 = new MD5CryptoServiceProvider();
        byte[] result = md5.ComputeHash(System.Text.Encoding.Default.GetBytes(strText));
        return System.Text.Encoding.Default.GetString(result);
    }
    public static string GetMD5(string myString)
    {
        MD5 md5 = new MD5CryptoServiceProvider();
        byte[] fromData = System.Text.Encoding.Unicode.GetBytes(myString);
        byte[] targetData = md5.ComputeHash(fromData);
        string byte2String = null;

        for (int i = 0; i < targetData.Length; i++)
        {
            byte2String += targetData[i].ToString("x");
        }

        return byte2String;
    }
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
    public static int GetUserInfo()
    {
        int num = 0;
        if (HttpContext.Current.Session["Person"] != null)
        {
            UserInfo.P_lsm = Convert.ToInt32(HttpContext.Current.Session["Person"]);
            UserInfo.Dept_no = Convert.ToInt32(HttpContext.Current.Session["Dept_no"]);
            UserInfo.Ischoose = Convert.ToInt32(HttpContext.Current.Session["Ischoose"]);
            UserInfo.P_lever = Convert.ToInt32(HttpContext.Current.Session["P_lever"]);
            UserInfo.P_name = HttpContext.Current.Session["UserName"].ToString();
            UserInfo.Work_no = HttpContext.Current.Session["Work_no"].ToString();
            num = 2;
        }
        return num;
    }
    public static bool Login(string Work_no, string PassWord)
    {
        DataTable table;
        PTPrincipal.Logout();
        bool flag = false;
        PassWord = Conn.MD5Encrypt(PassWord);
        flag = PTPrincipal.Login(Work_no, PassWord, out table);
        if (!flag)
        {
            return flag;
        }
        if (table.Rows.Count>0)
        {
            UserInfo.SetUserInfo(table);
            return flag;
        }
        return false;
    }
    public static int DoSql(System.Web.UI.Control control, String Mysql)
    {
        int Nret = 0;
        String Message = "";
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        if (dt.Rows.Count > 0)
        {
            Nret = Convert.ToInt32(dt.Rows[0][0]);
            Message = dt.Rows[0][1].ToString();
        }
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(control, control.GetType(), "ajax", "alert('" + Message + "')", true);
        return Nret;
    }
    public bool v6_UpPass(System.Web.UI.Control control, String oldPassWord, String newPass)
    {
        String Mysql = "v6_UpPass " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(oldPassWord) + "," + PubFunc.QuotedStr(newPass);
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public static void Show(System.Web.UI.Control control, string msg)
    {
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(control, control.GetType(), "ajax", "alert('" + msg.ToString() + "')", true);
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
