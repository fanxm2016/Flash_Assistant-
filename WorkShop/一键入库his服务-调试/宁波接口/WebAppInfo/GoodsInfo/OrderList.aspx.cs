using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ZhongBaoEbusiness;

public partial class GoodsInfo_OrderList : System.Web.UI.Page
{
    private goodsInfo gInfo = new goodsInfo();
    private string _lastOrderNo = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            txt_sdate.Value = System.DateTime.Now.ToString("yyyy-MM-dd");
            txt_edate.Value = System.DateTime.Now.ToString("yyyy-MM-dd");
            ddl_viewdate();
            _lastOrderNo = null;
        }
    }
    public void ddl_viewdate()
    {
        DataTable dt = gInfo.QN_CORPADDRESS();
        DataTable dt2 = gInfo.QN_CORPPRODUCER();
        if (dt.Rows.Count > 0)
        {
            ddl_address.DataSource = dt.DefaultView;
            ddl_producer.DataSource = dt2.DefaultView;
            ddl_address.DataTextField = "ADDRESSNAME";
            ddl_address.DataValueField = "ADDRESSID";
            ddl_producer.DataTextField = "CORPNAME";
            ddl_producer.DataValueField = "PROVIDERID";
            ddl_address.DataBind();
            ddl_producer.DataBind();
            ddl_address.Items.Insert(0, new ListItem("所有地址", ""));
            ddl_producer.Items.Insert(0, new ListItem("所有配送商", ""));
        }
    }
    public void ViewData()
    {
        PageInfo pageInfo = new PageInfo(pagebar.PageIndex, pagebar.PageSize);
        String par = txt_sdate.Value + "," + txt_edate.Value + "," + ddl_address.SelectedValue + "," + tb_goodsName.Text + "," + ddl_producer.SelectedValue;
        //String Mysql = "QN_CORPORDERLIST " + UdqPub.P_lsm;
        //Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(PageInfo.GetPageInfo(String.Empty, pageInfo));
        //txt_edate.Value = Mysql;
        DataTable dt = gInfo.QN_CORPORDERINFO(par, PageInfo.GetPageInfo(String.Empty, pageInfo));
        if (dt.Rows.Count > 0)
        {
            pageInfo.SourceCount = Convert.ToInt32(dt.Rows[0]["totalcount"]);
        }
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
        pagebar.SetNowPage(pageInfo.PageIndex, pageInfo.PageSize, pageInfo.SourceCount);
    }
    protected void pagebar_PageClick(object sender, EventArgs e)
    {
        ViewData();
    }

    protected void MyGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string currentOrderNo = DataBinder.Eval(e.Row.DataItem, "orderno").ToString();

            // 如果 _lastOrderNo 不为空，且与本行序号不同，则给“本行的上方”加一条蓝线
            if (_lastOrderNo != null && currentOrderNo != _lastOrderNo)
            {
                e.Row.Style.Add("border-top", "2px solid RED");
            }

            // 更新 _lastOrderNo
            _lastOrderNo = currentOrderNo;
        }
    }
}