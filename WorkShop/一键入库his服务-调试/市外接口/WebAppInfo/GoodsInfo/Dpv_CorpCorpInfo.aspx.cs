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

public partial class GoodsInfo_Dpv_CorpCorpInfo : System.Web.UI.Page
{
    private goodsInfo gInfo = new goodsInfo();
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {

        }
    }
    public void ViewData()
    {
        PageInfo pageInfo = new PageInfo(pagebar.PageIndex, pagebar.PageSize);
        String par = txt_CorpName.Text.Trim();
        //+"," + txt_username.Text.Trim();
        DataTable dt = gInfo.QN_CORPCORPINFO_WEB(par, PageInfo.GetPageInfo(String.Empty, pageInfo));
        if (dt.Rows.Count > 0)
        {
            pageInfo.SourceCount = Convert.ToInt32(dt.Rows[0]["totalcount"]);
        }
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
        pagebar.SetNowPage(pageInfo.PageIndex, pageInfo.PageSize, pageInfo.SourceCount);
    }
    protected void btnedit_Command(object sender, CommandEventArgs e)
    {
        int index = int.Parse(e.CommandArgument.ToString());
        String CorpId = ((HiddenField)MyGridView.Rows[index].FindControl("Hid_datakey")).Value;
        String CorpCode = ((TextBox)MyGridView.Rows[index].FindControl("txt_corpcode")).Text;
        String typeid = ((DropDownList)MyGridView.Rows[index].FindControl("ddl_type")).SelectedValue;
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        xw.WriteStartElement("ITEM");
        xw.WriteAttributeString("RELATIONCORP", CorpId);
        xw.WriteAttributeString("CORPCODE", CorpCode);//TYPEID
        xw.WriteAttributeString("TYPEID", typeid);
        xw.WriteEndElement();
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        gInfo.BTN_HISCORPINFOEDIT(btnselect, Xml);
        ViewData();
    }

    protected void pagebar_PageClick(object sender, EventArgs e)
    {
        ViewData();
    }

    protected void MyGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList Myddl = (DropDownList)e.Row.FindControl("ddl_type");
            String Hid_type = ((HiddenField)e.Row.FindControl("Hid_type")).Value;
            Myddl.SelectedValue = Hid_type;
        }
    }
}