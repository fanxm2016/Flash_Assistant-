using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using ZhongBaoTech.PublicBLL;
using ZhongBaoTech.UDQQuery;

public partial class GoodsInfo_OrderGoodsInfo : System.Web.UI.Page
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
        DataTable dt = gInfo.QN_GETHISORDERS();
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
    }

    protected void btnedit_Command(object sender, CommandEventArgs e)
    {
        String ordercode = e.CommandArgument.ToString();
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        xw.WriteStartElement("ITEM");
        xw.WriteAttributeString("ORDERCODE", ordercode);
        xw.WriteEndElement();
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        gInfo.BTN_DELETEHISORDER(L_tt, Xml);
        ViewData();
    }
}