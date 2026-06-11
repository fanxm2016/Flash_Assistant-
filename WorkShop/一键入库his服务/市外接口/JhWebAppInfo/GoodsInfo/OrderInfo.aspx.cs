using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using ZhongBaoEbusiness;
using ZhongBaoTech.PublicBLL;
using ZhongBaoTech.UDQQuery;

public partial class GoodsInfo_OrderInfo : System.Web.UI.Page
{
    private goodsInfo gInfo = new goodsInfo();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //txt_sdate.Value = System.DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
            //txt_edate.Value = System.DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            QN_BDO_CORPRATION_PRIVER(ddl_address);
        }
    }
    //public void ddl_viewdate()
    //{
    //    DataTable dt = gInfo.QN_CORPADDRESS();
    //    if(dt.Rows.Count>0)
    //    {
    //        ddl_address.DataSource = dt.DefaultView;
    //        ddl_address.DataTextField = "ADDRESSNAME";
    //        ddl_address.DataValueField = "ADDRESSID";
    //        ddl_address.DataBind();
    //        ddl_address.Items.Insert(0, new ListItem("所有地址", ""));
    //    }
    //}
    public void QN_BDO_CORPRATION_PRIVER(DropDownList ddl_priver)
    {
        DataTable dt = gInfo.QN_BDO_CORPRATION_PRIVER();
        ddl_priver.DataSource = dt.DefaultView;
        ddl_priver.DataTextField = "companyNamePs";
        ddl_priver.DataValueField = "companyIdPs";
        ddl_priver.DataBind();
    }
    public void ViewData()
    {
        PageInfo pageInfo = new PageInfo(pagebar.PageIndex, pagebar.PageSize);
        String par = ddl_address.SelectedValue;
        //String Mysql = "QN_CORPORDERLIST " + UdqPub.P_lsm;
        //Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(PageInfo.GetPageInfo(String.Empty, pageInfo));
        //txt_edate.Value = Mysql;
        DataTable dt = gInfo.QN_CORPORDERLIST(par, PageInfo.GetPageInfo(String.Empty, pageInfo));
        if (dt.Rows.Count > 0)
        {
            pageInfo.SourceCount = Convert.ToInt32(dt.Rows[0]["totalcount"]);
        }
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
        pagebar.SetNowPage(pageInfo.PageIndex, pageInfo.PageSize, pageInfo.SourceCount);
    }
    //public void DataView(String OrderNo,GridView gv)
    //{
    //    DataTable dt = gInfo.QN_CORPORDERDETAILLIST(OrderNo);
    //    gv.DataSource = dt.DefaultView;
    //    gv.DataBind();
    //}
    protected void pagebar_PageClick(object sender, EventArgs e)
    {
        ViewData();
    }

    protected void MyGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //GridView MyView = (GridView)e.Row.FindControl("GridView1");
            //String OrderNo = MyGridView.DataKeys[e.Row.RowIndex].Value.ToString();
            //if (OrderNo != null && OrderNo != String.Empty)
            //{
            //    DataView(OrderNo,MyView);
            //}
        }
    }

    //protected void btnok_Command(object sender, CommandEventArgs e)
    //{
    //    String OrderNo = e.CommandArgument.ToString();
    //    String AddressId = e.CommandName.ToString();
    //    Response.Redirect("~/GoodsInfo/OrderInfoView.aspx?OrderNo='" + OrderNo + "'&AddressId='" + AddressId + "'");
    //}
}