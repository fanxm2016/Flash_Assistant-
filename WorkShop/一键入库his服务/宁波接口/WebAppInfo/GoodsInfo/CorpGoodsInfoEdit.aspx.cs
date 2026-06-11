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

public partial class GoodsInfo_CorpGoodsInfoEdit : System.Web.UI.Page
{
    private goodsInfo gInfo = new goodsInfo();
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    public void ViewData()
    {
        PageInfo pageInfo = new PageInfo(pagebar.PageIndex, pagebar.PageSize);
        String par = txt_goodsName.Text.Trim();
        //+"," + txt_username.Text.Trim();
        DataTable dt = gInfo.QN_CORPGOODSINFO(par, PageInfo.GetPageInfo(String.Empty, pageInfo));
        if (dt.Rows.Count > 0)
        {
            pageInfo.SourceCount = Convert.ToInt32(dt.Rows[0]["totalcount"]);
        }
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
        pagebar.SetNowPage(pageInfo.PageIndex, pageInfo.PageSize, pageInfo.SourceCount);
    }
    protected void btndelete_Command(object sender, CommandEventArgs e)
    {
        int index = int.Parse(e.CommandArgument.ToString());
        String goodsid = ((HiddenField)MyGridView.Rows[index].FindControl("Hid_datakey")).Value;
        String GoodsCode = ((TextBox)MyGridView.Rows[index].FindControl("txt_Corpgoodsid")).Text;
        String ProId = ((TextBox)MyGridView.Rows[index].FindControl("txt_CorpProgoodsid")).Text;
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
        xw.WriteAttributeString("GOODSCODE", GoodsCode);
        xw.WriteAttributeString("PROID", ProId);
        xw.WriteAttributeString("RATIO", Ratio);
        xw.WriteEndElement();
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        gInfo.BTN_CORPGOODS_INFO_SAVE(btnselect, 3, Xml);
        ViewData();
    }

    protected void btnedit_Command(object sender, CommandEventArgs e)
    {
        int index = int.Parse(e.CommandArgument.ToString());
        String goodsid = ((HiddenField)MyGridView.Rows[index].FindControl("Hid_datakey")).Value;
        String GoodsCode = ((TextBox)MyGridView.Rows[index].FindControl("txt_Corpgoodsid")).Text;
        String ProId = ((TextBox)MyGridView.Rows[index].FindControl("txt_CorpProgoodsid")).Text;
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
        xw.WriteAttributeString("GOODSCODE", GoodsCode);
        xw.WriteAttributeString("PROID", ProId);
        xw.WriteAttributeString("RATIO", Ratio);
        xw.WriteEndElement();
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        gInfo.BTN_CORPGOODS_INFO_SAVE(btnselect, 2, Xml);
        ViewData();
    }

    protected void pagebar_PageClick(object sender, EventArgs e)
    {
        ViewData();
    }
}