using AngleSharp.Html;
using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;
using Common;
using Model;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            //var danList = FileHelper.ReadDaAn(@"C:\Users\yutang.bai\Desktop\选择.txt");
            //var aasd = "c";


            //string html = Read(@"C:\Users\Docimax\Desktop\2021-03-19\A.html");
            //string me = "javascript:void(0)";
            //var parser = new HtmlParser();
            //IHtmlDocument daanDoc = parser.ParseDocument(html);
//
            //var f = daanDoc.QuerySelectorAll("dl").ToList()[1];
//
//
            //var f2 = f.QuerySelectorAll("li .catalog_icon img").Where(x => x.GetAttribute("alt") == "视频" && (x.GetAttribute("title") == null ? "" : x.GetAttribute("title")).Contains("未观看")).Select(x => x.ParentElement).Select(tag => tag.GetAttribute("onclick").Replace("cinfoplan(", "").Replace(")", "")).ToList();
//
            //var codes = daanDoc.QuerySelectorAll("li .catalog_icon img").Where(x => x.GetAttribute("alt") == "视频" && (x.GetAttribute("title") == null ? "" : x.GetAttribute("title")).Contains("未观看")).Select(x => x.ParentElement).Select(tag => tag.GetAttribute("onclick").Replace("cinfoplan(", "").Replace(")", "")).ToList();









            //var js = daanDoc.All.Where(x => x.GetType().ToString() == "AngleSharp.Html.Dom.HtmlScriptElement" && x.InnerHtml.Contains("var cid") && x.InnerHtml.Contains("var userid")).FirstOrDefault();

            //string str = js.InnerHtml.Substring(0,300);
            //var one = str.IndexOf("cid =");
            //var two = str.IndexOf("var unitid");

            //string cid = str.Substring(one + 5, two - one - 5).Trim().Trim(';').Trim('\'');


            //var one2 = str.IndexOf("unitid =");
            //var two2 = str.IndexOf("var userid");

            //string unitid = str.Substring(one2 + 8, two2 - one2 - 8).Trim().Trim(';').Trim('\'');

            //var one3 = str.IndexOf("userid =");
            //var two3 = str.IndexOf("var turl");

            //string userid = str.Substring(one3 + 8, two3 - one3 - 8).Trim().Trim(';').Trim('\'');

            //var one4 = str.IndexOf("turl =");
            //var two4 = str.IndexOf("$.ajax");
            //string s4 = str.Substring(one4 + 6, two4 - one4 - 6).Trim().Trim(';').Trim('\'').Replace("cid", cid).Replace("unitid", unitid).Replace("userid", userid).Replace("+","").Replace("\"", "").Replace(" ", "");

            //   NameValueCollection collection = new NameValueCollection();
            //collection.Add("lmguid", daanDoc.GetElementById("lmguid")?.GetAttribute("value"));
            //collection.Add("lmid", daanDoc.GetElementById("lmid")?.GetAttribute("value"));
            //collection.Add("kdguid", daanDoc.GetElementById("kdguid")?.GetAttribute("value"));
            //collection.Add("pano", daanDoc.GetElementById("pano")?.GetAttribute("value"));
            //collection.Add("cid", daanDoc.GetElementById("cid")?.GetAttribute("value"));
            //collection.Add("menuid", daanDoc.GetElementById("cid")?.GetAttribute("value"));
            //collection.Add("fs", daanDoc.GetElementById("fs")?.GetAttribute("value"));
            //collection.Add("curqid", daanDoc.GetElementById("curqid")?.GetAttribute("value"));
            //collection.Add("epa", daanDoc.GetElementById("epa")?.GetAttribute("value"));



            //var codes = doc.QuerySelectorAll("li .catalog_icon img").Where(x => x.GetAttribute("alt") == "视频" && (x.GetAttribute("title") == null ? "" : x.GetAttribute("title")).Contains("未观看")).Select(x=>x.ParentElement).Select(tag => tag.GetAttribute("onclick").Replace("cinfoplan(", "").Replace(")", "")).ToList();

            // var a = codes;
            // .Select(tag => tag.GetAttribute("onclick").Replace("cinfoplan(", "").Replace(")", "")).ToList();

            //for (int i = 0; i < codes.Count; i++)
            //{
            //    var item = codes[i];
            //    var split = item.Replace("'", "").Split(',');
            //}

            //List<Selector> list = new List<Selector>();
            //daanDoc.QuerySelectorAll(".rnddiv").ToList().ForEach(tag =>

            //    tag.GetElementsByTagName("div").ToList().ForEach(div => list.Add(new Selector
            //    {
            //        DaAn = div.GetElementsByTagName("label").FirstOrDefault()?.TextContent,
            //        Id = div.GetElementsByTagName("input").FirstOrDefault()?.GetAttribute("name"),
            //    }))
            //);

            //string lmguid = daanDoc.GetElementById("lmguid")?.GetAttribute("value");
            //string lmid = daanDoc.GetElementById("lmid")?.GetAttribute("value");
            //string kdguid = daanDoc.GetElementById("kdguid")?.GetAttribute("value");
            //string pano = daanDoc.GetElementById("pano")?.GetAttribute("value");
            //string cid = daanDoc.GetElementById("cid")?.GetAttribute("value");
            //string menuid = daanDoc.GetElementById("menuid")?.GetAttribute("value");
            //string fs = daanDoc.GetElementById("fs")?.GetAttribute("value");
            //string curqid = daanDoc.GetElementById("curqid")?.GetAttribute("value");
            //string epa = daanDoc.GetElementById("epa")?.GetAttribute("value");

            //var group = list.GroupBy(x=>x.Id);
            //foreach (var item in group)
            //{
            //    var aasda = item;
            //}
            //var a = 1 + 1;


            ////var hrefs = doc.QuerySelectorAll(".gdoatestbtn").Select(tag => new
            ////{
            ////    Href = tag.GetAttribute("href"),
            ////    UHref = tag.GetAttribute("uhref"),
            ////}
            ////);
            //var hrefs = doc.QuerySelectorAll(".kdtb_3 tr").Select(tag => new
            //{
            //    Success = tag.GetElementsByClassName("teststatus").FirstOrDefault().TextContent,
            //    Href = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault().GetAttribute("href"),
            //    UHref = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault().GetAttribute("uhref"),
            //});

            //var list = doc.QuerySelectorAll(".kdtb_3 tbody tr").Where(x=>x.GetAttribute("id") !=null);
            //foreach (var tag in list)
            //{
            //    var Success = tag.GetElementsByClassName("teststatus").FirstOrDefault().TextContent;
            //    var Href = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault().GetAttribute("href");
            //    var UHref = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault().GetAttribute("uhref");
            //}

            //var danList = FileHelper.ReadDaAn(@"C:\Users\yutang.bai\Desktop\选择.txt");
            //var item = danList[2];
            //List<Selector> daanList = new List<Selector>();
            //doc.QuerySelectorAll(".rnddiv").ToList().ForEach(tag =>

            //       tag.GetElementsByTagName("div").ToList().ForEach(div => daanList.Add(new Selector
            //       {
            //           DaAn = div.GetElementsByTagName("label").FirstOrDefault()?.TextContent,
            //           Id = div.GetElementsByTagName("input").FirstOrDefault()?.GetAttribute("name"),
            //           Value = div.GetElementsByTagName("input").FirstOrDefault()?.GetAttribute("value"),
            //       }))
            //   );

            //var groups = daanList.GroupBy(x => x.Id);
            //int index = 0;


            //foreach (var group in groups)
            //{
            //    bool sure = false;
            //    if (item.Count >= (index + 1))
            //    {
            //        foreach (var g in group)
            //        {
            //            if (g.DaAn.Contains(item[index]))
            //            {
            //                sure = true;

            //                break;
            //            }
            //        }
            //    }
            //    index++;
            //}

            //var asdasd = "";

            //List<string> list = new List<string>();
            //foreach (var item in hrefs)
            //{
            //    if (!string.IsNullOrEmpty(item.Href) && item.Href != me)
            //    {
            //        list.Add(item.Href);
            //    }
            //    else if (!string.IsNullOrEmpty(item.UHref) && item.UHref != me)
            //    {
            //        list.Add(item.UHref);
            //    }
            //    else
            //    {
            //        list.Add(null);
            //    }
            //}
            //list.Where(x => !string.IsNullOrEmpty(x));

            //  Console.ReadLine();
            //   }

            // 读操作
            //static string Read(string str)
            // {
            // 读取文件的源路径及其读取流
            //     string strReadFilePath = str;
            //     StreamReader srReadFile = new StreamReader(strReadFilePath);

            //     string strReadLine = "";
            // 读取流直至文件末尾结束
            //      while (!srReadFile.EndOfStream)
            //      {
            //         strReadLine += srReadFile.ReadLine(); //读取每行数据
            //    }

            // 关闭读取流文件
            //         srReadFile.Close();
            //      return strReadLine;

            var decHleper = DecDemo.decHleper("s123456");
            Console.WriteLine(decHleper);
        }
    }
}
