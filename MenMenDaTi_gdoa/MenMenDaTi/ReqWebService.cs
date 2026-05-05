using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MenMenDaTi
{
    public class ReqWebService
    {
        public static Result PostService(string url,string postDataStr)
        {
            Result result = new Result { Success = false };
            try
            {
                Uri uri = new Uri(url);
                WebRequest webRequest = WebRequest.Create(uri);
                webRequest.ContentType = "text/xml; charset=utf-8";
                webRequest.Method = "POST";
                webRequest.Timeout = 5000; // 设置超时时间为10秒
        
                using (Stream requestStream = webRequest.GetRequestStream())
                {
                    byte[] paramBytes = Encoding.UTF8.GetBytes(postDataStr);
                    requestStream.Write(paramBytes, 0, paramBytes.Length);
                }
        
                using (WebResponse webResponse = webRequest.GetResponse())
                using (StreamReader myStreamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
                {
                    string retString = myStreamReader.ReadToEnd();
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
        
    }
}
