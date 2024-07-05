using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class RequestHelper
    {
        #region 同步通过POST方式发送数据
        /// <summary>
        /// 通过POST方式发送数据
        /// </summary>
        /// <param name="Url">url</param>
        /// <param name="postDataStr">Post数据</param>
        /// <param name="cookie">Cookie容器</param>
        /// <returns></returns>
        public static string HttpPostData(string url, string fileKeyName,
                                    string filePath, NameValueCollection stringDict, ref CookieContainer cookie)
        {
            string responseContent;
            var memStream = new MemoryStream();
            var webRequest = (HttpWebRequest)WebRequest.Create(url);
            // 边界符  
            //var boundary = "---------------" + DateTime.Now.Ticks.ToString("x");
            var boundary = "------WebKitFormBoundaryyXAPf3P73nVGV1fw";

            // 边界符  
            var beginBoundary = Encoding.ASCII.GetBytes("--" + boundary + "\r\n");
            var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            // 最后的结束符  
            var endBoundary = Encoding.ASCII.GetBytes("--" + boundary + "--\r\n");

            if (cookie.Count == 0)
            {
                webRequest.CookieContainer = new CookieContainer();
                cookie = webRequest.CookieContainer;
            }
            else
            {
                webRequest.CookieContainer = cookie;
            }
            // 设置属性  
            webRequest.Method = "POST";
            webRequest.ContentType = "multipart/form-data; boundary=" + boundary;
           
            webRequest.Referer = "http://5y.lingnan.edu.cn/?rn=3dtwWC4pQ2";
            webRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/sgned-exchange;v=b3;q=0.9";
            webRequest.Headers["Upgrade-Insecure-Requests"] = "1";
            webRequest.Headers["Origin"] = "http://5y.lingnan.edu.cn";
            webRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/86.0.4240.198 Safari/537.36";
            webRequest.Headers["Cache-Control"] = "max-age=0";
            webRequest.Headers["Accept-Encoding"] = "gzip, deflate";
            webRequest.Headers["Accept-Language"] = "zh-CN,zh;q=0.9";


            // 写入文件  
            //const string filePartHeader =
            //    "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"\r\n" +
            //     "Content-Type: application/octet-stream\r\n\r\n";
            //var header = string.Format(filePartHeader, fileKeyName, filePath);
            //var headerbytes = Encoding.UTF8.GetBytes(header);

            //memStream.Write(beginBoundary, 0, beginBoundary.Length);
            //memStream.Write(headerbytes, 0, headerbytes.Length);

            var buffer = new byte[1024];
            int bytesRead; // =0  

            while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) != 0)
            {
                memStream.Write(buffer, 0, bytesRead);
            }
            var contentLine = Encoding.ASCII.GetBytes("\r\n"); memStream.Write(contentLine, 0, contentLine.Length);
            // 写入字符串的Key  
            var stringKeyHeader = "\r\n--" + boundary +
                                   "\r\nContent-Disposition: form-data; name=\"{0}\"" +
                                   "\r\n\r\n{1}\r\n";

            foreach (byte[] formitembytes in from string key in stringDict.Keys
                                             select string.Format(stringKeyHeader, key, stringDict[key])
                                                 into formitem
                                             select Encoding.UTF8.GetBytes(formitem))
            {
                memStream.Write(formitembytes, 0, formitembytes.Length);
            }

            // 写入最后的结束边界符  
            memStream.Write(endBoundary, 0, endBoundary.Length);

            webRequest.ContentLength = memStream.Length;

            var requestStream = webRequest.GetRequestStream();

            memStream.Position = 0;
            var tempBuffer = new byte[memStream.Length];
            memStream.Read(tempBuffer, 0, tempBuffer.Length);
            memStream.Close();

            requestStream.Write(tempBuffer, 0, tempBuffer.Length);
            requestStream.Close();

            var httpWebResponse = (HttpWebResponse)webRequest.GetResponse();

            using (var httpStreamReader = new StreamReader(httpWebResponse.GetResponseStream(),
                                                            Encoding.GetEncoding("utf-8")))
            {
                responseContent = httpStreamReader.ReadToEnd();
            }

            cookie = new CookieContainer();
            cookie.Add(httpWebResponse.Cookies);

            fileStream.Close();
            httpWebResponse.Close();
            webRequest.Abort();

            return responseContent;
        }
        #endregion

        #region 同步通过POST方式发送数据
        /// <summary>
        /// 通过POST方式发送数据
        /// </summary>
        /// <param name="Url">url</param>
        /// <param name="postDataStr">Post数据</param>
        /// <param name="cookie">Cookie容器</param>
        /// <returns></returns>
        public static string HttpPostDataNoCookie(string url, string fileKeyName,
                                    string filePath, NameValueCollection stringDict, CookieContainer cookie)
        {
            string responseContent;
            var memStream = new MemoryStream();
            var webRequest = (HttpWebRequest)WebRequest.Create(url);
            // 边界符  
            //var boundary = "---------------" + DateTime.Now.Ticks.ToString("x");
            var boundary = "------WebKitFormBoundaryyXAPf3P73nVGV1fw";

            // 边界符  
            var beginBoundary = Encoding.ASCII.GetBytes("--" + boundary + "\r\n");
            var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            // 最后的结束符  
            var endBoundary = Encoding.ASCII.GetBytes("--" + boundary + "--\r\n");

            if (cookie.Count == 0)
            {
                webRequest.CookieContainer = new CookieContainer();
                cookie = webRequest.CookieContainer;
            }
            else
            {
                webRequest.CookieContainer = cookie;
            }
            // 设置属性  
            webRequest.Method = "POST";
            webRequest.ContentType = "multipart/form-data; boundary=" + boundary;

            webRequest.Referer = "http://5y.lingnan.edu.cn/?rn=3dtwWC4pQ2";
            webRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/sgned-exchange;v=b3;q=0.9";
            webRequest.Headers["Upgrade-Insecure-Requests"] = "1";
            webRequest.Headers["Origin"] = "http://5y.lingnan.edu.cn";
            webRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/86.0.4240.198 Safari/537.36";
            webRequest.Headers["Cache-Control"] = "max-age=0";
            webRequest.Headers["Accept-Encoding"] = "gzip, deflate";
            webRequest.Headers["Accept-Language"] = "zh-CN,zh;q=0.9";


            // 写入文件  
            //const string filePartHeader =
            //    "Content-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"\r\n" +
            //     "Content-Type: application/octet-stream\r\n\r\n";
            //var header = string.Format(filePartHeader, fileKeyName, filePath);
            //var headerbytes = Encoding.UTF8.GetBytes(header);

            //memStream.Write(beginBoundary, 0, beginBoundary.Length);
            //memStream.Write(headerbytes, 0, headerbytes.Length);

            var buffer = new byte[1024];
            int bytesRead; // =0  

            while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) != 0)
            {
                memStream.Write(buffer, 0, bytesRead);
            }
            var contentLine = Encoding.ASCII.GetBytes("\r\n"); memStream.Write(contentLine, 0, contentLine.Length);
            // 写入字符串的Key  
            var stringKeyHeader = "\r\n--" + boundary +
                                   "\r\nContent-Disposition: form-data; name=\"{0}\"" +
                                   "\r\n\r\n{1}\r\n";

            foreach (byte[] formitembytes in from string key in stringDict.Keys
                                             select string.Format(stringKeyHeader, key, stringDict[key])
                                                 into formitem
                                             select Encoding.UTF8.GetBytes(formitem))
            {
                memStream.Write(formitembytes, 0, formitembytes.Length);
            }

            // 写入最后的结束边界符  
            memStream.Write(endBoundary, 0, endBoundary.Length);

            webRequest.ContentLength = memStream.Length;

            var requestStream = webRequest.GetRequestStream();

            memStream.Position = 0;
            var tempBuffer = new byte[memStream.Length];
            memStream.Read(tempBuffer, 0, tempBuffer.Length);
            memStream.Close();

            requestStream.Write(tempBuffer, 0, tempBuffer.Length);
            requestStream.Close();

            var httpWebResponse = (HttpWebResponse)webRequest.GetResponse();

            using (var httpStreamReader = new StreamReader(httpWebResponse.GetResponseStream(),
                                                            Encoding.GetEncoding("utf-8")))
            {
                responseContent = httpStreamReader.ReadToEnd();
            }

            fileStream.Close();
            httpWebResponse.Close();
            webRequest.Abort();

            return responseContent;
        }
        #endregion

        #region 同步通过POST方式发送数据
        /// <summary>
        /// 通过POST方式发送数据
        /// </summary>
        /// <param name="Url">url</param>
        /// <param name="postDataStr">Post数据</param>
        /// <param name="cookie">Cookie容器</param>
        /// <returns></returns>
        public static string SendDataByPost(string Url, string postDataStr, ref CookieContainer cookie,string contentType = "multipart/form-data; boundary=----WebKitFormBoundaryhSXh6joCYAyDuWTE")
        {
            try
            {
                //,string contentType
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                if (cookie.Count == 0)
                {
                    request.CookieContainer = new CookieContainer();
                    cookie = request.CookieContainer;
                }
                else
                {
                    request.CookieContainer = cookie;
                }

                request.Method = "POST";
                //request.ContentType = "application/x-www-form-urlencoded";
                request.ContentType = contentType;
                request.ContentLength = postDataStr.Length;
                Stream myRequestStream = request.GetRequestStream();
                StreamWriter myStreamWriter = new StreamWriter(myRequestStream, Encoding.GetEncoding("utf-8"));
                myStreamWriter.Write(postDataStr);
                myStreamWriter.Close();

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                Stream myResponseStream = response.GetResponseStream();
                StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
                string retString = myStreamReader.ReadToEnd();

                cookie = new CookieContainer();
                cookie.Add(response.Cookies);

                myStreamReader.Close();
                myResponseStream.Close();

                return retString;
            }catch(Exception ex)
            {
                LogHelper.SaveFile(ex.Message + ex.StackTrace);
            }
            return "";
        }
        #endregion

        #region 同步通过GET方式发送数据
        /// <summary>
        /// 通过GET方式发送数据
        /// </summary>
        /// <param name="Url">url</param>
        /// <param name="postDataStr">GET数据</param>
        /// <param name="cookie">GET容器</param>
        /// <returns></returns>
        public static string SendDataByGET(string Url, string postDataStr, ref CookieContainer cookie)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url + (postDataStr == "" ? "" : "?") + postDataStr);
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
            request.ContentType = "text/html;charset=UTF-8";

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
            string retString = myStreamReader.ReadToEnd();

            cookie = new CookieContainer();
            cookie.Add(response.Cookies);


            myStreamReader.Close();
            myResponseStream.Close();

            return retString;
        }
        #endregion


        #region 同步通过GET方式发送数据【AJAX】
        /// <summary>
        /// 通过GET方式发送数据【AJAX】
        /// </summary>
        /// <param name="Url">url</param>
        /// <param name="postDataStr">GET数据</param>
        /// <param name="cookie">GET容器</param>
        /// <returns></returns>
        public static string SendDataByGETAjax(string Url, string postDataStr, CookieContainer cookie)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url + (postDataStr == "" ? "" : "?") + postDataStr);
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
            request.ContentType = "text/html;charset=UTF-8";
            request.Headers["X-Requested-With"] = "XMLHttpRequest";
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
            string retString = myStreamReader.ReadToEnd();

            //cookie = new CookieContainer();
            //cookie.Add(response.Cookies);


            myStreamReader.Close();
            myResponseStream.Close();

            return retString;
        }
        #endregion

        ///
        /// Get请求
        /// 
        /// 
        /// 字符串
        public static string GetHtmlResponse(string url, ref CookieContainer cookie)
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
            request.ContentType = "text/html;charset=UTF-8";

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
            string retString = myStreamReader.ReadToEnd();

            cookie = new CookieContainer();
            cookie.Add(response.Cookies);


            myStreamReader.Close();
            myResponseStream.Close();

            return retString;
        }

        public static string GetHtmlResponseNoCookie(string url, CookieContainer cookie)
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
            request.ContentType = "text/html;charset=UTF-8";

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
            string retString = myStreamReader.ReadToEnd();

            myStreamReader.Close();
            myResponseStream.Close();

            return retString;
        }

        public static void DownFile(string url,string filePath, CookieContainer cookie)
        {
            try
            {
                string direct = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(direct))
                {
                    Directory.CreateDirectory(direct);
                }

                //WebRequest request = WebRequest.Create(url);

                //if (cookie.Count == 0)
                //{
                //    request.CookieContainer = new CookieContainer();
                //    cookie = request.CookieContainer;
                //}
                //else
                //{
                //    request.CookieContainer = cookie;
                //}
                //WebResponse response = request.GetResponse();
                //if (response.ContentType.ToLower().Length > 0)
                //{
                //    using (Stream reader = response.GetResponseStream())
                //    {
                //        using (FileStream writer = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write))
                //        {
                //            byte[] buffer = new byte[1024];
                //            int c = 0;
                //            while ((c = reader.Read(buffer, 0, buffer.Length)) > 0)
                //            {
                //                writer.Write(buffer, 0, c);
                //            }
                //        }
                //    }
                //}

                // 设置参数
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                if (cookie.Count == 0)
                {
                    request.CookieContainer = new CookieContainer();
                    cookie = request.CookieContainer;
                }
                else
                {
                    request.CookieContainer = cookie;
                }

                //发送请求并获取相应回应数据
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                //直到request.GetResponse()程序才开始向目标网页发送Post请求
                Stream responseStream = response.GetResponseStream();


                if(File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                //创建本地文件写入流
                Stream stream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);

                byte[] bArr = new byte[1024];
                int size = responseStream.Read(bArr, 0, (int)bArr.Length);
                while (size > 0)
                {
                    stream.Write(bArr, 0, size);
                    size = responseStream.Read(bArr, 0, (int)bArr.Length);
                }
                stream.Close();
                responseStream.Close();
            }
            catch(Exception ex)
            {
                throw new Exception("下载文件出错:" + ex.Message);
            }
        }
    }
}
