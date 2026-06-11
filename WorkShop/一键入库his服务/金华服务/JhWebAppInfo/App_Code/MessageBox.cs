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
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Collections;
using System.IO;

/// <summary>
///MessageBox 的摘要说明
/// </summary>
public class MessageBox
{
    public static void Show(System.Web.UI.Control control, string msg)
    {
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(control, control.GetType(), "ajax", "alert('" + msg.ToString() + "')",true);
    }
    public static void Show(System.Web.UI.Page page, string msg)
    {
        page.RegisterStartupScript("message", "<script language='javascript' defer>alert('" + msg.ToString() + "');</script>");
    }
    public static void ShowAndRedirect(System.Web.UI.Page page, string msg, string url)
    {
        StringBuilder Builder = new StringBuilder();
        Builder.Append("<script language='javascript' defer>");
        Builder.AppendFormat("alert('{0}');", msg);
        Builder.AppendFormat("top.location.href='{0}'", url);
        Builder.Append("</script>");
        page.RegisterStartupScript("message", Builder.ToString());
    }
    public static void ShowAndRedirect(System.Web.UI.Page page, string url)
    {
        StringBuilder Builder = new StringBuilder();
        Builder.Append("<script language='javascript' defer>");
        //Builder.AppendFormat("alert('{0}');", msg);
        Builder.AppendFormat("parent.mainFrame.location.href='{0}'", url);
        Builder.Append("</script>");
        page.RegisterStartupScript("message", Builder.ToString());
    }
    public static void ShowAndRedirect(System.Web.UI.Control control, string url)
    {
        StringBuilder Builder = new StringBuilder();
        Builder.Append("<script language='javascript' defer>");
        //Builder.AppendFormat("alert('{0}');", msg);
        Builder.AppendFormat("parent.mainFrame.location.href='{0}'", url);
        Builder.Append("</script>");
        System.Web.UI.ScriptManager.RegisterClientScriptBlock(control, control.GetType(), "ajax", Builder.ToString(),true);
    }
    public static void ShowAndRedirectoutLogin(System.Web.UI.Page page, string url)
    {
        StringBuilder Builder = new StringBuilder();
        Builder.Append("<script language='javascript' defer>");
        //Builder.AppendFormat("alert('{0}');", msg);
        Builder.AppendFormat("parent.window.location.href='{0}'", url);
        Builder.Append("</script>");
        page.RegisterStartupScript("message", Builder.ToString());
    }
    public static string MD5Base64(string pwd)
    {
        char[] chars = pwd.ToCharArray();
        int count = chars.Length;
        byte[] bytes = new byte[count];
        for (int i = 0; i < count; i++)
        {
            bytes[i] = (byte)chars[i];
        }
        MD5 md5 = new MD5CryptoServiceProvider();
        md5.ComputeHash(bytes);
        return Convert.ToBase64String(md5.Hash);
    }
    public static String GetTitleScript(System.Web.UI.Page Page, String path)
    {
        return ("TitleUrl('" + Page.ResolveUrl(path) + "')");
        //return "parent.frames['mainFrame'].window.location.href='" + this.Page.ResolveUrl(path) + "'";
    }
}
