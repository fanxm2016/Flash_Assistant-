using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using ZhongBaoTech.UDQQuery;

public partial class GoodsInfo_OrderReturn : System.Web.UI.Page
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
        DataTable dt = gInfo.QN_JKORDERRETURN();
        MyGridView.DataSource = dt.DefaultView;
        MyGridView.DataBind();
    }

    protected void btn_Ok_Command(object sender, CommandEventArgs e)
    {
        int OrderId = Convert.ToInt32(e.CommandArgument.ToString());
        //String Mysql = "BTN_JKORDERRETURNSET " + UdqPub.P_lsm + "," + OrderId + "," + 1;
        //txt_Message.Text = Mysql;
        //return;
        gInfo.BTN_ORDERHISGOODSINFO(Hid, OrderId.ToString(), 1);
        ViewData();
    }

    protected void btn_No_Command(object sender, CommandEventArgs e)
    {
        int OrderId = Convert.ToInt32(e.CommandArgument.ToString());
        //String Mysql = "BTN_JKORDERRETURNSET " + UdqPub.P_lsm + "," + OrderId + "," + 2;
        //txt_Message.Text = Mysql;
        //return;
        gInfo.BTN_ORDERHISGOODSINFO(Hid, OrderId.ToString(), 2);
        ViewData();
    }

    protected void GridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // 获取“供应商”和“HIS供应商”的值
            string providerName = DataBinder.Eval(e.Row.DataItem, "PROVIDERNAME").ToString();
            string hisProviderName = DataBinder.Eval(e.Row.DataItem, "HISPROVIDERNAME").ToString();

            // 比较两个值
            if (!hisProviderName.Equals(providerName))
            {
                // 设置对应单元格的背景色为红色
                e.Row.Cells[10].BackColor = System.Drawing.Color.Red; // “供应商”列
                e.Row.Cells[11].BackColor = System.Drawing.Color.Red; // “HIS供应商”列
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList Myddl = (DropDownList)e.Row.FindControl("ddl_HisProvider");
            String HisProviderId = ((HiddenField)e.Row.FindControl("Hid_HisProvider")).Value;
            System.Diagnostics.Debug.WriteLine("Hid_HisProvider 找不到！" + HisProviderId);
            QN_BDO_CORPRATION_PRIVER(Myddl);
            Myddl.SelectedValue = HisProviderId;
        }
    }
    protected void ddl_HisProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList t = (DropDownList)sender;
        GridViewRow drv = (GridViewRow)t.NamingContainer;
        int rowIndex = drv.RowIndex;
        String orderId = ((HiddenField)MyGridView.Rows[drv.RowIndex].FindControl("Hid_OrderId")).Value;
        String ProId = ((DropDownList)MyGridView.Rows[drv.RowIndex].FindControl("ddl_HisProvider")).SelectedValue;
        //String orderAmount = ((TextBox)MyGridView.Rows[drv.RowIndex].FindControl("txt_Amount")).Text.Trim();
        XmlWriterSettings settings = new XmlWriterSettings();
        settings.Encoding = Encoding.GetEncoding("gb2312");
        settings.OmitXmlDeclaration = true;
        StringBuilder sb = new StringBuilder();
        XmlWriter xw = XmlWriter.Create(sb, settings);
        xw.WriteStartDocument();
        xw.WriteStartElement("GRIDDATA");
        xw.WriteStartElement("ITEM");
        xw.WriteAttributeString("ORDERID", orderId);
        xw.WriteAttributeString("HISPROVIDER", ProId);
        //xw.WriteAttributeString("ORDERAMOUNT", orderAmount);
        xw.WriteEndElement();
        xw.Flush();
        xw.Close();
        String Xml = Conn.XmlHeader + sb.ToString();
        //String Mysql = "BTN_EDITORDER " + UdqPub.P_lsm + "," + 1;
        //Mysql += "," + PubFunc.QuotedStr(Xml);
        //Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        //txt_test.Text = Mysql;
        //return;
        gInfo.BTN_EDITORDER(this, 5, Xml);
        ViewData();
    }

    public void QN_BDO_CORPRATION_PRIVER(DropDownList ddl_priver)
    {
        DataTable dt = gInfo.QN_CORPCORPINFO_WEB("", "");
        ddl_priver.DataSource = dt.DefaultView;
        ddl_priver.DataTextField = "CORPNAME";
        ddl_priver.DataValueField = "CORPID";
        ddl_priver.DataBind();
        ddl_priver.Items.Insert(0, new ListItem(" ", ""));
    }
}