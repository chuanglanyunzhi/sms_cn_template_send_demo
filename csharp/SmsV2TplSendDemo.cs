using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace SmsClientDemo
{
    class Program
    {
        // 账号信息（建议后续通过配置或环境变量注入）
        private const string ACCOUNT = "M122343";
        private const string PASSWORD = "******";
        private const string SEND_URL = "https://smssh.253.com/msg/sms/v2/tpl/send";

        static void Main(string[] args)
        {
            try
            {
                string timestamp = ((DateTimeOffset)DateTime.Now).ToUnixTimeSeconds().ToString();
                string nonce = Guid.NewGuid().ToString("N");

                // 构建模板参数
                var templateParams = AssembleTemplateParams();
                var jss = new JavaScriptSerializer();
                string templateParamJson = jss.Serialize(templateParams);

                // 构建请求参数
                var requestMap = new Dictionary<string, object>
                {
                    { "account", ACCOUNT },
                    { "timestamp", timestamp },
                    { "nonce", nonce },
                    { "phoneNumbers", "15200000000,15100000000" },
                    { "templateId", "1021143438" },
                    { "templateParamJson", templateParamJson },
                    { "signature", "【222】" },
                    { "report", true },
                    { "callbackUrl", "" },
                    { "uid", "test_001" },
                    { "extend", "01" }
                };

                string jsonBody = jss.Serialize(requestMap);

                // 生成签名
                string md5Password = ComputeMD5(PASSWORD);
                string signature = MakeSignature(md5Password, timestamp, nonce);

                // 发送请求
                string response = SendSmsByPost(SEND_URL, jsonBody, signature);
                Console.WriteLine("响应结果：" + response);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }
        }

        private static List<Dictionary<string, string>> AssembleTemplateParams()
        {
            var list = new List<Dictionary<string, string>>();

            var map1 = new Dictionary<string, string>
            {
                { "param1", "张1" },
                { "param2", "张2" }
            };

            var map2 = new Dictionary<string, string>
            {
                { "param1", "李1" },
                { "param2", "李2" }
            };

            list.Add(map1);
            list.Add(map2);

            return list;
        }

        private static string ComputeMD5(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private static string MakeSignature(string md5Password, string timestamp, string nonce)
        {
            string str = GenerateStr(md5Password, timestamp, nonce);
            return ComputeHmacSha256Hash(str, md5Password);
        }

        private static string GenerateStr(string md5Password, string timestamp, string nonce)
        {
            string[] array = { md5Password, timestamp, nonce };
            Array.Sort(array);
            return string.Concat(array);
        }

        private static string ComputeHmacSha256Hash(string input, string key)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private static string SendSmsByPost(string path, string postContent, string xQAHmacSignature)
        {
            var request = (HttpWebRequest)WebRequest.Create(path);
            request.Method = "POST";
            request.ContentType = "application/json; charset=UTF-8";
            request.Headers.Add("X-QA-Hmac-Signature", xQAHmacSignature);
            request.Timeout = 10000;
            request.ReadWriteTimeout = 10000;

            byte[] byteArray = Encoding.UTF8.GetBytes(postContent);
            request.ContentLength = byteArray.Length;

            using (Stream dataStream = request.GetRequestStream())
            {
                dataStream.Write(byteArray, 0, byteArray.Length);
            }

            using (var response = (HttpWebResponse)request.GetResponse())
            {
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    throw new Exception($"HTTP 请求失败，状态码：{(int)response.StatusCode}");
                }

                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
