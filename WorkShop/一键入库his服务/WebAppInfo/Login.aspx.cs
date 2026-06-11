using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using ZhongBaoTech.PublicBLL;
using ZhongBaoTech.UDQQuery;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["loginout"] != null)
            {
                Session.RemoveAll();
            }
        }
    }
    protected void btnlogin_Click(object sender, EventArgs e)
    {
        if (String.Compare(Request.Cookies["yzmcode"].Value, txt_yz.Text, true) != 0)
        {
            Response.Write("<script>alert('验证码错误!')</script>");
        }
        else
        {
            //HttpCookie cookie1 = new HttpCookie("WorkNo", txt_Name.Text.Trim());
            //cookie1.Expires = DateTime.Now.AddDays(1);
            //Response.Cookies.Add(cookie1);
            //txt_Name.Text = Conn.GetMD5(txt_pwd.Text);
            if (UserList.Login(txt_Name.Text.Trim(), txt_pwd.Text.Trim()))
            {
                UdqMainInfo.PutUserInfo(btnlogin);
                Response.Redirect("~/GoodsInfo/CorpGoodsInfo.aspx");
            }
            else
            {
                Response.Write("<script>alert('用户名或密码错误，登录失败!')</script>");
            }
        }
    }
}
