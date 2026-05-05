using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace MenMenDaTi
{
    public class ReqWebService
    {
        public static Result PostService(string url, string postDataStr)
        {
            Result result = new Result { Success = false };
            try
            {
                Uri uri = new Uri(url);
                WebRequest webRequest = WebRequest.Create(uri);
                webRequest.ContentType = "text/xml; charset=utf-8";
                webRequest.Method = "POST";
                webRequest.Timeout = 10000; // 设置超时时间为10秒

                using (Stream requestStream = webRequest.GetRequestStream())
                {
                    byte[] paramBytes = Encoding.UTF8.GetBytes(postDataStr);
                    requestStream.Write(paramBytes, 0, paramBytes.Length);
                }

                using (WebResponse webResponse = webRequest.GetResponse())
                using (StreamReader myStreamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
                {
                    string retString = myStreamReader.ReadToEnd();
                    Console.WriteLine(retString);
                    result = new Result { Success = true, Data = retString };
                }
            }
            catch (Exception ex)
            {
                // 记录异常信息
                Console.WriteLine($"Error in PostService: {ex.Message}");
                result.ErrorMessage = ex.Message;
            }

            return result;
        }


        public static string GetTokenKeyaaa(string url)
        {
            string bkpaValue = null; // 默认情况下，bkpa 的值为 null
            try
            {
                Uri uri = new Uri(url);
                WebRequest webRequest = WebRequest.Create(uri);
                webRequest.ContentType = "application/json; charset=utf-8"; // 根据需要可以修改
                webRequest.Method = "GET"; // 设置为 GET 方法
                webRequest.Timeout = 5000; // 设置超时时间为5秒

                using (WebResponse webResponse = webRequest.GetResponse())
                using (StreamReader myStreamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
                {
                    string retString = myStreamReader.ReadToEnd();

                    // 解析 JSON 响应
                    var jsonResponse = JObject.Parse(retString);
                    bool success = jsonResponse.Value<bool>("success");

                    // 如果成功，提取 bkpa 的值
                    if (success)
                    {
                        bkpaValue = jsonResponse.Value<string>("bkpa");
                    }
                    else
                    {
                        Console.WriteLine(jsonResponse.Value<string>("msg") ?? "Unknown error");
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常信息
                Console.WriteLine($"Error in GetTokenKey: {ex.Message}");
            }

            return bkpaValue; // 返回 bkpa 的值（如果成功）或 null
        }


        public static string GetTokenKey(string url, CookieContainer cookie)
        {
            string bkpaValue = null;
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                if (cookie.Count == 0)
                {
                    request.CookieContainer = new CookieContainer();
                    cookie = request.CookieContainer;
                }
                else
                {
                    request.CookieContainer = cookie;
                }

                request.Method = "GET";
                request.ContentType = "application/json; charset=utf-8";
                request.Timeout = 5000;

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                Stream myResponseStream = response.GetResponseStream();
                StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
                string retString = myStreamReader.ReadToEnd();

                cookie = new CookieContainer();
                cookie.Add(response.Cookies);


                myStreamReader.Close();
                myResponseStream.Close();

                // 解析 JSON 响应
                var jsonResponse = JObject.Parse(retString);
                bool success = jsonResponse.Value<bool>("success");

                // 如果成功，提取 bkpa 的值
                if (success)
                {
                    bkpaValue = jsonResponse.Value<string>("bkpa");
                }
                else
                {
                    Console.WriteLine(jsonResponse.Value<string>("msg") ?? "Unknown error");
                }
            }
            catch (Exception ex)
            {
                // 记录异常信息
                Console.WriteLine($"Error in GetTokenKey: {ex.Message}");
            }

            return bkpaValue;
        }
    }
}