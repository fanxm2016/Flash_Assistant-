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

public partial class PassWord : System.Web.UI.Page
{
    Conn cn = new Conn();
    protected void Page_Load(object sender, EventArgs e)
    {
        this.txtnewpass.Attributes.Add("onkeyup", "javascript:EvalPwd(" + this.txtnewpass.ClientID + ")");
    }

    protected void btnok_Click(object sender, EventArgs e)
    {
        if (txt_yz.Text.Trim() == txtnewpass.Text.Trim())
            cn.v6_UpPass(btnok, Conn.MD5Base64(txtoldpass.Text.Trim()), Conn.MD5Base64(txtnewpass.Text.Trim()));
        else
            Conn.Show(btnok, "两次密码不一致");
    }
}
