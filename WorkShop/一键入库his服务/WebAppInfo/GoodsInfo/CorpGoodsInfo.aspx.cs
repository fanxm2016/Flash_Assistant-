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

public partial class GoodsInfo_CorpGoodsInfo : System.Web.UI.Page
{
    private goodsInfo gInfo = new goodsInfo();
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            if (Request.QueryString["goodsname"] != null && Request.QueryString["goodsname"].ToString() != String.Empty)
            {
                txt_goodsName.Text = Request.QueryString["goodsname"].ToString();
                ViewData(Request.QueryString["goodsname"].ToString());
            }
        }
    }
    public void ViewData(String Par)
    {
        PageInfo pageInfo = new PageInfo(pagebar.PageIndex, pagebar.PageSize);
        DataTable dt = gInfo.QN_CORPGOODSINFO_WEB(Par, PageInfo.GetPageInfo(String.Empty, pageInfo));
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
        ViewData(txt_goodsName.Text.Trim());
    }

    protected void btnedit_Command(object sender, CommandEventArgs e)
    {
        int index = int.Parse(e.CommandArgument.ToString());
        String goodsid = ((HiddenField)MyGridView.Rows[index].FindControl("Hid_datakey")).Value;
        String GoodsCode = ((TextBox)MyGridView.Rows[index].FindControl("txt_Corpgoodsid")).Text;
        String ProId= ((TextBox)MyGridView.Rows[index].FindControl("txt_CorpProgoodsid")).Text;
        String Ratio = ((TextBox)MyGridView.Rows[index].FindControl("txt_Ratio")).Text;
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        xw.WriteStartElement("ITEM");
        xw.WriteAttributeString("GOODSID", goodsid);
        xw.WriteAttributeString("HISGOODSID", GoodsCode);
        xw.WriteAttributeString("HISPROID", ProId);
        xw.WriteAttributeString("RATIO", Ratio);
        xw.WriteEndElement();
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        //String Mysql = "BTN_HISGOODSINFO_WEB " + UdqPub.P_lsm;
        //Mysql += "," + PubFunc.QuotedStr(Xml);
        //Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        //txt_goodsName.Text = Mysql;
        //return;
        gInfo.BTN_HISGOODSINFO_WEB(btnselect, Xml);
        ViewData(txt_goodsName.Text.Trim());
    }

    protected void btndelete_Command(object sender, CommandEventArgs e)
    {
        int index = int.Parse(e.CommandArgument.ToString());
        String goodsid = ((HiddenField)MyGridView.Rows[index].FindControl("Hid_datakey")).Value;
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        xw.WriteStartElement("ITEM");
        xw.WriteAttributeString("GOODSID", goodsid);
        xw.WriteEndElement();
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        gInfo.BTN_HISGOODSINFO_DET(btnselect, Xml);
        ViewData(txt_goodsName.Text.Trim());
    }
}