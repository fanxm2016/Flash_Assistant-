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

public partial class GoodsInfo_OrderInfoView : System.Web.UI.Page
{
    private goodsInfo gInfo = new goodsInfo();
    protected void Page_Load(object sender, EventArgs e)
    {
        btnOk.Attributes.Add("OnClientClick", "javascript:return confirm('确定收货吗？')");
        if (!IsPostBack)
        {
            if (Request.QueryString["OrderNo"] != null && Request.QueryString["AddressId"] != null)
            {
                Hid_OrderNo.Value = Request.QueryString["OrderNo"].ToString();
                Hid_Provider.Value = Request.QueryString["Provider"].ToString();
                //L_Address.Text = gInfo.QN_SEENAME(2, Hid_AddressId.Value);
                L_CorpName.Text = gInfo.QN_SEENAME(1, Hid_Provider.Value);
                ViewData();
            }
        }
    }
    public void ViewData()
    {
        DataTable dt = gInfo.QN_CORPORDERDETAILLIST(Hid_OrderNo.Value, Hid_Provider.Value);
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
    }
    protected void btnOk_Click(object sender, EventArgs e)
    {
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        for (int i = 0; i < MyGridView.Rows.Count; i++)
        {
            if (((CheckBox)MyGridView.Rows[i].FindControl("chk")).Checked)
            {
                String Orderid = ((HiddenField)MyGridView.Rows[i].FindControl("Hid_OrderId")).Value.Trim();
                String Amount = ((TextBox)MyGridView.Rows[i].FindControl("txt_num")).Text.Trim();
                xw.WriteStartElement("ITEM");
                xw.WriteAttributeString("ORDERID", Orderid);
                xw.WriteAttributeString("WAREHOUSECOUNT", Amount);
                xw.WriteEndElement();
            }
        }
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        //String Mysql = "BTN_ORDER_RETURN_SAVE " + UdqPub.P_lsm;
        //Mysql += "," + PubFunc.QuotedStr(Xml);
        //Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        //txt_test.Text = Mysql;
        //return;
        gInfo.BTN_ORDER_RETURN_SAVE(btnOk,Xml);
        ViewData();
    }

    protected void checkall_CheckedChanged(object sender, EventArgs e)
    {
        Double J = 0;
        for (int i = 0; i < MyGridView.Rows.Count; i++)
        {
            CheckBox cbox = (CheckBox)MyGridView.Rows[i].FindControl("chk");
            if (((CheckBox)MyGridView.HeaderRow.FindControl("checkall")).Checked == true)
            {
                cbox.Checked = true;
                Double Price = Convert.ToDouble(((HiddenField)MyGridView.Rows[i].FindControl("hid_price")).Value);
                int amount = Convert.ToInt32(((TextBox)MyGridView.Rows[i].FindControl("txt_num")).Text);
                J = J + (amount * Price);
            }
            else
            {
                cbox.Checked = false;
                J = 0;
            }
        }
        L_MessAge.Text = J.ToString();
    }

    protected void chk_CheckedChanged(object sender, EventArgs e)
    {
        Double J = 0;
        for (int i = 0; i < MyGridView.Rows.Count; i++)
        {
            CheckBox ck = (CheckBox)MyGridView.Rows[i].FindControl("chk");
            if (ck.Checked == true)
            {
                Double Price = Convert.ToDouble(((HiddenField)MyGridView.Rows[i].FindControl("hid_price")).Value);
                int amount = Convert.ToInt32(((TextBox)MyGridView.Rows[i].FindControl("txt_num")).Text);
                J = J + (amount * Price);
            }
        }
        L_MessAge.Text =  J.ToString();
    }

    protected void btnNO_Click(object sender, EventArgs e)
    {
        //BTN_ORDER_RETURN_DELETE
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        for (int i = 0; i < MyGridView.Rows.Count; i++)
        {
            if (((CheckBox)MyGridView.Rows[i].FindControl("chk")).Checked)
            {
                String Orderid = ((HiddenField)MyGridView.Rows[i].FindControl("Hid_OrderId")).Value.Trim();
                String Amount = ((TextBox)MyGridView.Rows[i].FindControl("txt_num")).Text.Trim();
                xw.WriteStartElement("ITEM");
                xw.WriteAttributeString("ORDERID", Orderid);
                xw.WriteAttributeString("WAREHOUSECOUNT", Amount);
                xw.WriteEndElement();
            }
        }
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        //String Mysql = "BTN_ORDER_RETURN_SAVE " + UdqPub.P_lsm;
        //Mysql += "," + PubFunc.QuotedStr(Xml);
        //Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        //txt_test.Text = Mysql;
        //return;
        gInfo.BTN_ORDER_RETURN_DELETE(btnOk, Xml);
        ViewData();
    }
}