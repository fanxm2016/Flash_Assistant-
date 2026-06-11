using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace InterFace
{
    public class Api
    {
        public bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
        {
            return true;
        }

        // Token: 0x06000002 RID: 2 RVA: 0x00002064 File Offset: 0x00000264
        public string HttpPostUser(string url, string data, string contentType = "text/plain", Dictionary<string, string> paras = null)
        {
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(this.CheckValidationResult);
            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
            httpWebRequest.Method = "POST";
            bool flag = !string.IsNullOrEmpty(contentType);
            bool flag4 = flag;
            if (flag4)
            {
                httpWebRequest.ContentType = contentType;
            }
            bool flag2 = paras != null && paras.Count > 0;
            bool flag5 = flag2;
            if (flag5)
            {
                foreach (KeyValuePair<string, string> keyValuePair in paras)
                {
                    httpWebRequest.Headers.Add(keyValuePair.Key, keyValuePair.Value);
                }
            }
            httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
            bool flag3 = !string.IsNullOrEmpty(data);
            bool flag6 = flag3;
            if (flag6)
            {
                byte[] bytes = Encoding.UTF8.GetBytes(data);
                httpWebRequest.ContentLength = (long)bytes.Length;
                using (Stream requestStream = httpWebRequest.GetRequestStream())
                {
                    requestStream.Write(bytes, 0, bytes.Length);
                    requestStream.Close();
                }
            }
            string result = string.Empty;
            HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8))
            {
                result = streamReader.ReadToEnd();
                streamReader.Close();
            }
            return result;
        }

        // Token: 0x06000003 RID: 3 RVA: 0x00002200 File Offset: 0x00000400
        public string XCaSignature(string request_body)
        {
            string str = Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalSeconds).ToString();
            string text = Sm3Utils.encrytHmacSm3(str + "\n" + request_body, UserInfo.appkey);
            return str + ":" + text.ToUpper();
        }

        // Token: 0x06000004 RID: 4 RVA: 0x00002274 File Offset: 0x00000474
        public string HttpPostWithAccessToken(string url, string token, string data)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers.Add("Access-Token", token);
            request.Headers.Add("x-ca-key",UserInfo.Work_no);
            request.Headers.Add("x-ca-signature", this.XCaSignature(data));
            bool flag = !string.IsNullOrEmpty(data);
            if (flag)
            {
                byte[] payLoad = Encoding.UTF8.GetBytes(data);
                request.ContentLength = (long)payLoad.Length;
                using (Stream writer = request.GetRequestStream())
                {
                    writer.Write(payLoad, 0, payLoad.Length);
                    writer.Close();
                }
            }
            string result = string.Empty;
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                result = reader.ReadToEnd();
                reader.Close();
            }
            return result;
        }

        // Token: 0x06000005 RID: 5 RVA: 0x000023A8 File Offset: 0x000005A8
        public string HttpGetToken(string url, string UserId, string Pwd, string body)
        {
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(this.CheckValidationResult);
            Encoding encoding = Encoding.UTF8;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Accept = "application/json";
            request.ContentType = "application/json;charset=utf-8";
            byte[] buffer = encoding.GetBytes(body);
            request.Headers.Add("x-ca-key", UserId);
            request.Headers.Add("x-ca-signature", Pwd);
            request.ContentLength = (long)buffer.Length;
            request.GetRequestStream().Write(buffer, 0, buffer.Length);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string result;
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                result = reader.ReadToEnd();
            }
            return result;
        }

        // Token: 0x06000006 RID: 6 RVA: 0x00002490 File Offset: 0x00000690
        public string HttpHeadPost(string url, string token, string data)
        {
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(this.CheckValidationResult);
            Encoding encoding = Encoding.UTF8;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Accept = "application/json";
            request.ContentType = "application/json;charset=utf-8";
            byte[] buffer = encoding.GetBytes(data);
            request.Headers.Add("Access-Token", token);
            request.Headers.Add("x-ca-key",UserInfo.Work_no);
            request.Headers.Add("x-ca-signature", this.XCaSignature(data));
            request.ContentLength = (long)buffer.Length;
            request.GetRequestStream().Write(buffer, 0, buffer.Length);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string result;
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                result = reader.ReadToEnd();
            }
            return result;
        }

        // Token: 0x06000007 RID: 7 RVA: 0x00002594 File Offset: 0x00000794
        public static string HttpTokenPost(string url, string body)
        {
            Encoding encoding = Encoding.UTF8;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Accept = "application/json";
            request.ContentType = "application/json;charset=utf-8";
            byte[] buffer = encoding.GetBytes(body);
            request.ContentLength = (long)buffer.Length;
            request.GetRequestStream().Write(buffer, 0, buffer.Length);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string result;
            using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
            {
                result = reader.ReadToEnd();
            }
            return result;
        }
    }
}
