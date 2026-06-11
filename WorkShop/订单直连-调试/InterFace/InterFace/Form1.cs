using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace InterFace
{
    public partial class Form1 : Form
    {
        Token token = new Token();
        Api api = new Api();
        Dosql dsq = new Dosql();
        public Form1()
        {
            InitializeComponent();
        }
        public String rettime(int day)
        {
            return System.DateTime.Now.AddDays(day).ToString("yyyy-MM-dd HH:mm:ss");
        }
        private void button1_Click(object sender, EventArgs e)
        {
            txt_Sm3.Text = token.GetSM3HexStr();
            txt_token.Text = token.GetToken();
        }
        public void StartUp()
        {
            txt_authCode.Text = "A0EF9C62-55FA-4B57-88E1-356C4643FA2D";
            txt_appCode.Text = "447239C5-40CA-483B-9502-4F59A8749DBC";
            txt_appkey.Text = "0y5RvzBzugxr8GF";
            txt_H.Text = "H33010800954";
        }
        public void V6_Login(string UserName, string PWD)
        {
            DataTable dt = dsq.V6_Login(UserName, PWD);
            if (dt.Rows.Count > 0)
            {
                UserInfo.SetUserInfo(dt);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            StartUp();
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            
        }
        public string InputOrder(DataTable dt)
        {
            string infno = "ZJ9653";
            string input = "{";
            input += "\"data\":";
            input += "{";
            input = input + "\"medinsCode\":\"" + UserInfo.Work_no + "\",";
            input = input + "\"planSumamt\":\"" + dt.Rows[0]["SUMMONEY"].ToString() + "\",";
            input = input + "\"addrId\":\"" + dt.Rows[0]["ADDRESSID"].ToString() + "\",";
            input = input + "\"conerName\":\"" + dt.Rows[0]["CONERNAME"].ToString() + "\",";
            input = input + "\"conerTel\":\"" + dt.Rows[0]["CONERTEL"].ToString() + "\",";
            input = input + "\"invottl\":\"" + dt.Rows[0]["INVOTTL"].ToString() + "\",";
            input = input + "\"planMemo\":\"" + dt.Rows[0]["ORDERMEMO"].ToString() + "\",";
            input += "\"list\"";
            input += ":[";
            int num;
            for (int i = 0; i < dt.Rows.Count; i = num + 1)
            {
                input += "{";
                input += "\"hospListId\":";
                input = input + "\"" + dt.Rows[i]["GOODSID"].ToString() + "\",";
                input += "\"hospPurcDetlId\":";
                input = input + "\"" + dt.Rows[i]["ORDERID"].ToString() + "\",";
                input += "\"delventpCode\":";
                input = input + "\"" + dt.Rows[i]["PROVIDER"].ToString() + "\",";
                input += "\"delventpName\":";
                input = input + "\"" + dt.Rows[i]["PROVIDERNAME"].ToString() + "\",";
                input += "\"purcCnt\":";
                input = input + "\"" + dt.Rows[i]["ORDERAMOUNT"].ToString() + "\",";
                input += "\"hospPurcPric\":";
                input = input + "\"" + dt.Rows[i]["SELLPRICE"].ToString() + "\",";
                input += "\"planDetlMemo\":";
                input += "\"\"";
                input += "},";
                num = i;
            }
            input = input.TrimEnd(new char[] { ',' });
            input += "]}";
            string orderInfo = "{";
            orderInfo = orderInfo + "\"infno\":\"" + infno + "\",";
            orderInfo = orderInfo + "\"input\":" + input;
            return orderInfo + "}}";
        }
        public void Uporders()
        {
            DataTable dt = dsq.QN_CORPADDRESS(UserInfo.P_lsm);
            if (dt.Rows.Count>0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Conn.SetLog(UserInfo.Work_no + System.DateTime.Now.ToString("yyyy-MM-dd"), dt.Rows[i]["AddressId"].ToString() + ",5");
                    string Par = dt.Rows[i]["AddressId"].ToString() + ",5";
                    this.Addorders(Par);
                }
            }
        }
        public void Addorders(string AddressID)
        {
            DataTable dt = dsq.QN_TBR_ORDERS(UserInfo.P_lsm, AddressID, ",,");
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 50)
                {
                    int i = dt.Rows.Count / 50;
                    int J = dt.Rows.Count % 50;
                    if (J > 0)
                    {
                        i++;
                    }
                    for (int j = 1; j <= i; j++)
                    {
                        Thread.Sleep(3000);
                        string WebPar = " ,50," + j.ToString();
                        ReturnOrder(AddressID, WebPar);
                    }
                }
                else
                {
                    ReturnOrder(AddressID, ",,");
                }
            }
        }
        public void ReturnOrder(string AddressId, string WebPar)
        {
            try
            {
                DataTable dt = dsq.QN_TBR_ORDERS(UserInfo.P_lsm, AddressId, WebPar);
                if (dt.Rows.Count > 0)
                {
                    string rel = api.HttpPostWithAccessToken(Conn.HttpUrlNew, token.GetToken(), this.InputOrder(dt));
                    Conn.SetLog(UserInfo.Work_no + ",CGD" + DateTime.Now.ToString("yyyy-MM-dd"), "创建采购单，  传入参数：" + this.InputOrder(dt) + "返回：" + rel);
                    JObject jo = JObject.Parse(rel);
                    JToken output = jo["output"];
                    JToken infcode = jo["infcode"];
                    if (infcode.ToString() == "0")
                    {
                        JObject jo2 = JObject.Parse(output.ToString());
                        JToken data = jo2["data"];
                        if (data != null)
                        {
                            JObject jo3 = JObject.Parse(data.ToString());
                            JToken returnCode = jo3["returnCode"];
                            if (returnCode.ToString() == "0")
                            {
                                JToken purcCode = jo3["purcCode"];
                                JToken purcPlanCode = jo3["purcPlanCode"];
                                JToken dataList = jo3["dataList"];
                                JArray mJObj = JArray.Parse(dataList.ToString());
                                if (mJObj != null)
                                {
                                    XmlWriterSettings settings = new XmlWriterSettings();
                                    settings.Encoding = Encoding.GetEncoding("gb2312");
                                    settings.OmitXmlDeclaration = true;
                                    StringBuilder sb = new StringBuilder();
                                    XmlWriter xw = XmlWriter.Create(sb, settings);
                                    xw.WriteStartDocument();
                                    xw.WriteStartElement("GRIDDATA");
                                    foreach (var ss in mJObj)
                                    {
                                        JObject joj = JObject.Parse(ss.ToString());
                                        JToken returnCode2 = joj["returnCode"];
                                        JToken purcPlanDetId = null;
                                        JToken returnMsg = joj["returnMsg"];
                                        JToken hospPurcDetlId;
                                        if (returnCode2.ToString() == "0")
                                        {
                                            purcPlanDetId = joj["purcPlanDetId"];
                                            hospPurcDetlId = joj["hospPurcDetlId"];
                                        }
                                        else
                                        {
                                            hospPurcDetlId = joj["hospPurcDetlId"];
                                        }
                                        string ORDERDETAILID = "";
                                        if (purcPlanDetId != null)
                                        {
                                            ORDERDETAILID = purcPlanDetId.ToString();
                                        }
                                        xw.WriteStartElement("ITEM");
                                        xw.WriteAttributeString("PTORDERNO", purcCode.ToString());
                                        xw.WriteAttributeString("ORDERDETAILID", ORDERDETAILID);
                                        xw.WriteAttributeString("ORDERID", hospPurcDetlId.ToString());
                                        xw.WriteAttributeString("ORDERMEMO", returnMsg.ToString());
                                        xw.WriteEndElement();
                                    }
                                    xw.Flush();
                                    xw.Close();
                                    string XmlStr = Conn.XmlHeader + sb.ToString();
                                    Conn.SetLog("text" + UserInfo.Work_no, XmlStr);
                                    DataTable dts = dsq.PT_JK_BTNRETURNORDERNO(UserInfo.P_lsm, 1, XmlStr);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (dt.Rows.Count == 1)
                        {
                            XmlWriterSettings settings2 = new XmlWriterSettings();
                            settings2.Encoding = Encoding.GetEncoding("gb2312");
                            settings2.OmitXmlDeclaration = true;
                            StringBuilder sb2 = new StringBuilder();
                            XmlWriter xw2 = XmlWriter.Create(sb2, settings2);
                            xw2.WriteStartDocument();
                            xw2.WriteStartElement("GRIDDATA");
                            xw2.WriteStartElement("ITEM");
                            xw2.WriteAttributeString("PTORDERNO", "");
                            xw2.WriteAttributeString("ORDERDETAILID", dt.Rows[0]["GOODSID"].ToString());
                            xw2.WriteAttributeString("ORDERID", dt.Rows[0]["ORDERID"].ToString());
                            xw2.WriteAttributeString("ORDERMEMO", "数据不存在查询不到该院内目录产品");
                            xw2.WriteEndElement();
                            xw2.Flush();
                            xw2.Close();
                            string XmlStr2 = Conn.XmlHeader + sb2.ToString();
                            DataTable dts2 = dsq.PT_JK_BTNRETURNORDERNO(UserInfo.P_lsm, 2, XmlStr2);
                        }
                        JObject jo4 = JObject.Parse(output.ToString());
                        JToken data2 = jo4["data"];
                        JObject jo5 = JObject.Parse(data2.ToString());
                        JToken dataList2 = jo5["dataList"];
                        JArray mJObj2 = JArray.Parse(dataList2.ToString());
                        if (mJObj2 != null)
                        {
                            XmlWriterSettings settings2 = new XmlWriterSettings();
                            settings2.Encoding = Encoding.GetEncoding("gb2312");
                            settings2.OmitXmlDeclaration = true;
                            StringBuilder sb2 = new StringBuilder();
                            XmlWriter xw2 = XmlWriter.Create(sb2, settings2);
                            xw2.WriteStartDocument();
                            xw2.WriteStartElement("GRIDDATA");
                            foreach (var ss2 in mJObj2)
                            {
                                JObject joj2 = JObject.Parse(ss2.ToString());
                                JToken returnMsg2 = joj2["returnMsg"];
                                JToken hospPurcDetlId2 = joj2["hospPurcDetlId"];
                                JToken hospListId = joj2["hospListId"];
                                String hospPurcDetlId22 = "";
                                if (hospPurcDetlId2 != null)
                                    hospPurcDetlId22 = hospPurcDetlId2.ToString();
                                xw2.WriteStartElement("ITEM");
                                xw2.WriteAttributeString("PTORDERNO", "");
                                xw2.WriteAttributeString("ORDERDETAILID", hospListId.ToString());
                                xw2.WriteAttributeString("ORDERID", hospPurcDetlId22);
                                xw2.WriteAttributeString("ORDERMEMO", returnMsg2.ToString());
                                xw2.WriteEndElement();
                            }
                            xw2.Flush();
                            xw2.Close();
                            string XmlStr2 = Conn.XmlHeader + sb2.ToString();
                            DataTable dts2 = dsq.PT_JK_BTNRETURNORDERNO(UserInfo.P_lsm, 2, XmlStr2);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Conn.SetLog(UserInfo.Work_no+"创建采购单" + DateTime.Now.ToString("yyyy-MM-dd") + "ERRORLOG", DateTime.Now.ToString() + ":" + ex.Message);
            }
        }
        public string SetInputOrder(string orgCode, string OrderNo, string AddressId, string chkStas, string urgtFlag)
        {
            string infno = "ZJ9656";
            string input = "{";
            input += "\"data\":";
            input += "{";
            input = input + "\"medinsCode\":\"" + orgCode + "\",";
            input = input + "\"purcCode\":\"" + OrderNo + "\",";
            input = input + "\"addrId\":\"" + AddressId + "\",";
            input = input + "\"chkStas\":\"" + chkStas + "\",";
            input = input + "\"urgtFlag\":\"" + urgtFlag + "\"}}";
            string orderInfo = "{";
            orderInfo = orderInfo + "\"infno\":\"" + infno + "\",";
            orderInfo = orderInfo + "\"input\":" + input;
            return orderInfo + "}";
        }
        public void SetOrder(string chkStas, string urgtFlag)
        {
            try
            {
                DataTable dt = dsq.QN_TBR_ORDERS_QR(UserInfo.P_lsm);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string rel = this.api.HttpPostWithAccessToken(Conn.HttpUrlNew, token.GetToken(), SetInputOrder(UserInfo.Work_no, dt.Rows[i]["PTORDERNO"].ToString(), dt.Rows[i]["ADDRESSID"].ToString(), chkStas, urgtFlag));
                        Conn.SetLog(UserInfo.Work_no + "提交采购单" + DateTime.Now.ToString("yyyy-MM-dd"), "提交采购单，  传入参数：" + SetInputOrder(UserInfo.Work_no, dt.Rows[i]["PTORDERNO"].ToString(), dt.Rows[i]["ADDRESSID"].ToString(), chkStas, urgtFlag) + "返回：" + rel);
                        JObject jo = JObject.Parse(rel);
                        JToken output = jo["output"];
                        JObject jo2 = JObject.Parse(output.ToString());
                        JToken data = jo2["data"];
                        JObject jo3 = JObject.Parse(data.ToString());
                        JToken returnCode = jo3["returnCode"];
                        if (returnCode.ToString() == "0")
                        {
                            JToken PurcCode = jo3["PurcCode"];
                            JToken ordIdList = jo3["ordDetlIdList"];
                            JArray mJObj = JArray.Parse(ordIdList.ToString());
                            if (mJObj != null)
                            {
                                XmlWriterSettings settings = new XmlWriterSettings();
                                settings.Encoding = Encoding.GetEncoding("gb2312");
                                settings.OmitXmlDeclaration = true;
                                StringBuilder sb = new StringBuilder();
                                XmlWriter xw = XmlWriter.Create(sb, settings);
                                xw.WriteStartDocument();
                                xw.WriteStartElement("GRIDDATA");
                                foreach (var ss in mJObj)
                                {
                                    JObject joj = JObject.Parse(ss.ToString());
                                    JToken ordDetlId = joj["ordDetlId"];
                                    JToken purcPlanDetId = joj["purcPlanDetId"];
                                    xw.WriteStartElement("ITEM");
                                    xw.WriteAttributeString("PTORDERNO", dt.Rows[i]["PTORDERNO"].ToString());
                                    xw.WriteAttributeString("ORDERDETAILID", ordDetlId.ToString());
                                    xw.WriteAttributeString("PURCPLANDETID", purcPlanDetId.ToString());
                                    xw.WriteEndElement();
                                }
                                xw.Flush();
                                xw.Close();
                                string XmlStr = Conn.XmlHeader + sb.ToString();
                                DataTable dtsS = dsq.PT_JK_BTNSETORDERQR(UserInfo.P_lsm, XmlStr);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Conn.SetLog(UserInfo.Work_no + "提交采购单" + DateTime.Now.ToString("yyyy-MM-dd") + "ERRORLOG", DateTime.Now.ToString() + ":" + ex.Message);
            }
        }
        /// <summary>
        /// 获取配送信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public String GetOrderList(DataTable dt, int size, int current)
        {
            if (dt != null && dt.Rows.Count > 0)
            {
                String infno = "ZJ9671";
                String input = "{";
                input = input + "\"data\"" + ":";
                input = input + "{";
                input = input + "\"medinsCode\"" + ":" + "\"" + UserInfo.Work_no + "\",";
                input = input + "\"size\"" + ":" + size + ",";
                input = input + "\"current\"" + ":" + current + ",";
                input += "\"list\"";
                input += ":[";
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    input += "{";
                    input += "\"ordDetlId\":";
                    input += "\"" + dt.Rows[i]["ORDERID"].ToString() + "\"";
                    input += "},";
                }
                input = input.TrimEnd(',');
                input += "]}";
                String orderInfo = "{";
                orderInfo = orderInfo + "\"infno\"" + ":" + "\"" + infno + "\",";
                orderInfo = orderInfo + "\"input\"" + ":" + input;
                orderInfo = orderInfo + "}}";
                //jsonString = orderInfo + input;
                return orderInfo;
            }
            return "";
        }
        public void GetOrderRationDetail()
        {
            try
            {
                DataTable dt = dsq.QN_GETORDERATION(UserInfo.P_lsm, 1, ",,");
                if (dt.Rows.Count > 200)
                {
                    int i = dt.Rows.Count / 200;
                    int J = dt.Rows.Count % 200;
                    if (J > 0)
                    {
                        i++;
                    }
                    for (int j = 0; j < i; j++)
                    {
                        Thread.Sleep(3000);
                        OrderRationDown(dt, 200, j);
                    }
                }
                else
                {
                    this.OrderRationDown(dt, 200, 1);
                }
            }
            catch (Exception ex)
            {
                Conn.SetLog(UserInfo.Work_no + "获取配送信息" + DateTime.Now.ToString("yyyy-MM-dd") + "ERRORLOG", DateTime.Now.ToString() + ":" + ex.Message);
            }
        }
        public void OrderRationDown(DataTable dt, int size, int current)
        {
            if (dt.Rows.Count > 0)
            {
                Conn.SetLog("TESTIN" + DateTime.Now.ToString("yyyy-MM-dd"), this.token.GetToken());
                Conn.SetLog("TESTIN" + DateTime.Now.ToString("yyyy-MM-dd"), this.GetOrderList(dt, size, current));
                Conn.SetLog("TESTIN" + DateTime.Now.ToString("yyyy-MM-dd"), api.XCaSignature(GetOrderList(dt, size, current)));
                string rel = this.api.HttpPostWithAccessToken(Conn.HttpUrlNew, this.token.GetToken(), this.GetOrderList(dt, size, current));
                Conn.SetLog(UserInfo.Work_no + "配送信息" + DateTime.Now.ToString("yyyy-MM-dd"), rel);
                JObject jo = JObject.Parse(rel);
                JToken output = jo["output"];
                JObject jo2 = JObject.Parse(output.ToString());
                JToken data = jo2["data"];
                JObject jo3 = JObject.Parse(data.ToString());
                JToken returnCode = jo3["returnCode"];
                if (returnCode.ToString() == "0")
                {
                    JToken dataList = jo3["dataList"];
                    JArray mJObj = JArray.Parse(dataList.ToString());
                    if (mJObj != null)
                    {
                        XmlWriterSettings settings = new XmlWriterSettings();
                        settings.Encoding = Encoding.GetEncoding("gb2312");
                        settings.OmitXmlDeclaration = true;
                        StringBuilder sb = new StringBuilder();
                        XmlWriter xw = XmlWriter.Create(sb, settings);
                        xw.WriteStartDocument();
                        xw.WriteStartElement("GRIDDATA");
                        foreach (var ss in mJObj)
                        {
                            JObject joj = JObject.Parse(ss.ToString());
                            JToken shpCode = joj["shpCode"];
                            JToken ordDetlId = joj["ordDetlId"];
                            JToken shpCnt = joj["shpCnt"];
                            JToken shpPric = joj["shpPric"];
                            JToken shpStas = joj["shpStas"];
                            JToken shpTime = joj["shpTime"];
                            JToken expyEndtime = joj["expyEndtime"];
                            JToken manuLotnum = joj["manuLotnum"];
                            JToken hospListId = joj["hospListId"];
                            JToken invoiceId = joj["invoiceId"];
                            JToken invoiceCode = joj["invoiceCode"];
                            xw.WriteStartElement("ITEM");
                            xw.WriteAttributeString("ORDERID", ordDetlId.ToString());
                            xw.WriteAttributeString("RATIONID", shpCode.ToString());
                            xw.WriteAttributeString("SELLPRICE", shpPric.ToString());
                            xw.WriteAttributeString("INVOICEID", invoiceId.ToString());
                            xw.WriteAttributeString("INVOICECODE", invoiceCode.ToString());
                            xw.WriteAttributeString("BATCHCODE", manuLotnum.ToString());
                            xw.WriteAttributeString("PERIODDATE", expyEndtime.ToString());
                            xw.WriteAttributeString("ORDERAMOUNT", shpCnt.ToString());
                            xw.WriteAttributeString("RATIONTIME", shpTime.ToString());
                            xw.WriteAttributeString("SHPSTAS", shpStas.ToString());
                            xw.WriteEndElement();
                        }
                        xw.Flush();
                        xw.Close();
                        string Xml = Conn.XmlHeader + sb.ToString();
                        String Mysql = "PT_JK_BTNORDERRETURNADD " + UserInfo.P_lsm + "," + Conn.QuotedStr(Xml) + "," + Conn.QuotedStr("GRIDDATA/ITEM");
                        Conn.SetLog("配送XML打印" + UserInfo.Work_no + System.DateTime.Now.ToString("yyyy-MM-dd"), Mysql);
                        DataTable dtss = dsq.PT_JK_BTNORDERRETURNADD(UserInfo.P_lsm, Xml);
                    }
                }
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DataTable dt = dsq.GETPERSON();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    V6_Login(dt.Rows[i]["WORK_NO"].ToString(), dt.Rows[i]["PASSWORD"].ToString());
                    Uporders();
                    SetOrder("4", "0");
                    GetOrderRationDetail();
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            //string xml = sv.GETPERSON();
            //DataTable dt = Conn.CXmlToDatatTable(xml, 1);
            //if (dt.Rows.Count > 0)
            //{
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        V6_Login(dt.Rows[i]["WORK_NO"].ToString(), dt.Rows[i]["PASSWORD"].ToString());
            //        returnAddress(1, 20);
            //        returngoods();
            //    }
            //}
            timer1.Enabled = true;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Enabled = false;
            DataTable dt = dsq.GETPERSON();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    V6_Login(dt.Rows[i]["WORK_NO"].ToString(), dt.Rows[i]["PASSWORD"].ToString());
                    Uporders();
                    SetOrder("4", "0");
                    GetOrderRationDetail();
                }
            }
            timer2.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //returngoodstest(1, 100, txt_prodName_u.Text);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            timer2.Enabled = false;
            //Conn.SetLog("测试", "测试");
            String Work_No = textBox1.Text.Trim();
            V6_Login(Work_No, "4QrcOUm6Wau+VuBX8g+IPg==");
            Uporders();
            SetOrder("4", "0");
            timer2.Enabled = true;
        }
    }
}
