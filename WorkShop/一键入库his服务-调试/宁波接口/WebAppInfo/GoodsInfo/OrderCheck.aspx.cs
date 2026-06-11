using PageControl;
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

public partial class GoodsInfo_OrderCheck : System.Web.UI.Page
{
    private goodsInfo gInfo = new goodsInfo();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddl_viewdate();
            ViewData();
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
        }
    }
    public void ViewData()
    {
        PageInfo pageInfo = new PageInfo(pagebar.PageIndex, pagebar.PageSize);
        DataTable dt = gInfo.QN_CORPORDERCECECK(ddl_address.SelectedValue, PageInfo.GetPageInfo(String.Empty, pageInfo));
        //DataTable dt = gInfo.QN_CORPORDERCECECK(ddl_address.SelectedValue + "," + txt_memo.Text.Trim(), "");
        if (dt.Rows.Count > 0)
        {
            //pageInfo.SourceCount = Convert.ToInt32(dt.Rows[0]["totalcount"]);
            L_Text.Text = "品种数：" + dt.Rows[0]["totalcount"].ToString() + "个" + ",总金额:" + dt.Rows[0]["totalmoney"].ToString() + "￥";
        }
        else
        {
            L_Text.Text = "暂无数据";
        }
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
        //pagebar.SetNowPage(pageInfo.PageIndex, pageInfo.PageSize, pageInfo.SourceCount);
    }
    protected void txt_Amount_TextChanged(object sender, EventArgs e)
    {
        TextBox t = (TextBox)sender;
        GridViewRow drv = (GridViewRow)t.NamingContainer;
        int rowIndex = drv.RowIndex;
        String orderId = ((HiddenField)MyGridView.Rows[drv.RowIndex].FindControl("Hid_OrderId")).Value;
        String orderAmount = ((TextBox)MyGridView.Rows[drv.RowIndex].FindControl("txt_Amount")).Text.Trim();
        String Prvoider = ((DropDownList)MyGridView.Rows[drv.RowIndex].FindControl("ddl_Provider")).SelectedValue;
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        xw.WriteStartElement("ITEM");
        xw.WriteAttributeString("ORDERID", orderId);
        xw.WriteAttributeString("ORDERAMOUNT", orderAmount);
        xw.WriteAttributeString("PROVIDER", Prvoider);
        xw.WriteEndElement();
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        gInfo.BTN_EDITORDER(btn_Qr, 1, Xml);
        ViewData();
    }
    //protected void btnOk_Click(object sender, EventArgs e)
    //{
    //    gInfo.BTN_CHECKORDER_SAVEALL(btnOk,int.Parse(ddl_xq.SelectedValue),txt_memo.Text.Trim());
    //    //ViewData();
    //}
    public void QN_BDO_CORPRATION_PRIVER(DropDownList ddl_priver)
    {
        DataTable dt = gInfo.QN_CORPCORPINFO_WEB("", "");
        ddl_priver.DataSource = dt.DefaultView;
        ddl_priver.DataTextField = "CORPNAME";
        ddl_priver.DataValueField = "CORPID";
        ddl_priver.DataBind();
        ddl_priver.Items.Insert(0, new ListItem(" ", ""));
    }
    protected void MyGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList Myddl = (DropDownList)e.Row.FindControl("ddl_Provider");
            String ProviderId = ((HiddenField)e.Row.FindControl("Hid_Provider")).Value;
            QN_BDO_CORPRATION_PRIVER(Myddl);
            Myddl.SelectedValue = ProviderId;
        }
    }

    //protected void pagebar_PageClick(object sender, EventArgs e)
    //{
    //    ViewData();
    //}
    protected void btn_Qr_Click(object sender, EventArgs e)
    {
        String Addressid = ddl_address.SelectedValue;
        //XmlWriterSettings settings = new XmlWriterSettings();
        //settings.Encoding = Encoding.GetEncoding("gb2312");
        //settings.OmitXmlDeclaration = true;
        //StringBuilder sb = new StringBuilder();
        //XmlWriter xw = XmlWriter.Create(sb, settings);
        //xw.WriteStartDocument();
        //xw.WriteStartElement("GRIDDATA");
        //for (int i = 0; i < MyGridView.Rows.Count; i++)
        //{
        //    String Prvoider = ((DropDownList)MyGridView.Rows[i].FindControl("ddl_Provider")).SelectedValue;
        //    String OrderAmount = ((TextBox)MyGridView.Rows[i].FindControl("txt_Amount")).Text.Trim();
        //    String OrderId = ((HiddenField)MyGridView.Rows[i].FindControl("Hid_OrderId")).Value;
        //    xw.WriteStartElement("ITEM");
        //    xw.WriteAttributeString("ORDERID", OrderId);
        //    xw.WriteAttributeString("ORDERAMOUNT", OrderAmount);
        //    xw.WriteAttributeString("PROVIDER", Prvoider);
        //    xw.WriteEndElement();
        //}
        //xw.Flush();
        //xw.Close();
        //String Xml = Conn.XmlHeader + sb.ToString();
        ////String Mysql = "BTN_EDITORDER " + UdqPub.P_lsm + "," + 2;
        ////Mysql += "," + PubFunc.QuotedStr(Xml);
        ////Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        ////txt_test.Text = Mysql;
        ////return;
        String Mysql = "BTN_SETORDERSTATUS " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Addressid);
        Conn.SetLog(UserInfo.Work_no + "QRDD" + System.DateTime.Now.ToString("yyyy-MM-dd"), Mysql);
        gInfo.BTN_SETORDERSTATUS(btn_Qr, Addressid);
        ViewData();
    }

    protected void ddl_address_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewData();
    }

    protected void ddl_Provider_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList t = (DropDownList)sender;
        GridViewRow drv = (GridViewRow)t.NamingContainer;
        int rowIndex = drv.RowIndex;
        String orderId = ((HiddenField)MyGridView.Rows[drv.RowIndex].FindControl("Hid_OrderId")).Value;
        String ProId = ((DropDownList)MyGridView.Rows[drv.RowIndex].FindControl("ddl_Provider")).SelectedValue;
        String orderAmount = ((TextBox)MyGridView.Rows[drv.RowIndex].FindControl("txt_Amount")).Text.Trim();
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        xw.WriteStartElement("ITEM");
        xw.WriteAttributeString("ORDERID", orderId);
        xw.WriteAttributeString("PROVIDER", ProId);
        xw.WriteAttributeString("ORDERAMOUNT", orderAmount);
        xw.WriteEndElement();
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        //String Mysql = "BTN_EDITORDER " + UdqPub.P_lsm + "," + 1;
        //Mysql += "," + PubFunc.QuotedStr(Xml);
        //Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        //txt_test.Text = Mysql;
        //return;
        gInfo.BTN_EDITORDER(btn_Qr, 1, Xml);
        ViewData();
    }

    protected void btnOk_Click(object sender, EventArgs e)
    {
        ViewData();
    }

    protected void pagebar_PageClick(object sender, EventArgs e)
    {
        ViewData();
    }
}