using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using System.IO;
using System.Text.RegularExpressions;
using ZhongBaoTech.UDQQuery;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Init(object sender, EventArgs e)
    {
        int I = UdqMainInfo.GetUserInfo(ContentPlaceHolder1);
        if (I != 2 && I != 4)
        {
            MessageBox.ShowAndRedirectoutLogin(this.Page, "../login.aspx?I=" + I);
            //Response.Redirect("~/login.aspx?I=" + I);
            return;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ViewData(Request.ServerVariables["url"].ToString());
            L_UserName.Text = "当前用户：" + UdqPub.P_name;
        }
        div_sy.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/GoodsInfo/CorpGoodsInfo.aspx"));
        //div_sycs.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/GoodsInfo/CorpGoodsInfoEdit.aspx"));
        div_ysj.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/GoodsInfo/OrderCheck.aspx"));
        //div_hzzq.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/GoodsInfo/OrderInfo.aspx"));
        div_wyyx.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/UseInfo/PassWord.aspx"));
        div_ddcx.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/GoodsInfo/OrderList.aspx"));
        div_ddsy.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/GoodsInfo/OrderGoodsInfo.aspx"));
        div_ddfh.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/GoodsInfo/OrderReturn.aspx"));
        div_qydy.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/GoodsInfo/Dpv_CorpCorpInfo.aspx"));
        //div_shqr.Attributes.Add("onclick", MessageBox.GetTitleScript(this.Page, "~/GoodsInfo/OrderReturnCheck.aspx"));
    }
    public void ViewData(String Url)
    {
        String LastUrl = Url.Substring(Url.LastIndexOf("/"), Url.Length - Url.LastIndexOf("/")).Replace("/", "");
        //if (LastUrl == "CorpGoodsInfoEdit.aspx")
        //{
        //    div_sycs.Attributes.Add("class", "OwnerToptitle");
        //}
         if (LastUrl == "CorpGoodsInfo.aspx")
        {
            div_sy.Attributes.Add("class", "OwnerToptitle");
        }
        else if (LastUrl == "OrderCheck.aspx")
        {
            div_ysj.Attributes.Add("class", "OwnerToptitle");
        }
        //else if (LastUrl == "OrderInfo.aspx")
        //{
        //    div_hzzq.Attributes.Add("class", "OwnerToptitle");
        //}
        else if (LastUrl == "PassWord.aspx")
        {
            div_wyyx.Attributes.Add("class", "OwnerToptitle");
        }
        else if (LastUrl == "OrderList.aspx")
        {
            div_ddcx.Attributes.Add("class", "OwnerToptitle");
        }
        else if (LastUrl == "OrderGoodsInfo.aspx")
        {
            div_ddsy.Attributes.Add("class", "OwnerToptitle");
        }
        else if (LastUrl == "OrderReturn.aspx")
        {
            div_ddfh.Attributes.Add("class", "OwnerToptitle");
        }
        else if (LastUrl == "Dpv_CorpCorpInfo.aspx")
        {
            div_qydy.Attributes.Add("class", "OwnerToptitle");
        }
    }
    protected override void Render(HtmlTextWriter writer)
    {
        TextWriter tempWriter = new StringWriter();
        base.Render(new HtmlTextWriter(tempWriter));
        String headStr = GetScript("~/JS/jquery-1.9.1.min.js") + GetScript("~/JS/ComFunction.js") + GetScript("~/laydate/laydate.js");
        headStr = headStr + GetScript("~/JS/nicEdit.js");
        headStr = headStr + GetScript("~/JS/NewWeb.js");
        headStr = headStr + GetScript("~/kindeditor/kindeditor-all.js");
        headStr = headStr + GetScript("~/kindeditor/lang/zh-CN.js");
        headStr = headStr + GetScript("~/kindeditor/plugins/code/prettify.js");
        writer.Write(Regex.Replace(tempWriter.ToString(), "<script>mms.js</script>", headStr, RegexOptions.IgnoreCase));
    }

    protected String GetScript(String path)
    {
        return "<script src='" + this.Page.ResolveUrl(path) + "' language='javascript' type='text/javascript'></script>";
    }

    protected void L_OutLogin_Click(object sender, EventArgs e)
    {
        Session.RemoveAll();
        Response.Redirect("~/login.aspx");
    }
}
