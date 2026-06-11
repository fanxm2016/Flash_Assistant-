using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class GoodsInfo_OrderReturnCheck : System.Web.UI.Page
{
    private goodsInfo ginfo = new goodsInfo();
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            ViewData();
        }
    }
    public void ViewData()
    {
        DataTable dt = ginfo.QN_TBR_ORDERS_CHECK();
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
    }

    protected void btnedit_Command(object sender, CommandEventArgs e)
    {
        String orderNo = e.CommandArgument.ToString();
        ginfo.BTN_TBR_ORDERS_CHECK(Hid, orderNo);
        ViewData();
    }
}