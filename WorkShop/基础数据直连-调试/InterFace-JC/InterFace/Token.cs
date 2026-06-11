using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterFace
{
    public class Token
    {
        public Api api = new Api();
        public string PasContent()
        {
            string cn = "{";
            cn = cn + "\"authCode\":\"" + UserInfo.authcode + "\",";
            return cn + "\"appCode\":\"" + UserInfo.appcode + "\"}";
        }
        private string XCaSignature(string request_body,String appkey)
        {
            string str = Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalSeconds).ToString();
            string text = Sm3Utils.encrytHmacSm3(str + "\n" + request_body,appkey);
            return str + ":" + text.ToUpper();
        }
        public string GetSM3HexStr()
        {
            return this.XCaSignature(this.PasContent(), UserInfo.appkey);
        }
        public string GetToken()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            dictionary.Add("x-ca-key", UserInfo.Work_no);
            dictionary.Add("x-ca-signature", this.GetSM3HexStr());
            string rel = api.HttpPostUser(Conn.HttpUrlToken, this.PasContent(), "application/json", dictionary);
            JObject jo = JObject.Parse(rel);
            JToken accessToken = jo["output"];
            JObject jo2 = JObject.Parse(accessToken.ToString());
            JToken accessTokendata = jo2["data"];
            JObject jo3 = JObject.Parse(accessTokendata.ToString());
            JToken returnCode = jo3["returnCode"];
            bool flag = returnCode.ToString() == "0";
            string result;
            if (flag)
            {
                JToken accessToken2 = jo3["accessToken"];
                result = accessToken2.ToString();
            }
            else
            {
                result = "";
            }
            return result;
        }
    }
}
