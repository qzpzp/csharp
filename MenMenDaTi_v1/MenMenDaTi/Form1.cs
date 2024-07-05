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


        private bool VerifiyUrl()
        {
            try
            {
                this.baseUrl = txt_host.Text.Trim();
                if (!baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                    !baseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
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

        private void GetCodeImg()
        {
            if (!VerifiyUrl())
            {
                return;
            }

            RequestHelper.GetHtmlResponse(baseUrl + indexUrl, ref cookie);


            string path = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory,
                "Img\\" + Guid.NewGuid().ToString("N") + ".jpg");
            RequestHelper.DownFile(baseUrl + codeUrl, path, cookie);
            if (File.Exists(path))
            {
                pictureBox1.Image = Image.FromFile(path).Clone() as Image;
            }

        }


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

            //ShowLog("账号:"+ baseUserid + "   密码:"+ baseupw);

            string imgPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "a.bmp");

            string html = RequestHelper.HttpPostData(baseUrl + postUrl, "a.bmp", imgPath, collection, ref cookie);

            //Uri url = new Uri(baseUrl);
            //var cookies = cookie.GetCookies(url);
            //if (cookies == null || cookies.Count == 0)
            //{
            //    ShowLog("【Resp】无cookie \r\n");
            //    return;
            //}
            //foreach (Cookie item in cookies)
            //{
            //    ShowLog("【Resp】" + item.Name + "   " + item.Value + "\r\n");
            //}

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

            if (string.IsNullOrEmpty(DaAnPath))
            {
                MessageBox.Show("请选择答案！");
                return;
            }


            string centerUrl = baseUrl + "/Shiti/TestCenter?rnd=mEn7HPSSFHJr&_=1617203684698";

            var centerHtml = RequestHelper.SendDataByGETAjax(centerUrl, "", cookie);
            var urls = GetCourseCatalogUrls(centerHtml);
            string cid = urls["cid"];
            string unitid = urls["unitid"];
            string userid = urls["userid"];
            string urlGetCourse = urls["url"];
            string datiUrl = baseUrl + urlGetCourse;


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
            var hrefs = doc.QuerySelectorAll(".kdtb_3 tbody tr").Where(x => x.GetAttribute("id") != null).Select(tag =>
                new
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

            var danList = FileHelper.ReadDaAn(DaAnPath);

            ShowLog("共获取到【" + danList.Count + "】道答案");
            ShowLog("共获取到【" + list.Count + "】道题");

            foreach (var item in danList)
            {
                ShowLog("【第" + item.Key + "题】");
                if (list.Count < item.Key)
                {
                    break;
                }

                if (list[item.Key - 1] == null)
                {
                    continue;
                }

                string url = list[item.Key - 1];
                if (string.IsNullOrEmpty(url))
                {
                    ShowLog("【" + item.Key + "】已通过");
                    return;
                }


                if (list[item.Key - 1].StartsWith("/") || list[item.Key - 1].StartsWith("\\"))
                {
                    url = baseUrl + list[item.Key - 1];
                }

                ShowLog("【" + item.Key + "题】地址" + url);
                var datiHtml = RequestHelper.GetHtmlResponseNoCookie(url, cookie);

                IHtmlDocument daanDoc = parser.ParseDocument(datiHtml);

                List<Selector> daanList = new List<Selector>();
                daanDoc.QuerySelectorAll(".rnddiv").ToList().ForEach(tag =>

                    tag.GetElementsByTagName("div").ToList().ForEach(div => daanList.Add(new Selector
                    {
                        DaAn = div.GetElementsByTagName("label").FirstOrDefault()?.TextContent,
                        Id = div.GetElementsByTagName("input").FirstOrDefault()?.GetAttribute("name"),
                        Value = div.GetElementsByTagName("input").FirstOrDefault()?.GetAttribute("value"),
                    }))
                );


                NameValueCollection collection = new NameValueCollection();
                collection.Add("lmguid", daanDoc.GetElementById("lmguid")?.GetAttribute("value"));
                collection.Add("lmid", daanDoc.GetElementById("lmid")?.GetAttribute("value"));
                collection.Add("kdguid", daanDoc.GetElementById("kdguid")?.GetAttribute("value"));
                collection.Add("pano", daanDoc.GetElementById("pano")?.GetAttribute("value"));
                collection.Add("cid", daanDoc.GetElementById("cid")?.GetAttribute("value"));
                collection.Add("menuid", daanDoc.GetElementById("cid")?.GetAttribute("value"));
                collection.Add("fs", daanDoc.GetElementById("fs")?.GetAttribute("value"));
                collection.Add("curqid", daanDoc.GetElementById("curqid")?.GetAttribute("value"));
                collection.Add("epa", daanDoc.GetElementById("epa")?.GetAttribute("value"));


                var groups = daanList.GroupBy(x => x.Id);
                int index = 0;


                ShowLog("题数量" + groups.Count());
                ShowLog("答案数量" + item.Value.Count());

                foreach (var group in groups)
                {
                    bool sure = false;
                    if (item.Value.Count >= (index + 1))
                    {
                        ShowLog("进入判断...");
                        foreach (var g in group)
                        {
                            ShowLog("g.DaAn   " + g.DaAn);
                            ShowLog("item.Value[index]   " + item.Value[index]);
                            if (g.DaAn.Contains(item.Value[index]))
                            {
                                ShowLog("第【" + index + "】题 Id" + g.Id + " 答案" + g.Value);
                                sure = true;
                                collection.Add(g.Id, g.Value);
                                break;
                            }
                        }
                    }

                    index++;
                }

                string postStr = JsonConvert.SerializeObject(collection);
                ShowLog("【交卷参数】" + postStr);

                string jiaoJuanUrl = baseUrl + "/TCenter/UpScore";

                string imgPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "a.bmp");
                string jiaoJuanHtml =
                    RequestHelper.HttpPostDataNoCookie(jiaoJuanUrl, "a.bmp", imgPath, collection, cookie);
                ShowLog("第【" + item.Key + "】交卷返回" + jiaoJuanHtml);
                
            }
        }

        string DaAnPath = "";

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false; //该值确定是否可以选择多个文件
            dialog.Title = "请选择答案文本";
            dialog.Filter = "所有文件(*.txt)|*.txt";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                DaAnPath = dialog.FileName;
            }
        }

        public Dictionary<string, string> GetCourseCatalogUrls(string html)
        {
            var result = new Dictionary<string, string>();
            var parser = new HtmlParser();

            using (var doc = parser.ParseDocument(html))
            {
                var js = doc.All.FirstOrDefault(x =>
                    x.GetType().ToString() == "AngleSharp.Html.Dom.HtmlScriptElement" &&
                    x.InnerHtml.Contains("var cid") && x.InnerHtml.Contains("var userid"));

                if (js == null || string.IsNullOrEmpty(js.InnerHtml))
                {
                    ShowLog("【CourseCatalogUrl】未获取到数据");
                    return result;
                }

                string str = js.InnerHtml.Substring(0, 500);

                int one = str.IndexOf("cid =");
                int two = str.IndexOf("var unitid");
                string cid = str.Substring(one + 5, two - one - 5).Trim().Trim(';').Trim('\'');

                int one2 = str.IndexOf("unitid =");
                int two2 = str.IndexOf("var userid");
                string unitid = str.Substring(one2 + 8, two2 - one2 - 8).Trim().Trim(';').Trim('\'');

                int one3 = str.IndexOf("userid =");
                int two3 = str.IndexOf("var turl");
                string userid = str.Substring(one3 + 8, two3 - one3 - 8).Trim().Trim(';').Trim('\'');

                int one4 = str.IndexOf("turl =");
                int two4 = str.IndexOf("$.ajax");
                string url = str.Substring(one4 + 6, two4 - one4 - 6).Trim().Trim(';').Trim('\'').Replace("cid", cid)
                    .Replace("unitid", unitid).Replace("userid", userid).Replace("+", "").Replace("\"", "")
                    .Replace(" ", "").Replace("//alert(turl=turl)", "").Replace(";", "").Replace("\n", "");

                result["cid"] = cid;
                result["unitid"] = unitid;
                result["userid"] = userid;
                result["url"] = url;
            }

            return result;
        }

        /* private string GetCourseCatalogUrl(string html)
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
         }*/


        private void button2_Click(object sender, EventArgs e)
        {

            if (!VerifiyUrl())
            {
                return;
            }

            int.TryParse(txt_module.Text, out int ModuleId);

            string courseUrl = baseUrl + "/Shiti/CourseCatalog?rnd=mEn7HPSSFHJr&_=1617203684698";
            //string courseUrl = baseUrl + "/CCenter/StudyManager?id=2";
            // 获取 cid unitid userid turl

            var courseHtml = RequestHelper.SendDataByGETAjax(courseUrl, "", cookie);
            // turl = /PublicHtml/CoureStudyLm/cid/Plan/unitid_cid_userid_Study.html
            // shipinUrl = http://5y.lingnan.edu.cn/PublicHtml/CoureStudyLm/201614/Plan/000000_201614_gdoa_Study.html
            var urls = GetCourseCatalogUrls(courseHtml);
            string cid = urls["cid"];
            string unitid = urls["unitid"];
            string userid = urls["userid"];
            string urlGetCourse = urls["url"];
            string shipinUrl = baseUrl + urlGetCourse;


            if (string.IsNullOrEmpty(shipinUrl))
            {
                MessageBox.Show("未获取到视频Url");
                return;
            }

            ShowLog("【视频URL】" + shipinUrl);

            // 获取 网页源代码 取出 点击元素
            var shipinHtml = RequestHelper.SendDataByGETAjax(shipinUrl, "", cookie);

            var parser = new HtmlParser();
            IHtmlDocument shipinDoc = parser.ParseDocument(shipinHtml);

            List<Selector> daanList = new List<Selector>();

            List<string> codes = new List<string>();
            if (ModuleId > 0)
            {
                var f = shipinDoc.QuerySelectorAll("dl").ToList()[ModuleId - 1];

                codes = f.QuerySelectorAll("li .catalog_icon img")
                    .Where(x => x.GetAttribute("alt") == "视频" &&
                                (x.GetAttribute("title") == null ? "" : x.GetAttribute("title")).Contains("未观看"))
                    .Select(x => x.ParentElement)
                    .Select(tag => tag.GetAttribute("onclick").Replace("cinfoplan(", "").Replace(")", "")).ToList();
            }
            else
            {
                // 获取 onclick="cinfoplan('CS0000002016141385178262212317184','09C4B4716474F5FC13130B7BD8801CE3050BC36B5F529AD8') 
                // 解析 取出 'CS0000002016141385178262212317184,09C4B4716474F5FC13130B7BD8801CE3050BC36B5F529AD8'
                codes = shipinDoc.QuerySelectorAll("li .catalog_icon img")
                    .Where(x => x.GetAttribute("alt") == "视频" &&
                                (x.GetAttribute("title") == null ? "" : x.GetAttribute("title")).Contains("未观看"))
                    .Select(x => x.ParentElement)
                    .Select(tag => tag.GetAttribute("onclick").Replace("cinfoplan(", "").Replace(")", "")).ToList();
            }

            string shipinDataUrl = baseUrl + "/TCenter/UScoreCStudy?rnd=EBbBiDK4fTpP&_=1617027497176";

            // 获取完成状态列表
            /*{
            "username": "",
                "lmid": 3,
                "lmguid": "CS0000002016141136078247952519168",
                "submitshu": 1,
                "testscore": 100,
                "examfs": 5,
                "studfs": 5,
                "videorate": 100,
                "testdate": "2024-04-11 17:47:39",
                "usvlst": [
            {
                "videolabel": "09C4B4716474F5FC13130B7BD8801CE3669CC3D867D95B75",
                    "videorate": 100
            }
                ]
        },
        {
            "username": "",
                "lmid": 3,
                "lmguid": "CS0000002016141136078248015433728",
                "submitshu": 1,
                "testscore": 100,
                "examfs": 2,
                "studfs": 2,
                "videorate": 0,
                "testdate": "2024-04-11 17:48:05",
                "usvlst": []
        },
             */
            // 完成的元素 usvlst 有  "videolabel": "09C4B4716474F5FC13130B7BD8801CE3669CC3D867D95B75", "videorate": 100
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

                var video = shiPinList.uslist
                    .Where(x => x.lmguid == split[0] && x.usvlst.Select(u => u.videolabel).Contains(split[1]))
                    .FirstOrDefault();

                if (video != null)
                {
                    ShowLog("第【" + i + "】个视频已观看");
                    continue;
                }

                //http://5y.lingnan.edu.cn/LearnPath/update_CourseExamUScore_nodeviewshu?lmguid=CS0000002016141385178262212317184&&lmid=3&rnd=6zsdeAwBz5rR&_=1715347167941
                // {"success":true,"bkpa":"","msg":"捕捉学习轨迹成功"}
                var xuexiguiji = RequestHelper.GetHtmlResponseNoCookie(
                    baseUrl + "/LearnPath/update_CourseExamUScore_nodeviewshu?lmguid=" + split[0] +
                    "&&lmid=3&rnd=6zsdeAwBz5rR&_=1715347167941", cookie);

                Thread.Sleep(100);
                for (int j = 0; j < 5; j++)
                {
                    var jilu = RequestHelper.GetHtmlResponseNoCookie(
                        baseUrl + "/Statistics/update_CourseExamUScore_videoviewshu?lmguid=" + split[0] +
                        "&&lmid=3&rnd=TJHwEDWkPBt2&_=1617019259077", cookie);
                    Thread.Sleep(100);
                }

                var shipin = RequestHelper.GetHtmlResponseNoCookie(
                    baseUrl + "/Statistics/update_CourseExamUScore_videotimeshu?videolabel=" + split[1] +
                    "&&alltime=733&&curtviewime=733&&curtime=733&&lmguid=" + split[0] +
                    "&&videorate=undefined&&lmid=3&rnd=M7cxcJiDRA4b&_=1617019270086", cookie);
                Thread.Sleep(100);
                ShowLog("第【" + i + "】刷视频返回" + xuexiguiji + shipin);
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
            // .kdtb_3 是知识点测试 .kdtb_4 是单元测 .kdtb_6 综测
            string zhishidian = ".kdtb_3";
            var dictionary = caozuo(zhishidian);
            string resp = dictionary["resp"];
            string sleepStr = dictionary["sleep"];
            int sleepIntSeconds = int.Parse(sleepStr);
            if (resp.Contains("true"))
            {
                ShowLog("答题成功" + resp);
            }
            else
            {
                ShowLog("答题失败" + resp);
            }
            Thread.Sleep(sleepIntSeconds * 1000);
            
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

        private void txt_module_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_acct_TextChanged_1(object sender, EventArgs e)
        {
            // 将 sender 转换为 TextBox 类型
            TextBox textBox = (TextBox)sender;

            // 获取文本框中的值
            string textValue = textBox.Text;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // .kdtb_3 是知识点测试 .kdtb_4 是单元测 .kdtb_6 综测
            string danyuan = ".kdtb_4";
            var dictionary = caozuo(danyuan);
            string resp = dictionary["resp"];
            string sleepStr = dictionary["sleep"];
            int sleepIntSeconds = int.Parse(sleepStr);
            if (resp.Contains("true"))
            {
                ShowLog("答题成功" + resp);
            }
            else
            {
                ShowLog("答题失败" + resp);
            }
            Thread.Sleep(sleepIntSeconds * 1000);
        }


        private Dictionary<string, string> caozuo(string cap)
        {   
            Dictionary<string, string> result = new Dictionary<string, string>();
            string centerUrl = baseUrl + "/Shiti/TestCenter?rnd=mEn7HPSSFHJr&_=1617203684698";
            var centerHtml = RequestHelper.SendDataByGETAjax(centerUrl, "", cookie);
            // datiUrl = http://5y.lingnan.edu.cn/PublicHtml/CoureStudyLm/201614/Plan/000000_201614_gdoa_Test.html

            var urls = GetCourseCatalogUrls(centerHtml);
            string cid = urls["cid"];
            string unitid = urls["unitid"];
            string userid = urls["userid"];
            string urlGetCourse = urls["url"];
            string datiUrl = baseUrl + urlGetCourse;

            if (string.IsNullOrEmpty(datiUrl))
            {
                MessageBox.Show("未获取到测试Url");
                return null;
            }

            ShowLog("【答题URL】" + datiUrl);
            // http://5y.gdoa.net/PublicHtml/CoureStudyLm/201614/Plan/000000_201614_gdoa_Test.html
            //string datiUrl2 = baseUrl + "/PublicHtml/CoureStudyLm/000014/Plan/105790_000014_admin_Test.html?_=1617033115812";

            var html = RequestHelper.SendDataByGETAjax(datiUrl, "", cookie);
            var parser = new HtmlParser();
            IHtmlDocument doc = parser.ParseDocument(html);
            string javaScriptVoid = "void(0)";
            // .kdtb_3 是知识点测试 .kdtb_4 是单元测 .kdtb_6 综测
            

            string captSelect = $"{cap} tbody tr";
            /*var hrefs = doc.QuerySelectorAll(".kdtb_3 tbody tr").Where(x => x.GetAttribute("id") != null).Select(tag => new
            {
                Success = tag.GetElementsByClassName("teststatus").FirstOrDefault()?.TextContent,
                Href = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("href"),
                UHref = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("uhref"),
                Spa = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("spa"),
                Num = tag.GetElementsByTagName("td").FirstOrDefault()?.TextContent,
                Path = ""
            });*/
            var hrefs = doc.QuerySelectorAll(captSelect).Where(x => x.GetAttribute("id") != null).Select(tag => new
            {
                Success = tag.GetElementsByClassName("teststatus").FirstOrDefault()?.TextContent,
                Href = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("href"),
                UHref = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("uhref"),
                Spa = tag.GetElementsByClassName("gdoatestbtn").FirstOrDefault()?.GetAttribute("spa"),
                Num = tag.GetElementsByTagName("td").FirstOrDefault()?.TextContent,
                Path = ""
            });
            var ti = hrefs.ToList();
            for (int i = 0; i < ti.Count; i++)
            {
                // 如果spa属性为null，则将整个元素设置为null
                if (ti[i].Spa == null)
                {
                    ti[i] = null;
                }
            }

            ti = ti.Where(x => x != null).ToList();
            ShowLog("匹配到【" + ti.Count + "】个操作题");


            //string siteUrl = "http://5y.lingnan.edu.cn/TCenter/SiteUrl?uspa={0}&lpa={1}&rnd=CkYDQT5ykdpD&_={2}";
            string siteUrl = baseUrl + "/TCenter/SiteUrl?uspa={0}&lpa={1}&rnd=CkYDQT5ykdpD&_={2}";
            // GET http://5y.gdoa.net/TCenter/SiteUrl?uspa=mhnsbmp8VNW2%2blBUsynLQTiF16M6Na97rY%2fonlsarMY%2bjg3iD4B4hsE9akHZR%2fNJ4MaMPmyc9vLq7Us7%2beK4QlDgvaHfBjEYWon0DIviSilQdoEzRDBzitJB14X%2f9v6xalRwSyW%2f1s4%3d&lpa=qD6J%2FRiJhiLkbsGzgdQVGApUAFDaqU%2BB01iIJnmBRK2hUXn6l2%2FRbcIrRHS4IOUHK4SWIwDpvvzKguu1bRlpSl%2BIL4iyouJOjnEBmG4%2BdIZBOulBTDD8ioTUHWoIu1u2JfVXbpmNvC0LfKPuCdc1rZFnGjBCALZHGkrG4haL%2Fhzgzxokb19%2BBn8pKFPz1YqhQtine7N1ovdxbNs%2BiXyO6moouTpXjjCfvkipGEAW4MBee5%2BxEktc3g%3D%3D&rnd=Zr2mKTBmh8zb&_=1715409329098 HTTP/1.1

            //string                                                                                                                                                                                                    lpa=qD6J%2FRiJhiLkbsGzgdQVGApUAFDaqU%2BB01iIJnmBRK2hUXn6l2%2FRbcIrRHS4IOUHK4SWIwDpvvxzomcK3PMtQCTcTaxBlC8BeayWRh5qpPXtcGJGk4JgtNm3bapsHfPUzM6BzXZPgrab1uS1eTvIXhatxP%2FglBzspmme%2BknTSnazNemvDK%2BaIid%2BMw2ZEsP1UMwqIXgRW1YocFtQbI41OrzWQbL0G2Wt1IfP14XpnFDITVDIt73%2FgS%2BtoaDAerZv6kuf2inKCAt0%2BiPwQFnzcQ%3D%3D";
            // TODO 修正lpa
            string lpa =
                "qD6J/RiJhiLkbsGzgdQVGApUAFDaqU+B01iIJnmBRK2hUXn6l2/RbcIrRHS4IOUHK4SWIwDpvvzKguu1bRlpSl+IL4iyouJOjnEBmG4+dIZBOulBTDD8ioTUHWoIu1u2JfVXbpmNvC0LfKPuCdc1rZFnGjBCALZHGkrG4haL/hzgzxokb19+Bn8pKFPz1YqhQtine7N1ovdxbNs+iXyO6moouTpXjjCfvkipGEAW4MBee5+xEktc3g==";
            
            string resp = "";
            string downUrl = "";
            LinKey linKey = null;
            string key = "85213800";
            string nodepath = "";
            foreach (var item in ti)
            {

                string url = string.Format(siteUrl, item.Spa, lpa, CommonHelper.ToUnixTimeStamp13(DateTime.Now));

                var siteHtml = RequestHelper.SendDataByGETAjax(url, "", cookie);

                //ShowLog("siteHtml【】:" + siteHtml);

                var uspa = JsonConvert.DeserializeObject<Uspa>(siteHtml);
                string capNum = new string(cap.Where(char.IsDigit).ToArray());
                string capTestNum = $"/{capNum}/";
                string loacl = @"E:\\tmp\\" + capTestNum + "/" + item.Num;
                
                string scoreXml = loacl  + "/CabTemp/" + "testscore.xml";
                nodepath = loacl  + "/CabTemp/" + "kaoshi.gdoa";
                string ip = null;
                if (!File.Exists(scoreXml))
                {
                    //"85213800"
                    
                    
                    
                    
                    
                    
                    
                    
                    
     
                    


                    // "eyJTZWxmT2ZmaWNlIjoxLCJEaXNwbGF5ZXJyRGV0YWlsIjowLCJMaW5rZXkiOiJleUpoYkdjaU9pSklVekkxTmlJc0luUjVjQ0k2SWtwWFZDSjkuZXlKMWMyVnlhV1FpT2lJeU1ESXpNVEExTkRZd016STFRSHBxYTJvaUxDSnNiV2QxYVdRaU9pSkRVekF3TURBd01ESXdNVFl4TkRFeE16WXdOemt5TWpjM016YzNNemt5TmpRaUxDSnNiV2xrSWpvaU15SXNJbFJ2YTJWdVJHRjBaU0k2SWpJd01qUXRNRFV0TVRNZ01qSTZOVEk2TkRBaUxDSmxlSEFpT2pFM01UVTJNak01TmpBc0ltbHpjeUk2SW10aGIzTm9hU0o5LmF3RDM1WUl0elVXV2xZTVhocktRLVN0NEg3eUdad0g1MUVISzZWVVowbzgiLCJEaXNwbGF5QmFja0luZm8iOjEsIlVzZXJOYW1lIjoiNkxDaTZadW81YjJrIiwic3RhcnRkdGltZSI6MTcxNTYxMTk2MCwiRHJpdmVyIjoiIiwiRGlzcGxheUN0clR5cGUiOjB9"
                    
                    
                    
                    
                    string deUrl = CaozuoHelper.Decode(key, uspa.spa.TrimEnd(new char[0]));
                    var array = deUrl.Split('▲');
                    //string downUrl = array[0].Replace("●", "").Replace("/3/", "//exam/000014/Test/3/") + ".cab";
                    // TODO 修改  {cid} 000014 就是cid  
                    // string cap = ".kdtb_6";
                    
                   // string downUrl = array[0].Replace("●", "").Replace("/3/", $"//exam/{cid}/Test/3/") + ".cab";
                   
                   downUrl = array[0].Replace("●", "").Replace(capTestNum, $"//exam/{cid}/Test/{capTestNum}/") + ".cab";
                    // http://114.132.40.197:8580//exam/201614/Test/3/KD0000002016141181415363653537792/KD0000002016141181415363653537792_1.cab
                        
                    // http://202.192.128.102//exam/201614/Test/6/KD0000002016141679769114081628160/KD0000002016141679769114081628160_1.cab 
                    
                    // 3/KD0000002016141181415363653537792/KD0000002016141181415363653537792_1
                    // kaoshikey	"0325@921"	string
                    // 		ks_id	"KD0000002016141181415363653537792_1"	string
                    // 		ImportKey	"ggdd85213800"	string
                    // 		Linkey	"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyaWQiOiIyMDIzMTA1NDYwMzI1QHpqa2oiLCJsbWd1aWQiOiJDUzAwMDAwMDIwMTYxNDExMzYwNzkyMjc3Mzc3MzkyNjQiLCJsbWlkIjoiMyIsIlRva2VuRGF0ZSI6IjIwMjQtMDUtMTMgMTQ6NTY6MTQiLCJleHAiOjE3MTU1OTUzNzQsImlzcyI6Imthb3NoaSJ9.zD-CjETkKEWKciDzl8ESRgHY8USEJUASRvSga2VRWcM"	string

                  

                    ip = downUrl.Split('/')[2]; // "114.132.40.197:8580"
                    //ip = ipWithPort.Split(':')[0]; // 114.132.40.197

                    string filePath = loacl + "/" + item.Num + ".cab";
                    // E:\tmp\5y\18/18.cab
                    RequestHelper.DownFile(downUrl, filePath, cookie);
                   
                 
                    

                    string text1 = CaozuoHelper.smethod_1(key, lpa.TrimEnd(new char[0]));
                    
                    
                    string text2 = CaozuoHelper.smethod_1(key, uspa.spa.TrimEnd(new char[0]));
                    string[] array0 = text2.Split(new char[]
                    {
                        '●'
                    });
                    text1 = text1.Replace("☆##kdcab##※", string.Format("☆{0}※", array0[1]));
                    text1 = text1.Replace("※##siteurl##※", string.Format("※{0}※", array0[0]));
                   // string parmstring = CaozuoHelper.Decode(key, text.TrimEnd(new char[0]));
                    /*
                     * 		parmstring	"qD6J/RiJhiLkbsGzgdQVGApUAFDaqU+B01iIJnmBRK2hUXn6l2/RbcIrRHS4IOUHK4SWIwDpvvzKguu1bRlpSl+IL4iyouJOjnEBmG4+dIZBOulBTDD8ijr7g7XEJVceole5fCNC0OmEv2b5aN+tlOqYgtSMtIL2Cvt7fFH/gZiTu5dfw3QCEF90bZelrlKakgJUdhjBAv8As/LGQ6fNz3Fa1pp+pqHRtsKqocUxlJpk7ly2Ue+uq93mt/8iUL8IUxpT6c1pNjdMaIvRs0qKpICvgbker9xoLoSrradaIa6CQqTU/32KPGQJUtbfws1/ymDXUQ2RZiC9sfLeC3yd3XmAiEatHm1Jfdqc6ae+LogSHdGdRAv4SqPKibi5rF7myJwGHNP8IlXeKqhQZhtNMuXAcZzGsr85PmI0M4EKLoVpHl3XIAhQsQ6lmrXnK7OJttKhXOoEzaweX0nY4miZfHnt1zu91SG3iMJIPxMotCza3tEysn9LJ1TdXsIW59C7qtJ8Y90HxJVDHPa7bLEPQoNbrEs2zuGophL9Ou7wm2PzJDFMCANKCIIr/2/D+mmvwLSUqskLKQGWeK451F2gSoy3UFLrE0H8qadd43PLpybvzJlqY6dP5G5r9YE8loQK6L0sOsizc0/nPt7bwimfcRWh0ncTPHvDH9lMKsCxO2myC7EADSWPRT3lTHRU1LXQrA1p+C+OMzzbUEgDD1bKVn/yV7p2Uun+lLyH05gFNtaSQQ2b2aqQhQ6os92GfxWm+IiBUEpWyFaVGLzUSGAIcma5wIuJozNJF90giCb7SRxbnTagdSMYJ4+jveYXY2VmS/xan/ySTSSkW6JRuaUh26qmor5WTlvafGtEYOj9sA4+jVmGf1yMTo0AcOomk+89xHs6kGHu9zx5QMHNtEzh53x0JGQ27ZahaxXnXQRqNocqp8ProYUCf09wlI9bZ1JePnak/LfHfF2t8nJs9djAzNIsr/bqAUhnCpuQrqF84Hzh2klBZfUAvpsd/8XFEDMD48bP4mlhv1cIXmN3zkI7IcitbqzJ3zDiAbJVC5ZUPP0kDR3CSBJxga606kKfVmRYSlwvcg6f/PXF9MspKT9p0q5dOVb70BFesvAVg8kxy1vVUrNQB+ogblLBx2avmmiXpjPTOO6l8E70a8Sv/C9f0xLmcc78X1f0WW/qwY9MkW+32MLIszM896fJMpwmyGy9CTeyG8uA8tMjIFKH+JRAjGIertDwp9wSx+S0shh5uYFL92I7uketa24xnnNBRODNwjArF1rz00XgbLswjhq0/X7KLUBYwGGyi0mcjn2UvGoYllhHap9XPkRMwhw+K+RLgVp4i0qgDJLQYXG47hfih9IngHHLetlDnHIWvzfo+V1SnTxaGUi2AyAt/gaNWC+zEh3q3DXB2rn2w/IEnZY1khm0omduWYZ00VEpqBmkVE9x24JIIFq0x0gseumTNkzRzToXFKxNsVI8qaNqH7NheCshnSvLxaqE7tIW0LWo/QSZkKobv5e0sIR1uAUCdwbhNanNu6Lgf256fNCFLhBbq8qqwAwUGvb7vuHGnNsfzg3NEDLS44V9l7nMmiFTTRi4hyckXxFIFGmxDo4bbPzXyPk11A0u0cFmEYYlecErS78EGXFDPuqT1azj/7x9bN8Og8MnIftd1ge04IuDiIulrD+7tWwAZhiLvrRR6eCqZOb8opi0WgttJ2qOWpbGXK+f8ejvzrSfTMEr3SP86EN4qOiMaGw8GjNqFLE6LfzMgdwfFTbeV8Ae8fru0uRe7hOgmLnTgW5ZDJv8vrmCE1wV0ZHpE9xcP074NhVO8nAxHLEyKAO7jb623F7oxkUQ57qdgolu+3pZz0SAG1aHpvSL2fmTEoukXTIIw6RV2P2/pv8d9xfZiUKS1/ceI5PErYWFENakQqfzOFBrs+EMxcQzS0uzjg+PMyszX2/q+1p/skGGmnkEoVT2fTFO8VIhFoEu/cCroI2BCMc="
                     */
                    //string text3 = showtestform(parmstring, "bGlueXk=");
                    string[] array1 = text1.Split('※');
                    string expression = array1[2];
                    string[] array2 = expression.Split('☆');
                    string[] array3 = array2[1].Split('▲');
                    string paramobj = EncryptHelper.Base64ToString(array3[3]);
                    linKey = JsonConvert.DeserializeObject<LinKey>(paramobj);
                    if (!File.Exists(filePath))
                    {
                        MessageBox.Show(item.Num + "文件下载失败");
                        continue;
                    }

                    Cab cab = new Cab(loacl);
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
                //element.SetAttribute("vision", "1.1.96.2");
                //element.SetAttribute("Linkey",
               //     "5FLzwnf61bYbMZnSGEGE0iZzzM0QrbWzO2huNaPhrYBrW4YikdUh8BcV8wm2APWMmlXbcFA272IrgK0Sk4T7rNN0Jbt/xKIE/4YsDphZxHbtKC1Qo9O0aM+7/fL38M8tAH4RrmX2uWxlOT3bVk6i49DtrFwvJxYG2HaUEOADy+KFqXdSLIezgIlmrKUGDWv20jXPU/CLnHSLdN2PMrs8gR6nPFxvUJ1bgdmcld5R7flJ0qLXzcMw8aplknZaMrS3j65Q7+xUgh1GtDC3D69dkpGrGWRr8RqWCy/7N2YR4X73lFyY7bnALUFk52U0AnL4tsgL2thIItcXEiKwNuiEiL9PXAD1MNhUonpHioUqn0lhujN6Ps9kDWOf25yH/3w/");
                string linKeyParse = "gdoa_" + linKey.Linkey;
                string linKey_ok = CaozuoHelper.EncryptTextFromtext(linKeyParse.TrimEnd(new char[0]),"ggdd85213800");
                element.SetAttribute("Linkey",linKey_ok);
                
                element.SetAttribute("vision", "1.1.114.2");
                element.SetAttribute("isgaijuan", "1");
                element.SetAttribute("stuid", myacct);
                Random rdUsedTime = new Random();
               
                int seconds = rdUsedTime.Next(2000, 3000); // 假设生成的毫秒数
                result.Add("sleep", (seconds + 150).ToString());
// 将毫秒转换为 TimeSpan
                TimeSpan timeSpan = TimeSpan.FromSeconds(seconds);
                
// 格式化 TimeSpan 为所需的字符串格式
                string UsedTime = string.Format("{0:D2}:{1:D2}:{2:D2}",
                    (int)timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);
                element.SetAttribute("UsedTime", UsedTime);
                string filename = downUrl.Split('/').Last();
                string ks_id = filename.Split('.').First();
                var tokenkey = Tokenkey(UsedTime,ks_id, linKey);
               // element.SetAttribute("Token","TPVnjvNxs6fSHJEHnFaBLnfC1KwkFkeoioMu7ZhuI/4y9iToHD2gasqvqmOKMofjh0FnBFixRMxqn+6BtNtmpRxtRjsQ6nFX");
                element.SetAttribute("Token",tokenkey);
                var scores = element.SelectNodes("score");

                Random rd3 = new Random();
                Random rd2 = new Random();
                Random rd4 = new Random();
                // Stream stream = CaozuoHelper.DecryptxmlEncodingdefault(@"E:\tmp\6\1\CabTemp\KD0000002200911390558772715458560_1\kaoshi.gdoa", "85213800");
                    
                Stream stream = CaozuoHelper.DecryptxmlEncodingdefault(nodepath, "85213800");
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.Load(stream);
                XmlElement kaoshirootnode = xmlDocument.DocumentElement;
                stream.Dispose();
                Testaa.ServiceXml serviceXml = new Testaa.ServiceXml(kaoshirootnode, "//msub[@type_id=12]/st");
                var outerXuanZeXml = serviceXml.XmlMainElement.OuterXml;
                // 创建一个字典来存储每个 score 对应的 daNo
                List<string> daNoList = new List<string>();

// 加载 XML 字符串
                XmlDocument docXuanZe = new XmlDocument();
                docXuanZe.LoadXml(outerXuanZeXml);

// 选择所有的 st 节点
                XmlNodeList stNodes = docXuanZe.SelectNodes("/kaoshi/module/msub/st");

// 遍历 stNodes 并获取 daNo
                foreach (XmlNode stNode in stNodes)
                {
                    XmlNodeList daTblNodes = stNode.SelectNodes("da_tbl[@st_result='1']");
                    foreach (XmlNode daTblNode in daTblNodes)
                    {
                        string daNo = daTblNode.Attributes["da_no"]?.Value; // 获取 da_no 的值
                        // 假设每个 daTblNode 对应一个 score，将 daNo 存储到字典中
                        if (daNo != null)
                        {
                            daNoList.Add(daNo);
                        }
                    }
                }
                for (int i = 0; i < scores.Count; i++)
                {
            
              
                    XmlElement score = (XmlElement)scores[i];
                    string st_fs = score.GetAttribute("st_fs");
                    score.SetAttribute("stud_fs", st_fs);
                    // 选择题答案  studan_file="NA==" defa_file="Mg=="  defa_file 是答案 studan_file 是学生选项
                    if (i < daNoList.Count)
                    {
                        score.SetAttribute("studan_file", CommonHelper.ToBase64(daNoList[i]));
                    }
                    
                    


                    /*if (st_fs == "5")
                    {
                        var num3 = rd3.Next(1, 11);
                        if (num3 == 5)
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
                    }*/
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

                /*Console.WriteLine(outXml);
                Console.WriteLine("----------------------------------------");*/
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



                // string postXml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><TransFile xmlns=\"http://tempuri.org/\"><data>{0}</data><pa>{1}</pa></TransFile></soap:Body></soap:Envelope>";
                string postXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/""
                >
                    <soap:Body>
                        <TransFile xmlns=""http://tempuri.org/"">
                            <data>{0}</data>
                            <pa>{1} </pa>
                        </TransFile>
                    </soap:Body>
                </soap:Envelope>";
                string postData = string.Format(postXml, encodeData, postPa);
                Console.WriteLine(postData);


                //ShowLog("postData【】:" + postData);

                //string resp = ReqWebService.PostService("http://202.192.128.102/GdoaWService.asmx", postData);
                if (ip == null) ip = "114.132.40.197:8580";
                resp = ReqWebService.PostService($"http://{ip}/GdoaWService.asmx", postData);
                //ShowLog("resp【】:" + resp);


                //XmlDocument xmlDocResp = new XmlDocument();
                //xmlDocResp.LoadXml(resp);
                result.Add("resp",resp);
            }
            return result;
        }

        

        private void button6_Click(object sender, EventArgs e)
        {
            // .kdtb_3 是知识点测试 .kdtb_4 是单元测 .kdtb_6 综测
            string zongce = ".kdtb_6";
            var dictionary = caozuo(zongce);
            string resp = dictionary["resp"];
            string sleepStr = dictionary["sleep"];
            int sleepIntSeconds = int.Parse(sleepStr);
            if (resp.Contains("true"))
            {
                ShowLog("答题成功" + resp);
            }
            else
            {
                ShowLog("答题失败" + resp);
            }
            Thread.Sleep(sleepIntSeconds * 1000);
        }
        public string Tokenkey(string usedTime,string ks_id, LinKey linKey)
        {

            string result = "";
            try
            {
                DateTime dateTime = Convert.ToDateTime(usedTime);
                TimeSpan timeSpan = new TimeSpan(dateTime.Hour, dateTime.Minute, dateTime.Second);
                long int64 = Convert.ToInt64((double)linKey.startdtime + timeSpan.TotalSeconds);
                string[] o = new string[]
                {
                    /*
    (0)	"2023105460325@zjkj"	String
	(1)	"KD0000002016141181415363653537792_1"	String
	(2)	"1715611962"	String

                     */
                    this.txt_acct.Text.Trim(),
                    ks_id,
                    Convert.ToString(int64)
                };
                string text = CaozuoHelper.SerializeObject(o, 0);
                // "[""2023105460325@zjkj"",""KD0000002016141181415363653537792_1"",""1715611962""]"
                text = CaozuoHelper.EncryptTextFromtext(text, "ggdd85213800");
                result = text;
                
            }
            catch (Exception ex)
            {
            }
            // "NGKP4Yb2SqF2dMuxZDydRmEVzI05malA2XhzXdSVL8/tjFk5JJ6qlSwm5kiNPLFusMLbF+RPQpAUPr+/nCPx3b3DuKQPRJYEMJOZ9fcdzmI="
            
            return result;
            
        }
        
        
        private void txt_pwd_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txt_host_TextChanged_1(object sender, EventArgs e)
        {
            string password = txt_pwd.Text;
            
        }
        /*public msub(byte v_idx, string v_title, string v_desc, byte v_b_rnd, int v_type_id, string v_lab_name, byte v_st_shu, double v_st_fs, short starraycount)
        {
            this = default(msub);
            this.idx = v_idx;
            this.title = v_title;
            this.desc = v_desc;
            this.b_rnd = v_b_rnd;
            this.type_id = checked((byte)v_type_id);
            this.lab_name = v_lab_name;
            this.st_shu = v_st_shu;
            this.st_fs = v_st_fs;
            this.starray = new List<shiti>();
        }*/
    }

}