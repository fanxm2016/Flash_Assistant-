using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ZhongBaoTech.UDQQuery;

public partial class GoodsInfo_OrderReturn : System.Web.UI.Page
{
    private goodsInfo gInfo = new goodsInfo();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ViewData();
        }
    }
    public void ViewData()
    {
        DataTable dt = gInfo.QN_JKORDERRETURN();
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
    }

    protected void btn_Ok_Command(object sender, CommandEventArgs e)
    {
        int OrderId = Convert.ToInt32(e.CommandArgument.ToString());
        //String Mysql = "BTN_JKORDERRETURNSET " + UdqPub.P_lsm + "," + OrderId + "," + 1;
        //txt_Message.Text = Mysql;
        //return;
        gInfo.BTN_ORDERHISGOODSINFO(Hid, OrderId.ToString(), 1);
        ViewData();
    }

    protected void btn_No_Command(object sender, CommandEventArgs e)
    {
        int OrderId = Convert.ToInt32(e.CommandArgument.ToString());
        //String Mysql = "BTN_JKORDERRETURNSET " + UdqPub.P_lsm + "," + OrderId + "," + 2;
        //txt_Message.Text = Mysql;
        //return;
        gInfo.BTN_ORDERHISGOODSINFO(Hid, OrderId.ToString(), 2);
        ViewData();
    }
}