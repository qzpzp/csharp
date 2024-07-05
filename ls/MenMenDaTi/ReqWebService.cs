using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MenMenDaTi
{
    public class ReqWebService
    {
        public static string PostService(string url,string postDataStr)
        {
            try
            {
                Uri uri = new Uri(url);
                WebRequest webRequest = WebRequest.Create(uri);
                webRequest.ContentType = "text/xml; charset=utf-8";
                webRequest.Method = "POST";
                using (Stream requestStream = webRequest.GetRequestStream())
                {
                    byte[] paramBytes = Encoding.UTF8.GetBytes(postDataStr);
                    requestStream.Write(paramBytes, 0, paramBytes.Length);
                    requestStream.Close();
                }
                string retString = string.Empty;
                //响应
                WebResponse webResponse = webRequest.GetResponse();
                using (StreamReader myStreamReader = new StreamReader(webResponse.GetResponseStream(), Encoding.UTF8))
                {
                    retString = myStreamReader.ReadToEnd();
                    myStreamReader.Close();
                }

                return retString;
            }catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
