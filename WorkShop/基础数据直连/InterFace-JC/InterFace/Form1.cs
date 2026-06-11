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
        DoSql ds = new DoSql();
        public Form1()
        {
            InitializeComponent();
        }
        public String rettime(int day)
        {
            return System.DateTime.Now.AddDays(day).ToString("yyyy-MM-dd HH:mm:ss");
        }
        public void V6_Login(string UserName, string PWD)
        {
            DataTable dt = ds.V6_Login(UserName, PWD); ;
            if (dt.Rows.Count > 0)
            {
                UserInfo.SetUserInfo(dt);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "H33010200936";
            textBox2.Text = "4QrcOUm6Wau+VuBX8g+IPg==";
        }
        public String inputgoods(String orgCode, int current, int size,String startUpdtTime,String endUpdtTime)
        {
            String infno = "ZJ9652";
            String input = "{";
            input = input + "\"data\"" + ":";
            input = input + "{";
            input = input + "\"current\"" + ":" + current + ",";
            input = input + "\"size\"" + ":" + size + ",";
            input = input + "\"startUpdtTime\"" + ":" + "\"" + startUpdtTime + "\",";
            input = input + "\"endUpdtTime\"" + ":" + "\"" + endUpdtTime + "\",";
            input = input + "\"prodCode\"" + ":" + "\"\",";
            input = input + "\"prodName\"" + ":" + "\"\",";
            input = input + "\"dosformName\"" + ":" + "\"\",";
            input = input + "\"specName\"" + ":" + "\"\",";
            input = input + "\"pacmatl\"" + ":" + "\"\",";
            input = input + "\"prodentpName\"" + ":" + "\"\",";
            input = input + "\"dclaEntpName\"" + ":" + "\"\",";
            input = input + "\"orgCode\"" + ":" + "\"" + orgCode + "\"}}";
            String orderInfo = "{";
            orderInfo = orderInfo + "\"infno\"" + ":" + "\"" + infno + "\",";
            orderInfo = orderInfo + "\"input\"" + ":" + input;
            orderInfo = orderInfo + "}";
            return orderInfo;
        }
        public String inputgoodsTest(String orgCode, int current, int size, String startUpdtTime, String endUpdtTime,String prodName)
        {
            String infno = "ZJ9652";
            String input = "{";
            input = input + "\"data\"" + ":";
            input = input + "{";
            input = input + "\"current\"" + ":" + current + ",";
            input = input + "\"size\"" + ":" + size + ",";
            input = input + "\"startUpdtTime\"" + ":"+"\"" + startUpdtTime + "\",";
            input = input + "\"endUpdtTime\"" + ":" + "\"" + endUpdtTime + "\",";
            input = input + "\"prodCode\"" + ":" + "\"\",";
            input = input + "\"prodName\"" + ":" + "\"" + prodName + "\",";
            input = input + "\"dosformName\"" + ":" + "\"\",";
            input = input + "\"specName\"" + ":" + "\"\",";
            input = input + "\"pacmatl\"" + ":" + "\"\",";
            input = input + "\"prodentpName\"" + ":" + "\"\",";
            input = input + "\"dclaEntpName\"" + ":" + "\"\",";
            input = input + "\"orgCode\"" + ":" + "\"" + orgCode + "\"}}";
            String orderInfo = "{";
            orderInfo = orderInfo + "\"infno\"" + ":" + "\"" + infno + "\",";
            orderInfo = orderInfo + "\"input\"" + ":" + input;
            orderInfo = orderInfo + "}";
            return orderInfo;
        }
        public void returngoodstest(int current, int size)
        {
            Conn.SetLog(System.DateTime.Now.ToString("yyyy-MM-dd") + "USERTEST", token.GetToken());
            Conn.SetLog(System.DateTime.Now.ToString("yyyy-MM-dd") + "USERTEST", inputgoodsTest(UserInfo.Work_no, current, size, txt_starttime.Text.Trim(), txt_endtime.Text.Trim(),textBox4.Text.Trim()));
            Conn.SetLog(System.DateTime.Now.ToString("yyyy-MM-dd") + "USERTEST", api.XCaSignature(inputgoodsTest(UserInfo.Work_no, current, size, rettime(-1), rettime(1), textBox4.Text.Trim())));
            try
            {
                String rel = api.HttpHeadPost(Conn.HttpUrlNew, token.GetToken(), inputgoodsTest(UserInfo.Work_no, current, size, txt_starttime.Text.Trim(), txt_endtime.Text.Trim(), textBox4.Text.Trim()));
                Conn.SetLog(System.DateTime.Now.ToString("yyyy-MM-dd") + "常用目录TEST", "获取常用目录,参数：" + inputgoodsTest(UserInfo.Work_no, current, size, rettime(-1), rettime(1), textBox4.Text.Trim()) + "返回：" + rel);
                JObject jo = JObject.Parse(rel);
                JToken output = jo["output"];
                JObject jo1 = JObject.Parse(output.ToString());
                JToken returnCode = jo1["data"];
                if (returnCode != null)
                {
                    JObject jo2 = JObject.Parse(returnCode.ToString());
                    JToken dataList = jo2["dataList"];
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
                        foreach (var ss in mJObj)  //查找某个字段与值
                        {
                            JObject joj = JObject.Parse(ss.ToString());
                            JToken hospListId = joj["hospListId"];
                            JToken prodName = joj["prodName"];
                            JToken prodSpec = joj["prodSpec"];
                            JToken prodentpName = joj["prodentpName"];
                            JToken delventpCode = joj["delventpCode"];
                            JToken delventpName = joj["delventpName"];
                            JToken hospPurcPric = joj["hospPurcPric"];
                            JToken dosform = joj["dosform"];
                            JToken itemname = joj["itemname"];
                            JToken AddDateTime = joj["AddDateTime"];
                            JToken drugInfoId = joj["drugInfoId"];
                            JToken prodPac = joj["prodPac"];
                            String unit = "";
                            if (prodPac != null && prodPac.ToString() != "")
                            {
                                unit = prodPac.ToString().Substring(prodPac.ToString().LastIndexOf("/") + 1, 1);
                            }
                            JToken itemCodg = joj["itemCodg"];
                            xw.WriteStartElement("ITEM");
                            xw.WriteAttributeString("CORPID", "0");
                            xw.WriteAttributeString("GOODSID", hospListId.ToString());
                            xw.WriteAttributeString("GOODSCODE", drugInfoId.ToString());
                            xw.WriteAttributeString("GOODSNAME", prodName.ToString());
                            xw.WriteAttributeString("SPEC", prodSpec.ToString());
                            xw.WriteAttributeString("PRODUCER", prodentpName.ToString());
                            xw.WriteAttributeString("USEUNIT", unit);
                            xw.WriteAttributeString("PROVIDERID", delventpCode.ToString());
                            xw.WriteAttributeString("PROVIDERNAME", delventpName.ToString());
                            xw.WriteAttributeString("SELLPRICE", hospPurcPric.ToString());
                            xw.WriteAttributeString("ITEMCODG", itemCodg.ToString());
                            xw.WriteAttributeString("ITEMNAME", itemname.ToString());
                            xw.WriteEndElement();
                        }
                        xw.Flush();
                        xw.Close();
                        String Xml = sb.ToString();
                        Xml = Xml.Replace("'", "");
                        textBox3.Text = Xml;
                        //sv.PT_JK_BTNCORPGOODSINFO(UserInfo.P_lsm, Xml);
                    }
                }
            }
            catch (Exception ex)
            {
                Conn.SetLog(UserInfo.Work_no + "获取常用目录" + System.DateTime.Now.ToString("yyyy-MM-dd") + "ERRORLOG", System.DateTime.Now.ToString() + ":" + ex.Message);
            }
        }
        public void returngoods()
        {
            String rel = api.HttpPostWithAccessToken(Conn.HttpUrlNew, token.GetToken(), inputgoods(UserInfo.Work_no, 1, 100, rettime(-1), rettime(1)));
            JObject jo = JObject.Parse(rel);
            JToken output = jo["output"];
            JObject jo1 = JObject.Parse(output.ToString());
            JToken returnCode = jo1["data"];
            JObject jo2 = JObject.Parse(returnCode.ToString());
            JToken totalPageCount = jo2["totalPageCount"];
            if (totalPageCount != null)
            {
                for (int i = 1; i <= Convert.ToInt32(totalPageCount.ToString()); i++)
                {
                    Thread.Sleep(5000);
                    try { returngoods(i, 100); }
                    catch { }
                }
                //DataView();
            }
        }

        public void returnAllgoods()
        {
            String rel = api.HttpPostWithAccessToken(Conn.HttpUrlNew, token.GetToken(), inputgoods(UserInfo.Work_no, 1, 100, rettime(-3650), rettime(1)));
            JObject jo = JObject.Parse(rel);
            JToken output = jo["output"];
            JObject jo1 = JObject.Parse(output.ToString());
            JToken returnCode = jo1["data"];
            JObject jo2 = JObject.Parse(returnCode.ToString());
            JToken totalPageCount = jo2["totalPageCount"];
            if (totalPageCount != null)
            {
                for (int i = 1; i <= Convert.ToInt32(totalPageCount.ToString()); i++)
                {
                    Thread.Sleep(5000);
                    try { returngoods(i, 100); }
                    catch { }
                }
                //DataView();
            }
        }
        public void returngoods(int current, int size)
        {
            try
            {
                Conn.SetLog(DateTime.Now.ToString("yyyy-MM-dd") + "USER", this.token.GetToken());
                Conn.SetLog(DateTime.Now.ToString("yyyy-MM-dd") + "USER", this.inputgoods(UserInfo.Work_no, current, size, this.rettime(-1), this.rettime(1)));
                Conn.SetLog(DateTime.Now.ToString("yyyy-MM-dd") + "USER", this.api.XCaSignature(this.inputgoods(UserInfo.Work_no, current, size, this.rettime(-1), this.rettime(1))));
                string rel = this.api.HttpHeadPost(Conn.HttpUrlNew, this.token.GetToken(), this.inputgoods(UserInfo.Work_no, current, size, this.rettime(-3), this.rettime(1)));
                Conn.SetLog(DateTime.Now.ToString("yyyy-MM-dd") + "常用目录", "获取常用目录,参数：" + this.inputgoods(UserInfo.Work_no, current, size, this.rettime(-1), this.rettime(1)) + "返回：" + rel);
                JObject jo = JObject.Parse(rel);
                JToken output = jo["output"];
                JObject jo1 = JObject.Parse(output.ToString());
                JToken returnCode = jo1["data"];
                if (returnCode != null)
                {
                    JObject jo2 = JObject.Parse(returnCode.ToString());
                    JToken dataList = jo2["dataList"];
                    JArray mJObj = JArray.Parse(dataList.ToString());
                    if (mJObj!=null)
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
                            JToken hospListId = joj["hospListId"];
                            JToken prodName = joj["prodName"];
                            JToken prodSpec = joj["prodSpec"];
                            JToken prodentpName = joj["prodentpName"];
                            JToken delventpCode = joj["delventpCode"];
                            JToken delventpName = joj["delventpName"];
                            JToken hospPurcPric = joj["hospPurcPric"];
                            JToken dosform = joj["dosform"];
                            JToken itemname = joj["itemname"];
                            JToken AddDateTime = joj["AddDateTime"];
                            JToken drugInfoId = joj["drugInfoId"];
                            JToken prodPac = joj["prodPac"];
                            String unit = prodPac.ToString().Substring(prodPac.ToString().LastIndexOf("/") + 1, 1);
                            if (unit == null)
                                unit = "";
                            JToken itemCodg = joj["itemCodg"];
                            xw.WriteStartElement("ITEM");
                            xw.WriteAttributeString("CORPID", "0");
                            xw.WriteAttributeString("GOODSID", hospListId.ToString());
                            xw.WriteAttributeString("GOODSCODE", drugInfoId.ToString());
                            xw.WriteAttributeString("GOODSNAME", prodName.ToString());
                            xw.WriteAttributeString("SPEC", prodSpec.ToString());
                            xw.WriteAttributeString("PRODUCER", prodentpName.ToString());
                            xw.WriteAttributeString("USEUNIT", unit);
                            xw.WriteAttributeString("PROVIDERID", delventpCode.ToString());
                            xw.WriteAttributeString("PROVIDERNAME", delventpName.ToString());
                            xw.WriteAttributeString("SELLPRICE", hospPurcPric.ToString());
                            xw.WriteAttributeString("ITEMCODG", itemCodg.ToString());
                            xw.WriteAttributeString("ITEMNAME", itemname.ToString());
                            xw.WriteAttributeString("GOODSPACK", prodPac.ToString());
                            xw.WriteEndElement();
                        }
                        xw.Flush();
                        xw.Close();
                        String Xml = sb.ToString();
                        Xml = Xml.Replace("'", "");
                        Xml = Conn.XmlHeader + Xml;
                        ds.PT_JK_BTNCORPGOODSINFO(UserInfo.P_lsm, Xml);
                    }
                }
            }
            catch (Exception ex)
            {
                Conn.SetLog(UserInfo.Work_no + "获取常用目录" + DateTime.Now.ToString("yyyy-MM-dd") + "ERRORLOG", DateTime.Now.ToString() + ":" + ex.Message);
            }
            /*try
            {
                Conn.SetLog(System.DateTime.Now.ToString("yyyy-MM-dd") + "USER", token.GetToken());
                Conn.SetLog(System.DateTime.Now.ToString("yyyy-MM-dd") + "USER", inputgoods(UserInfo.Work_no, current, size, rettime(-1), rettime(1)));
                Conn.SetLog(System.DateTime.Now.ToString("yyyy-MM-dd") + "USER", api.XCaSignature(inputgoods(UserInfo.Work_no, current, size, rettime(-1), rettime(1))));
                String rel = api.HttpHeadPost(UserInfo.urlnew, token.GetToken(), inputgoods(UserInfo.Work_no, current, size, rettime(-3), rettime(1)));
                Conn.SetLog(System.DateTime.Now.ToString("yyyy-MM-dd")+"常用目录", "获取常用目录,参数：" + inputgoods(UserInfo.Work_no, current, size, rettime(-1), rettime(1)) + "返回：" + rel);
                JObject jo = JObject.Parse(rel);
                JToken output = jo["output"];
                JObject jo1 = JObject.Parse(output.ToString());
                JToken returnCode = jo1["data"];
                if (returnCode != null)
                {
                    JObject jo2 = JObject.Parse(returnCode.ToString());
                    JToken dataList = jo2["dataList"];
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
                        foreach (var ss in mJObj)  //查找某个字段与值
                        {
                            JObject joj = JObject.Parse(ss.ToString());
                            JToken hospListId = joj["hospListId"];
                            JToken prodName = joj["prodName"];
                            JToken prodSpec = joj["prodSpec"];
                            JToken prodentpName = joj["prodentpName"];
                            JToken delventpCode = joj["delventpCode"];
                            JToken delventpName = joj["delventpName"];
                            JToken hospPurcPric = joj["hospPurcPric"];
                            JToken dosform = joj["dosform"];
                            JToken itemname = joj["itemname"];
                            JToken AddDateTime = joj["AddDateTime"];
                            JToken drugInfoId = joj["drugInfoId"];
                            JToken prodPac = joj["prodPac"];
                            String unit = prodPac.ToString().Substring(prodPac.ToString().LastIndexOf("/") + 1, 1);
                            if (unit == null)
                                unit = "";
                            JToken itemCodg = joj["itemCodg"];
                            xw.WriteStartElement("ITEM");
                            xw.WriteAttributeString("CORPID", "0");
                            xw.WriteAttributeString("GOODSID", hospListId.ToString());
                            xw.WriteAttributeString("GOODSCODE", drugInfoId.ToString());
                            xw.WriteAttributeString("GOODSNAME", prodName.ToString());
                            xw.WriteAttributeString("SPEC", prodSpec.ToString());
                            xw.WriteAttributeString("PRODUCER", prodentpName.ToString());
                            xw.WriteAttributeString("USEUNIT", unit);
                            xw.WriteAttributeString("PROVIDERID", delventpCode.ToString());
                            xw.WriteAttributeString("PROVIDERNAME", delventpName.ToString());
                            xw.WriteAttributeString("SELLPRICE", hospPurcPric.ToString());
                            xw.WriteAttributeString("ITEMCODG", itemCodg.ToString());
                            xw.WriteAttributeString("ITEMNAME", itemname.ToString());
                            xw.WriteEndElement();
                        }
                        xw.Flush();
                        xw.Close();
                        String Xml = sb.ToString();
                        Xml = Xml.Replace("'", "");
                        ds.PT_JK_BTNCORPGOODSINFO(UserInfo.P_lsm, Xml);
                    }
                }
            }
            catch (Exception ex)
            {
                Conn.SetLog(UserInfo.Work_no+"获取常用目录"+ System.DateTime.Now.ToString("yyyy-MM-dd") + "ERRORLOG", System.DateTime.Now.ToString() + ":" + ex.Message);
            }*/
        }
        public String InputAddress(int current, int size)
        {
            String infno = "ZJ9604";
            String input = "{";
            input = input + "\"data\"" + ":";
            input = input + "{";
            input = input + "\"current\"" + ":" + current + ",";
            input = input + "\"size\"" + ":" + size + ",";
            input = input + "\"orgCode\"" + ":" + "\"" + UserInfo.Work_no + "\"}}";
            String orderInfo = "{";
            orderInfo = orderInfo + "\"infno\"" + ":" + "\"" + infno + "\",";
            orderInfo = orderInfo + "\"input\"" + ":" + input;
            orderInfo = orderInfo + "}";
            return orderInfo;
        }
        public void returnaddress()
        {
            String rel = api.HttpPostWithAccessToken(Conn.HttpUrlNew, token.GetToken(), InputAddress(1, 20));
            JObject jo = JObject.Parse(rel);
            JToken output = jo["output"];
            JObject jo1 = JObject.Parse(output.ToString());
            JToken returnCode = jo1["data"];
            JObject jo2 = JObject.Parse(returnCode.ToString());
            JToken totalPageCount = jo2["totalPageCount"];
            if (totalPageCount != null)
            {
                for (int i = 1; i <= Convert.ToInt32(totalPageCount.ToString()); i++)
                {
                    Thread.Sleep(5000);
                    try { returnAddress(i, 20); }
                    catch { }
                }
                //DataView();
            }
        }
        public void returnAddress(int current, int size)
        {
            String rel = api.HttpPostWithAccessToken(Conn.HttpUrlNew, token.GetToken(), InputAddress(current, size));
            Conn.SetLog(System.DateTime.Now.ToString("yyyy-MM-dd")+UserInfo.Work_no, "获取收货地址，  传入参数：" + InputAddress(current, size) + "返回：" + rel);
            JObject jo = JObject.Parse(rel);
            JToken output = jo["output"];
            JObject jo1 = JObject.Parse(output.ToString());
            JToken returnCode = jo1["data"];
            if (returnCode != null)
            {
                JObject jo2 = JObject.Parse(returnCode.ToString());
                JToken dataList = jo2["dataList"];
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
                    foreach (var ss in mJObj)  //查找某个字段与值
                    {
                        JObject joj = JObject.Parse(ss.ToString());
                        JToken conerName = joj["conerName"];
                        JToken entpCode = joj["entpCode"];
                        JToken addrId = joj["addrId"];
                        JToken addr = joj["addr"];
                        JToken stroomName = joj["stroomName"];
                        JToken conerTel = joj["conerTel"];
                        JToken invottl = joj["invottl"];
                        xw.WriteStartElement("ITEM");
                        xw.WriteAttributeString("ADDRESSID", addrId.ToString());
                        xw.WriteAttributeString("ADDRESSCODE", " ");
                        xw.WriteAttributeString("ADDRESSNAME", stroomName.ToString()+"|"+ addr.ToString());
                        xw.WriteAttributeString("CONERTEL", conerTel.ToString());
                        xw.WriteAttributeString("INVOTTL", invottl.ToString());
                        xw.WriteAttributeString("CONERNAME", conerName.ToString());
                        xw.WriteEndElement();
                    }
                    xw.Flush();
                    xw.Close();
                    String Xml = Conn.XmlHeader + sb.ToString();
                    DataTable dt = ds.JK_BTNADDRESS(UserInfo.P_lsm, Xml);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dt = ds.GETPERSON();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    V6_Login(dt.Rows[i]["WORK_NO"].ToString(), dt.Rows[i]["PASSWORD"].ToString());
                    returnAddress(1, 20);
                    returngoods();
                }
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            DataTable dt = ds.GETPERSON();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    V6_Login(dt.Rows[i]["WORK_NO"].ToString(), dt.Rows[i]["PASSWORD"].ToString());
                    Thread.Sleep(2000);
                    returnAddress(1, 20);
                    returngoods();
                }
            }
            timer1.Enabled = true;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            V6_Login(textBox1.Text.Trim(), textBox2.Text.Trim());
            MessageBox.Show(UserInfo.Work_no + "," + UserInfo.appkey + "," + UserInfo.appcode + "," + UserInfo.authcode);
            returngoodstest(1, 100);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            /*V6_Login(textBox5.Text.Trim(), "4QrcOUm6Wau+VuBX8g+IPg==");
            //MessageBox.Show(UserInfo.urltoken + "," + UserInfo.urlnew);
            returnAddress(1, 20);
            returngoods();*/
            this.timer1.Enabled = false;
            bool flag = this.textBox5.Text.Trim() == "";
            if (flag)
            {
                MessageBox.Show("请输入正确的H码账号");
            }
            else
            {
                this.V6_Login(this.textBox5.Text.Trim(), "4QrcOUm6Wau+VuBX8g+IPg==");
                this.returngoodsCsh();
            }
            this.timer1.Enabled = true;
        }
        public string inputgoodsCsh(string orgCode, int current, int size)
        {
            string str = "ZJ9652";
            string text = "{";
            text += "\"data\":";
            text += "{";
            text = string.Concat(new object[] { text, "\"current\":", current, "," });
            text = string.Concat(new object[] { text, "\"size\":", size, "," });
            text += "\"prodCode\":\"\",";
            text += "\"dosformName\":\"\",";
            text += "\"specName\":\"\",";
            text += "\"pacmatl\":\"\",";
            text += "\"prodentpName\":\"\",";
            text += "\"dclaEntpName\":\"\",";
            text = text + "\"orgCode\":\"" + orgCode + "\"}}";
            string str2 = "{";
            str2 = str2 + "\"infno\":\"" + str + "\",";
            str2 = str2 + "\"input\":" + text;
            return str2 + "}";
        }
        public void returngoodsCsh(int current, int size)
        {
            Conn.SetLog(DateTime.Now.ToString("yyyy-MM-dd") + "USERTEST", this.token.GetToken());
            Conn.SetLog(DateTime.Now.ToString("yyyy-MM-dd") + "USERTEST", this.inputgoodsCsh(UserInfo.Work_no, current, size));
            Conn.SetLog(DateTime.Now.ToString("yyyy-MM-dd") + "USERTEST", this.api.XCaSignature(this.inputgoodsCsh(UserInfo.Work_no, current, size)));
            try
            {
                string rel = this.api.HttpHeadPost(Conn.HttpUrlNew, this.token.GetToken(), this.inputgoodsCsh(UserInfo.Work_no, current, size));
                Conn.SetLog(DateTime.Now.ToString("yyyy-MM-dd") + "常用目录TEST", "获取常用目录,参数：" + this.inputgoodsCsh(UserInfo.Work_no, current, size) + "返回：" + rel);
                JObject jo = JObject.Parse(rel);
                JToken output = jo["output"];
                JObject jo1 = JObject.Parse(output.ToString());
                JToken returnCode = jo1["data"];
                if (returnCode != null)
                {
                    JObject jo2 = JObject.Parse(returnCode.ToString());
                    JToken dataList = jo2["dataList"];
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
                            JToken hospListId = joj["hospListId"];
                            JToken prodName = joj["prodName"];
                            JToken prodSpec = joj["prodSpec"];
                            JToken prodentpName = joj["prodentpName"];
                            JToken delventpCode = joj["delventpCode"];
                            JToken delventpName = joj["delventpName"];
                            JToken hospPurcPric = joj["hospPurcPric"];
                            JToken dosform = joj["dosform"];
                            JToken itemname = joj["itemname"];
                            JToken AddDateTime = joj["AddDateTime"];
                            JToken drugInfoId = joj["drugInfoId"];
                            JToken prodPac = joj["prodPac"];
                            String unit = prodPac.ToString().Substring(prodPac.ToString().LastIndexOf("/") + 1, 1);
                            if (unit == null)
                                unit = "";
                            JToken itemCodg = joj["itemCodg"];
                            xw.WriteStartElement("ITEM");
                            xw.WriteAttributeString("CORPID", "0");
                            xw.WriteAttributeString("GOODSID", hospListId.ToString());
                            xw.WriteAttributeString("GOODSCODE", drugInfoId.ToString());
                            xw.WriteAttributeString("GOODSNAME", prodName.ToString());
                            xw.WriteAttributeString("SPEC", prodSpec.ToString());
                            xw.WriteAttributeString("PRODUCER", prodentpName.ToString());
                            xw.WriteAttributeString("USEUNIT", unit);
                            xw.WriteAttributeString("PROVIDERID", delventpCode.ToString());
                            xw.WriteAttributeString("PROVIDERNAME", delventpName.ToString());
                            xw.WriteAttributeString("SELLPRICE", hospPurcPric.ToString());
                            xw.WriteAttributeString("ITEMCODG", itemCodg.ToString());
                            xw.WriteAttributeString("ITEMNAME", itemname.ToString());
                            xw.WriteAttributeString("GOODSPACK", prodPac.ToString());
                            xw.WriteEndElement();
                        }
                        xw.Flush();
                        xw.Close();
                        String Xml = sb.ToString();
                        Xml = Xml.Replace("'", "");
                        Xml = Conn.XmlHeader + Xml;
                        ds.PT_JK_BTNCORPGOODSINFO(UserInfo.P_lsm, Xml);
                    }
                }
            }
            catch (Exception ex)
            {
                Conn.SetLog(UserInfo.Work_no + "获取常用目录" + DateTime.Now.ToString("yyyy-MM-dd") + "ERRORLOG", DateTime.Now.ToString() + ":" + ex.Message);
            }
        }

        // Token: 0x0600001E RID: 30 RVA: 0x000033A0 File Offset: 0x000015A0
        public void returngoodsCsh()
        {
            try
            {
                string rel = this.api.HttpPostWithAccessToken(Conn.HttpUrlNew, this.token.GetToken(), this.inputgoodsCsh(UserInfo.Work_no, 1, 100));
                Conn.SetLog("传入" + DateTime.Now.ToString("yyyy-MM-dd"), this.inputgoodsCsh(UserInfo.Work_no, 1, 100));
                Conn.SetLog("RETURN" + DateTime.Now.ToString("yyyy-MM-dd"), rel);
                JObject jo = JObject.Parse(rel);
                JToken output = jo["output"];
                JObject jo1 = JObject.Parse(output.ToString());
                JToken returnCode = jo1["data"];
                JObject jo2 = JObject.Parse(returnCode.ToString());
                JToken totalPageCount = jo2["totalPageCount"];
                if (totalPageCount != null)
                {
                    for (int i = 1; i <= Convert.ToInt32(totalPageCount.ToString()); i++)
                    {
                        Thread.Sleep(5000);
                        try { returngoods(i, 100); }
                        catch { }
                    }
                    //DataView();
                }
            }
            catch (Exception ex)
            {
                Conn.SetLog("ERROR" + DateTime.Now.ToString("yyyy-MM-dd"), ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            V6_Login(textBox5.Text.Trim(), "4QrcOUm6Wau+VuBX8g+IPg==");
            //MessageBox.Show(UserInfo.urltoken);
            //MessageBox.Show(UserInfo.urlnew);
            textBox6.Text = token.GetSM3HexStr();
            textBox7.Text = token.PasContent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            V6_Login(textBox5.Text.Trim(), "4QrcOUm6Wau+VuBX8g+IPg==");
            returnaddress();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            V6_Login(textBox1.Text.Trim(), textBox2.Text.Trim());
            MessageBox.Show(UserInfo.Work_no + "," + UserInfo.appkey + "," + UserInfo.appcode + "," + UserInfo.authcode);
            returnAllgoods();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
