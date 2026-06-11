using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using ZhongBaoEbusiness;

public partial class GoodsInfo_OrderList : System.Web.UI.Page
{
    private goodsInfo gInfo = new goodsInfo();
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            MyGridView.Columns[9].Visible = false;
            txt_sdate.Value = System.DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd");
            txt_edate.Value = System.DateTime.Now.ToString("yyyy-MM-dd");
            ddl_viewdate();
        }
    }
    public void ddl_viewdate()
    {
        DataTable dt = gInfo.QN_CORPADDRESS();
        if (dt.Rows.Count > 0)
        {
            ddl_address.DataSource = dt.DefaultView;
            ddl_address.DataTextField = "ADDRESSNAME";
            ddl_address.DataValueField = "ADDRESSID";
            ddl_address.DataBind();
            ddl_address.Items.Insert(0, new ListItem("所有地址", ""));
        }
    }
    public void ViewData()
    {
        PageInfo pageInfo = new PageInfo(pagebar.PageIndex, pagebar.PageSize);
        String par = txt_sdate.Value + "," + txt_edate.Value + "," + ddl_address.SelectedValue;
        //String Mysql = "QN_CORPORDERLIST " + UdqPub.P_lsm;
        //Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(PageInfo.GetPageInfo(String.Empty, pageInfo));
        //txt_edate.Value = Mysql;
        DataTable dt = gInfo.QN_CORPORDERINFO(par, PageInfo.GetPageInfo(String.Empty, pageInfo));
        if (dt.Rows.Count > 0)
        {
            pageInfo.SourceCount = Convert.ToInt32(dt.Rows[0]["totalcount"]);
        }
        MyGridView.DataSource = dt.DefaultView;
        Label lbl = Master.FindControl("L_UserName") as Label;
        if (lbl != null)
        {
            string userName = lbl.Text; // 获取用户名 SYXXXXGD-20250520-2429
            if (userName.Contains("平湖市第一人民医院")) // 如果是平湖市第一人民医院显示采购员列
            {
                MyGridView.Columns[9].Visible = true;
            }
        }
        MyGridView.DataBind();

        pagebar.SetNowPage(pageInfo.PageIndex, pageInfo.PageSize, pageInfo.SourceCount);
    }

    protected void pagebar_PageClick(object sender, EventArgs e)
    {
        ViewData();
    }
}