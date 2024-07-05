using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;
using Common;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace MenMenDaTi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!VerifiyUrl())
            {
                return;
            }
            string acct = this.txt_acct.Text.Trim();
            string pwd = this.txt_pwd.Text.Trim();
            string code = this.txt_code.Text.Trim();
            if (string.IsNullOrEmpty(acct))
            {
                MessageBox.Show("请输入账号");
                return;
            }
            if (string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("请输入密码");
                return;
            }
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("请输入验证码");
                return;
            }
            Login(acct, pwd, code);
        }

        //string baseUrl = "http://5y.lingnan.edu.cn";
        //string indexUrl = "http://5y.lingnan.edu.cn/?rn=KKajNTrYH5";
        //string postUrl = "http://5y.lingnan.edu.cn/User/Logining?rnd=KWNweTDzmWh2";
        //string codeUrl = "http://5y.lingnan.edu.cn/User/VerificationCode";

        string baseUrl = "";
        string indexUrl = "/?rn=KKajNTrYH5";
        string postUrl = "/User/Logining?rnd=KWNweTDzmWh2";
        string codeUrl = "/User/VerificationCode";


        CookieContainer cookie = new CookieContainer();

        private void btn_code_Click(object sender, EventArgs e)
        {
            GetCodeImg();
        }

        // 校验url
        private bool VerifiyUrl()
        {
            try
            {
                this.baseUrl = txt_host.Text.Trim();
                if (!baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !baseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    baseUrl = "http://" + baseUrl;
                }
                Uri uri = new Uri(baseUrl);
                if (uri == null || string.IsNullOrEmpty(uri.Host))
                {
                    MessageBox.Show("请输入正确域名!如  http://www.baidu.com");
                    return false;
                }
                baseUrl = uri.Scheme + "://" + uri.Authority;
                txt_host.Text = baseUrl;
            }
            catch
            {
                MessageBox.Show("请输入正确域名!如  http://www.baidu.com");
                return false;
            }
            return true;
        }
        // 获取验证码
        private void GetCodeImg()
        {
            if (!VerifiyUrl())
            {
                return;
            }

            RequestHelper.GetHtmlResponse(baseUrl + indexUrl, ref cookie);
          

            string path = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Img\\" + Guid.NewGuid().ToString("N") + ".jpg");
            RequestHelper.DownFile(baseUrl + codeUrl, path, cookie);
            if (File.Exists(path))
            {
                pictureBox1.Image = Image.FromFile(path).Clone() as Image;
            }

        }

        // 登录
        string myacct = string.Empty;
        private void Login(string acct, string pwd, string code)
        {
            string baseUserid = DecDemo.decHleper(acct);
            string baseupw = DecDemo.decHleper(pwd);
            
            myacct = acct;
            NameValueCollection collection = new NameValueCollection();
            collection.Add("loginshu", "6");
            collection.Add("baseupw", baseupw);
            collection.Add("baseUserid", baseUserid);
            collection.Add("userid", "");
            collection.Add("userpw", "");
            collection.Add("valificode", code);
            collection.Add("localtime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            string imgPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "a.bmp");

            string html = RequestHelper.HttpPostData(baseUrl + postUrl, "a.bmp", imgPath, collection, ref cookie);

            ShowLog("【登录返回】" + html);
        }

        private void ShowLog(string strInPut)
        {
            try
            {
                txt_log.AppendText(strInPut + "\r\n");
            }
            catch
            {
                MessageBox.Show("写文件错误！");
            }
        }
        // 清空控制台
        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_log.Clear();
        }



        private void btn_answer_Click(object sender, EventArgs e)
        {
            if (!VerifiyUrl())
            {
                return;
            }



            string centerUrl = baseUrl + "/Shiti/TestCenter?rnd=mEn7HPSSFHJr&_=1617203684698";

            var centerHtml = RequestHelper.SendDataByGETAjax(centerUrl, "", cookie);

            string datiUrl = baseUrl + GetCourseCatalogUrl(centerHtml);

            if (string.IsNullOrEmpty(datiUrl))
            {
                MessageBox.Show("未获取到测试Url");
                return;
            }
            ShowLog("【视频URL】" + datiUrl);

            //string datiUrl2 = baseUrl + "/PublicHtml/CoureStudyLm/000014/Plan/105790_000014_admin_Test.html?_=1617033115812";

            var html = RequestHelper.SendDataByGETAjax(datiUrl, "", cookie);
            var parser = new HtmlParser();
            IHtmlDocument doc = parser.ParseDocument(html);
            string javaScriptVoid = "void(0)";
            var hrefs = doc.QuerySelectorAll(".kdtb_3 tbody tr").Where(x => x.GetAttribute("id") != null).Select(tag => new
            {
                Success = tag.GetElementsByClassName("teststatus").FirstOrDefault()?.TextContent,
                Href = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("href"),
                UHref = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("uhref"),
            });

            ShowLog("收集到【" + hrefs.Count() + "】道题");


            List<string> list = new List<string>();
            foreach (var item in hrefs)
            {
                if (item.Success != "通过")
                {
                    if (!string.IsNullOrEmpty(item.UHref) && !item.UHref.Contains(javaScriptVoid))
                    {
                        list.Add(item.UHref);
                    }
                    else if (!string.IsNullOrEmpty(item.Href) && !item.Href.Contains(javaScriptVoid))
                    {
                        list.Add(item.Href);
                    }
                }
                else
                {
                    list.Add(null);
                }
            }
            ShowLog("共获取到【" + list.Count + "】道题");

            foreach (var item in list)
            {
                
                //if (list[item.Key - 1].StartsWith("/") || list[item.Key - 1].StartsWith("\\"))
                //{
                //    url = baseUrl + list[item.Key - 1];
                //}
                //ShowLog("【" + item.Key + "题】地址" + url);
                //var datiHtml = RequestHelper.GetHtmlResponseNoCookie(url, cookie);

                //IHtmlDocument daanDoc = parser.ParseDocument(datiHtml);

                //List<Selector> daanList = new List<Selector>();
                //daanDoc.QuerySelectorAll(".rnddiv").ToList().ForEach(tag =>

                //    tag.GetElementsByTagName("div").ToList().ForEach(div => daanList.Add(new Selector
                //    {
                //        DaAn = div.GetElementsByTagName("label").FirstOrDefault()?.TextContent,
                //        Id = div.GetElementsByTagName("input").FirstOrDefault()?.GetAttribute("name"),
                //        Value = div.GetElementsByTagName("input").FirstOrDefault()?.GetAttribute("value"),
                //    }))
                //);


                //NameValueCollection collection = new NameValueCollection();
                //collection.Add("lmguid", daanDoc.GetElementById("lmguid")?.GetAttribute("value"));
                //collection.Add("lmid", daanDoc.GetElementById("lmid")?.GetAttribute("value"));
                //collection.Add("kdguid", daanDoc.GetElementById("kdguid")?.GetAttribute("value"));
                //collection.Add("pano", daanDoc.GetElementById("pano")?.GetAttribute("value"));
                //collection.Add("cid", daanDoc.GetElementById("cid")?.GetAttribute("value"));
                //collection.Add("menuid", daanDoc.GetElementById("cid")?.GetAttribute("value"));
                //collection.Add("fs", daanDoc.GetElementById("fs")?.GetAttribute("value"));
                //collection.Add("curqid", daanDoc.GetElementById("curqid")?.GetAttribute("value"));
                //collection.Add("epa", daanDoc.GetElementById("epa")?.GetAttribute("value"));
                
             
                //var groups = daanList.GroupBy(x => x.Id);
                //int index = 0;


                //ShowLog("题数量" + groups.Count());
                //ShowLog("答案数量" + item.Value.Count());

                //foreach (var group in groups)
                //{
                //    bool sure = false;
                //    if (item.Value.Count >= (index + 1))
                //    {
                //        ShowLog("进入判断...");
                //        foreach (var g in group)
                //        {
                //            ShowLog("g.DaAn   " + g.DaAn);
                //            ShowLog("item.Value[index]   " + item.Value[index]);
                //            if (g.DaAn.Contains(item.Value[index]))
                //            {
                //                ShowLog("第【" + index + "】题 Id" + g.Id + " 答案" + g.Value);
                //                sure = true;
                //                collection.Add(g.Id, g.Value);
                //                break;
                //            }
                //        }
                //    }
                //    index++;
                //}

                //string postStr = JsonConvert.SerializeObject(collection);
                //ShowLog("【交卷参数】" + postStr);

                //string jiaoJuanUrl = baseUrl + "/TCenter/UpScore";

                //string imgPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "a.bmp");
                //string jiaoJuanHtml = RequestHelper.HttpPostDataNoCookie(jiaoJuanUrl, "a.bmp", imgPath, collection, cookie);
                //ShowLog("第【" + item.Key + "】交卷返回" + jiaoJuanHtml);

                //int.TryParse(textBox2.Text.Trim(), out int sleep);
                //int.TryParse(textBox3.Text.Trim(), out int sleep2);
                //if (sleep < 10)
                //{
                //    sleep = 10;
                //}

                //if (sleep2 < 30)
                //{
                //    sleep2 = 30;
                //}
                //Random rd = new Random();
                //Thread.Sleep(rd.Next(sleep, sleep2) * 1000);
            }
        }


        private string GetCourseCatalogUrl(string html)
        {
            var parser = new HtmlParser();
            IHtmlDocument doc = parser.ParseDocument(html);
            var js = doc.All.Where(x => x.GetType().ToString() == "AngleSharp.Html.Dom.HtmlScriptElement" && x.InnerHtml.Contains("var cid") && x.InnerHtml.Contains("var userid")).FirstOrDefault();

            if (string.IsNullOrEmpty(js.InnerHtml))
            {
                ShowLog("【CourseCatalogUrl】未获取到数据");
                return string.Empty;
            }

            string str = js.InnerHtml.Substring(0, 500);
            var one = str.IndexOf("cid =");
            var two = str.IndexOf("var unitid");

            string cid = str.Substring(one + 5, two - one - 5).Trim().Trim(';').Trim('\'');


            var one2 = str.IndexOf("unitid =");
            var two2 = str.IndexOf("var userid");

            string unitid = str.Substring(one2 + 8, two2 - one2 - 8).Trim().Trim(';').Trim('\'');

            var one3 = str.IndexOf("userid =");
            var two3 = str.IndexOf("var turl");

            string userid = str.Substring(one3 + 8, two3 - one3 - 8).Trim().Trim(';').Trim('\'');

            var one4 = str.IndexOf("turl =");
            var two4 = str.IndexOf("$.ajax");
            string url = str.Substring(one4 + 6, two4 - one4 - 6).Trim().Trim(';').Trim('\'').Replace("cid", cid).Replace("unitid", unitid).Replace("userid", userid).Replace("+", "").Replace("\"", "").Replace(" ", "").Replace("//alert(turl=turl)", "").Replace(";", "").Replace("\n", ""); ;

            return url;
        }

        // 处理视频
        private void button2_Click(object sender, EventArgs e)
        {

            if (!VerifiyUrl())
            {
                return;
            }


            string courseUrl = baseUrl + "/Shiti/CourseCatalog?rnd=mEn7HPSSFHJr&_=1617203684698";

            var courseHtml = RequestHelper.SendDataByGETAjax(courseUrl, "", cookie);
            string shipinUrl = baseUrl + GetCourseCatalogUrl(courseHtml);
            if (string.IsNullOrEmpty(shipinUrl))
            {
                MessageBox.Show("未获取到视频Url");
                return;
            }
            ShowLog("【视频URL】" + shipinUrl);

            var shipinHtml = RequestHelper.SendDataByGETAjax(shipinUrl, "", cookie);

            var parser = new HtmlParser();
            IHtmlDocument shipinDoc = parser.ParseDocument(shipinHtml);

            List<string> codes = new List<string>();

            codes = shipinDoc.QuerySelectorAll("li .catalog_icon img").Where(x => x.GetAttribute("alt") == "视频" && (x.GetAttribute("title") == null ? "" : x.GetAttribute("title")).Contains("未观看")).Select(x => x.ParentElement).Select(tag => tag.GetAttribute("onclick").Replace("cinfoplan(", "").Replace(")", "")).ToList();
            

            string shipinDataUrl = baseUrl + "/TCenter/UScoreCStudy?rnd=EBbBiDK4fTpP&_=1617027497176";

            var dataHtml = RequestHelper.SendDataByGETAjax(shipinDataUrl, "", cookie);

            var shiPinList = JsonConvert.DeserializeObject<ShiPin>(dataHtml);
            if (shiPinList == null)
            {
                ShowLog("未获取到视频数据");
                return;
            }

            for (int i = 0; i < codes.Count; i++)
            {
                var item = codes[i];
                var split = item.Replace("'", "").Split(',');

                var video = shiPinList.uslist.Where(x => x.lmguid == split[0] && x.usvlst.Select(u => u.videolabel).Contains(split[1])).FirstOrDefault();

                if (video != null)
                {
                    ShowLog("第【" + i + "】个视频已观看");
                    continue;
                }

                for (int j = 0; j < 5; j++)
                {
                    var jilu = RequestHelper.GetHtmlResponseNoCookie(baseUrl + "/Statistics/update_CourseExamUScore_videoviewshu?lmguid=" + split[0] + "&&lmid=3&rnd=TJHwEDWkPBt2&_=1617019259077", cookie);
                    Thread.Sleep(100);
                }

                var shipin = RequestHelper.GetHtmlResponseNoCookie(baseUrl + "/Statistics/update_CourseExamUScore_videotimeshu?videolabel=" + split[1] + "&&alltime=733&&curtviewime=733&&curtime=733&&lmguid=" + split[0] + "&&videorate=undefined&&lmid=3&rnd=M7cxcJiDRA4b&_=1617019270086", cookie);
                Thread.Sleep(100);
                ShowLog("第【" + i + "】刷视频返回" + shipin);
            }

            ShowLog("已经刷完所有视频了...");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //txt_acct.Text = "201915524134";
            //txt_pwd.Text = "159asd0.";
        }

        private void btn_confirm_Click(object sender, EventArgs e)
        {
            this.baseUrl = txt_host.Text.Trim();
            VerifiyUrl();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!VerifiyUrl())
            {
                return;
            }
            string foldPath = string.Empty;

            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "请选择操作题路径";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                foldPath = dialog.SelectedPath;
            }

            if (string.IsNullOrEmpty(foldPath))
            {
                MessageBox.Show("请选择文件夹");
                return;
            }


            string centerUrl = baseUrl + "/Shiti/TestCenter?rnd=mEn7HPSSFHJr&_=1617203684698";

            var centerHtml = RequestHelper.SendDataByGETAjax(centerUrl, "", cookie);

            string datiUrl = baseUrl + GetCourseCatalogUrl(centerHtml);

            if (string.IsNullOrEmpty(datiUrl))
            {
                MessageBox.Show("未获取到测试Url");
                return;
            }
            ShowLog("【视频URL】" + datiUrl);

            //string datiUrl2 = baseUrl + "/PublicHtml/CoureStudyLm/000014/Plan/105790_000014_admin_Test.html?_=1617033115812";

            var html = RequestHelper.SendDataByGETAjax(datiUrl, "", cookie);
            var parser = new HtmlParser();
            IHtmlDocument doc = parser.ParseDocument(html);
            string javaScriptVoid = "void(0)";
            var hrefs = doc.QuerySelectorAll(".kdtb_3 tbody tr").Where(x => x.GetAttribute("id") != null).Select(tag => new
            {
                Success = tag.GetElementsByClassName("teststatus").FirstOrDefault()?.TextContent,
                Href = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("href"),
                UHref = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("uhref"),
                Spa = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("spa"),
                Num = tag.GetElementsByTagName("td").FirstOrDefault()?.TextContent,
                Path = ""
            });

            ShowLog("收集到【" + hrefs.Count() + "】道题");

            var ds = Directory.GetDirectories(foldPath, "*", SearchOption.AllDirectories);

            ShowLog("收集到【" + ds.Count() + "】个操作题答案");

            Dictionary<string, string> names = new Dictionary<string, string>();
            for (int i = 0; i < ds.Count(); i++)
            {
                var array = ds[i].Split('\\');
                var name = array[array.Length - 1];
                names.Add(name, ds[i]);
            }
            var ti = hrefs.ToList();
            for (int i = 0; i < ti.Count; i++)
            {
                if (!names.Any(x => x.Key == ti[i].Num))
                {
                    ti[i] = null;
                }
            }
            ti = ti.Where(x => x != null).ToList();
            ShowLog("匹配到【" + ti.Count + "】个操作题");


            string siteUrl = "http://5y.lingnan.edu.cn/TCenter/SiteUrl?uspa={0}&lpa={1}&rnd=4RD3cz26XZip&_={2}";

            string lpa = "qD6J%2FRiJhiLkbsGzgdQVGApUAFDaqU%2BB01iIJnmBRK2hUXn6l2%2FRbcIrRHS4IOUHK4SWIwDpvvxzomcK3PMtQCTcTaxBlC8BeayWRh5qpPXtcGJGk4JgtNm3bapsHfPUzM6BzXZPgrab1uS1eTvIXhatxP%2FglBzspmme%2BknTSnazNemvDK%2BaIid%2BMw2ZEsP1UMwqIXgRW1YocFtQbI41OrzWQbL0G2Wt1IfP14XpnFDITVDIt73%2FgS%2BtoaDAerZv6kuf2inKCAt0%2BiPwQFnzcQ%3D%3D";
            foreach (var item in ti)
            {
                string url = string.Format(siteUrl, item.Spa, lpa, CommonHelper.ToUnixTimeStamp13(DateTime.Now));

                var siteHtml = RequestHelper.SendDataByGETAjax(url, "", cookie);

                //ShowLog("siteHtml【】:" + siteHtml);

                var uspa = JsonConvert.DeserializeObject<Uspa>(siteHtml);


                string scoreXml = names[item.Num] + "/CabTemp/" + "testscore.xml";

                if (!File.Exists(scoreXml))
                {
                    string deUrl = CaozuoHelper.Decode("85213800", uspa.spa.TrimEnd(new char[0]));
                    var array = deUrl.Split('▲');
                    string downUrl = array[0].Replace("●", "").Replace("/3/", "//exam/000014/Test/3/") + ".cab";

                    string filePath = names[item.Num] + "/" + item.Num + ".cab";
                    RequestHelper.DownFile(downUrl, filePath, cookie);
                    if (!File.Exists(filePath))
                    {
                        MessageBox.Show(item.Num + "文件下载失败");
                        continue;
                    }

                    Cab cab = new Cab(names[item.Num]);
                    cab.CabFileName = filePath;
                    cab.ExpandCab(out string errorStr);
                    if (!string.IsNullOrEmpty(errorStr))
                    {
                        MessageBox.Show(errorStr);
                        continue;
                    }


                    if (!File.Exists(scoreXml))
                    {
                        MessageBox.Show("未找到对应文件");
                        continue;
                    }
                }

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(scoreXml);

                XmlElement element = (XmlElement)xmlDoc.SelectSingleNode("kaoshi");
                element.SetAttribute("vision", "1.1.96.2");
                element.SetAttribute("isgaijuan", "1");
                element.SetAttribute("stuid", myacct);


                var scores = element.SelectNodes("score");

                Random rd3 = new Random();
                Random rd2 = new Random();
                Random rd4 = new Random();
                for (int i = 0; i < scores.Count; i++)
                {
                    XmlElement score = (XmlElement)scores[i];
                    string st_fs = score.GetAttribute("st_fs");

                    if (st_fs == "5")
                    {
                        var num3 = rd3.Next(1, 11);
                        if (num3 ==5)
                        {
                            var num = rd2.Next(1, 4);
                            var num4 = rd4.Next(10, 100);
                            score.SetAttribute("stud_fs", num.ToString() + "." + num4.ToString());
                        }
                        else
                        {
                            score.SetAttribute("stud_fs", st_fs);
                        }
                    }
                    else
                    {
                        score.SetAttribute("stud_fs", st_fs);
                    }
                }

                string outXml = string.Empty;
                using (var stringWriter = new StringWriter())
                using (var xmlTextWriter = XmlWriter.Create(stringWriter))
                {
                    xmlDoc.WriteTo(xmlTextWriter);
                    xmlTextWriter.Flush();
                    outXml = stringWriter.GetStringBuilder().ToString();
                }

                if (string.IsNullOrEmpty(outXml))
                {
                    MessageBox.Show("outXml为空");
                    continue;
                }

                string encodeData = CommonHelper.ToBase64(outXml);

                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("CMD", "80001");
                dic.Add("TM", "2");
                dic.Add("LID", "");
                dic.Add("A", uspa.uspa);
                dic.Add("B", "True");
                dic.Add("C", "");

                UrlParaModel urlPara = new UrlParaModel();
                string postPa = urlPara.GetPA(dic);



                string postXml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><TransFile xmlns=\"http://tempuri.org/\"><data>{0}</data><pa>{1}</pa></TransFile></soap:Body></soap:Envelope>";

                string postData = string.Format(postXml, encodeData, postPa);


                //ShowLog("postData【】:" + postData);

                string resp = ReqWebService.PostService("http://202.192.128.102/GdoaWService.asmx", postData);

                //ShowLog("resp【】:" + resp);


                //XmlDocument xmlDocResp = new XmlDocument();
                //xmlDocResp.LoadXml(resp);
                if (resp.Contains("true"))
                {
                    ShowLog("答题成功");
                }
                else
                {
                    ShowLog("答题失败" + resp);
                }

                int.TryParse(textBox2.Text.Trim(), out int sleep);
                int.TryParse(textBox3.Text.Trim(), out int sleep2);
                if (sleep < 10)
                {
                    sleep = 10;
                }

                if (sleep2 < 30)
                {
                    sleep2 = 30;
                }
                Random rd = new Random();
                Thread.Sleep(rd.Next(sleep, sleep2) * 1000);
            }
        }

        private void txt_acct_TextChanged(object sender, EventArgs e)
        {
            throw new System.NotImplementedException();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new System.NotImplementedException();
        }

        private void txt_host_TextChanged(object sender, EventArgs e)
        {
            throw new System.NotImplementedException();
        }



        private void txt_acct_TextChanged_1(object sender, EventArgs e)
        {
            throw new System.NotImplementedException();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

       
    }
}
