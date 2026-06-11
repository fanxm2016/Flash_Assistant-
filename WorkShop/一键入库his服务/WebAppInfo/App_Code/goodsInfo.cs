using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using ZhongBaoTech.PublicBLL;
using ZhongBaoTech.UDQQuery;

/// <summary>
/// goodsInfo 的摘要说明
/// </summary>
public class goodsInfo
{
    public DataTable QN_CORPGOODSINFO_WEB(String par, String webpar)
    {
        String Mysql = "QN_CORPGOODSINFO_WEB " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(webpar);
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public bool BTN_HISGOODSINFO_WEB(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_HISGOODSINFO_WEB " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public bool BTN_HISGOODSINFO_DET(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_HISGOODSINFO_DET " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public DataTable QN_CORPCORPINFO_WEB(String par, String webpar)
    {
        String Mysql = "QN_CORPCORPINFO_WEB " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(webpar);
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public bool BTN_HISCORPINFO(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_HISCORPINFO " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }//BTN_HISCORPINFOEDIT
    public bool BTN_HISCORPINFOEDIT(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_HISCORPINFOEDIT " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public DataTable QN_CORPADDRESS()
    {
        String Mysql = "QN_CORPADDRESS " + UdqPub.P_lsm;
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public DataTable QN_CORPORDERCECECK(String par, String webpar)
    {
        String Mysql = "QN_CORPORDERCECECK " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(webpar);
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public bool BTN_EDITORDER(System.Web.UI.Control control, int Opcode, String Item)
    {
        String Mysql = "BTN_EDITORDER " + UdqPub.P_lsm + "," + Opcode;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public DataTable QN_JKORDERRETURN()
    {
        String Mysql = "QN_JKORDERRETURN " + UdqPub.P_lsm;
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public DataTable QN_CORPORDERINFO(String par, String webpar)
    {
        String Mysql = "QN_CORPORDERINFO " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(par) + "," + PubFunc.QuotedStr(webpar);
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public DataTable QN_GETHISORDERS()
    {
        String Mysql = "QN_GETHISORDERS " + UdqPub.P_lsm;
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }//
    public bool BTN_DELETEHISORDER(System.Web.UI.Control control, String Item)
    {
        String Mysql = "BTN_DELETEHISORDER " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(Item);
        Mysql += "," + PubFunc.QuotedStr("GRIDDATA/ITEM");
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public bool BTN_ORDERHISGOODSINFO(System.Web.UI.Control control, String ORDERID,int TYPEID)
    {
        String Mysql = "BTN_ORDERHISGOODSINFO " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(ORDERID);
        Mysql += "," + TYPEID;
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public DataTable QN_TBR_ORDERS_CHECK()
    {
        String Mysql = "QN_TBR_ORDERS_CHECK " + UdqPub.P_lsm + "," + PubFunc.QuotedStr("") + "," + PubFunc.QuotedStr("");
        DataTable dt = BusiOperator.GetCommonSqlResult(Mysql);
        return dt;
    }
    public bool BTN_TBR_ORDERS_CHECK(System.Web.UI.Control control, String OrderNO)
    {
        String Mysql = "BTN_TBR_ORDERS_CHECK " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(OrderNO);
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
    public bool BTN_SETORDERSTATUS(System.Web.UI.Control control, String AddressID)
    {
        String Mysql = "BTN_SETORDERSTATUS " + UdqPub.P_lsm;
        Mysql += "," + PubFunc.QuotedStr(AddressID);
        int Nret = Conn.DoSql(control, Mysql);
        return (Nret >= 0);
    }
}