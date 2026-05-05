using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;
using Common;
using Model;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using System.Xml;
using Newtonsoft.Json.Linq;
using Timer = System.Windows.Forms.Timer;
using HtmlAgilityPack;

namespace MenMenDaTi
{
    public partial class Form1 : Form
    {
        private Button cancelButton;
        private CancellationTokenSource cts;

        public Form1()
        {
            InitializeComponent();
            daojishi.Interval = 1000; // 设置时间间隔为1秒
            daojishi.Elapsed += new System.Timers.ElapsedEventHandler(timer1_Elapsed); // 订阅Elapsed事件
            daojishi.Start(); // 启动定时器
            TimeSpan timeRemaining = TimeSpan.FromSeconds(seconds); // 初始化Label文本
            label15.Text = $"剩余时间：{timeRemaining.Hours:D2}:{timeRemaining.Minutes:D2}:{timeRemaining.Seconds:D2}";
            UpdateLabel16WithCurrentTime(null, EventArgs.Empty);
            Timer currentTimeTimer = new Timer();
            // 设置一个新的Timer来定期更新当前时间
            currentTimeTimer.Interval = 1000; // 每秒触发一次
            currentTimeTimer.Tick += new EventHandler(UpdateLabel16WithCurrentTime);
            currentTimeTimer.Start();
            // 初始化取消按钮
            cancelButton = new Button
            {
                Text = "取消",
                Dock = DockStyle.Top
            };
            cancelButton.Click += CancelButton_Click;
            Controls.Add(cancelButton);
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            // 取消操作
            cts?.Cancel();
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
        private int seconds = 0;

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


            ShowLog("【登录返回】" + html);
            var userInfo = getInfo();
            Console.WriteLine(userInfo);
            ShowLog(userInfo);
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
                // 查找具有 id 为 kdlmlst 的 div 元素
                var divElement = doc.QuerySelector("div#kdlmlst");

                if (divElement == null)
                {
                    ShowLog("【CourseCatalogUrl】未获取到数据");
                    return result;
                }

                // 提取所需的属性值
                string cid = divElement.GetAttribute("cid");
                string unitid = divElement.GetAttribute("unitid");
                string teachid = divElement.GetAttribute("teachid");

                if (string.IsNullOrEmpty(cid) || string.IsNullOrEmpty(unitid) || string.IsNullOrEmpty(teachid))
                {
                    ShowLog("【CourseCatalogUrl】获取 cid、unitid 或 teachid 失败");
                    return result;
                }

                // 构建 URL
                string url = $"/PublicHtml/CoureStudyLm/{cid}/Plan/{unitid}_{cid}_{teachid}_Test.html";

                // 添加到结果字典
                result["cid"] = cid;
                result["unitid"] = unitid;
                result["userid"] = teachid; // 这里将 teachid 作为 userid
                result["url"] = url;
            }

            return result;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            // if (!VerifiyUrl())
            // {
            //     return;
            // }
            //
            // int.TryParse(txt_module.Text, out int ModuleId);
            //
            //
            // string courseUrl = baseUrl + "/Shiti/CourseCatalog";
            //
            // var courseHtml = RequestHelper.SendDataByGETAjax(courseUrl, "", cookie);
            // var urls = GetCourseCatalogUrls(courseHtml);
            // string cid = urls["cid"];
            // string unitid = urls["unitid"];
            // string userid = urls["userid"];
            // string urlGetCourse = urls["url"];
            // string shipinUrl = baseUrl + urlGetCourse;
            string shipinUrl = "http://5y.lingnan.edu.cn/PublicHtml/CoureStudyLm/201614/Plan/000000_201614_gdoa_Study.html";
            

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

            codes = shipinDoc.QuerySelectorAll(".catalog_child img")
                .Where(x => x.GetAttribute("alt") == "视频" &&
                            (x.GetAttribute("title") != null && x.GetAttribute("title").Contains("未观看")))
                .Select(x => x.ParentElement)
                .Where(tag => tag != null && tag.HasAttribute("onclick"))
                .Select(tag => tag.GetAttribute("onclick"))
                .Select(onclickValue =>
                {
                    // 使用正则表达式提取参数部分
                    var pattern = @"cinfoplan\(([^)]+)\)";
                    var match = Regex.Match(onclickValue, pattern);
                    return match.Success ? match.Groups[1].Value : null;
                })
                .Where(result => result != null)
                .ToList();


            string shipinDataUrl = baseUrl + "/TCenter/UScoreCStudy";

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

                // if (video != null)
                // {
                //     ShowLog("第【" + (i + 1) + "】个视频已观看");
                //     continue;
                // }

                var shipin = RequestHelper.GetHtmlResponseNoCookie(
                    baseUrl + "/Statistics/update_CourseExamUScore_videotimeshu?videolabel=" + split[1] +
                    "&&alltime=733&&curtviewime=733&&curtime=733&&lmguid=" + split[0] +
                    "&&videorate=undefined&&lmid=3", cookie);

                // Thread.Sleep(1000);
                ShowLog("第【" + (i + 1) + "】刷视频返回" + shipin);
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
            caozuo(zhishidian);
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
            caozuo(danyuan);
        }
        // 获取未通过信息
        private string getAdoptInfo()
        {
            string adoptInfoUrl = baseUrl + "/CCenter/StudyManager?id=3";
            var adoptInfoHtml = RequestHelper.SendDataByGETAjax(adoptInfoUrl, "", cookie);
            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(adoptInfoHtml);
            return null;
        }
        
        private string getInfo()
        {
            string infoUrl = baseUrl + "/User/BasicMessEdit";
            var infoHtml = RequestHelper.SendDataByGETAjax(infoUrl, "", cookie);
            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(infoHtml);
            // 使用 CSS 选择器定位元素
            var classElement = doc.DocumentNode.SelectSingleNode("//input[@name='field05']");
            var nameElement = doc.DocumentNode.SelectSingleNode("//span[preceding-sibling::label[text()='姓名:']]");

            // 提取班级和姓名信息
            var classInfo = classElement.GetAttributeValue("value", "");
            var nameInfo = nameElement.InnerText;

            if (classInfo.Contains("班"))
                
            {
                // 处理班级信息：去除“班”字，去掉前两个数字
                // classInfo = classInfo.Replace("班", "").Substring(2);
                classInfo = classInfo.Replace("班", "");
            }

            

            // 拼接处理后的班级信息和姓名信息
            var result = classInfo + nameInfo;
            return result;
        }

        private async void caozuo(string cap)
        {
            try
            {
                
                cts = new CancellationTokenSource();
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
                    return;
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

                ti = ti.Where(x => !(string.IsNullOrEmpty(x.Spa))).ToList();

                ShowLog("匹配到【" + ti.Count + "】个操作题");

// 获取并解析输入框的内容
                string inputBoxValue = textBox2.Text;
                List<int> allowedNums = ParseInputBoxValue(inputBoxValue);

// 检查 allowedNums 是否有效
                if (allowedNums?.Count > 0)
                {
                    ti = ti
                        .Where(x => allowedNums.Any(num => num == int.Parse(x.Num)))
                        .ToList();
                }

                ShowLog("匹配到【" + ti.Count + "】个未完成的操作题");

                //['32', '35', '36', '37', '40', '103', '105']
                //string siteUrl = "http://5y.lingnan.edu.cn/TCenter/SiteUrl?uspa={0}&lpa={1}&rnd=CkYDQT5ykdpD&_={2}";
                string siteUrl = baseUrl + "/TCenter/SiteUrl?uspa={0}&lpa={1}&rnd=CkYDQT5ykdpD&_={2}";
                // GET http://5y.gdoa.net/TCenter/SiteUrl?uspa=mhnsbmp8VNW2%2blBUsynLQTiF16M6Na97rY%2fonlsarMY%2bjg3iD4B4hsE9akHZR%2fNJ4MaMPmyc9vLq7Us7%2beK4QlDgvaHfBjEYWon0DIviSilQdoEzRDBzitJB14X%2f9v6xalRwSyW%2f1s4%3d&lpa=qD6J%2FRiJhiLkbsGzgdQVGApUAFDaqU%2BB01iIJnmBRK2hUXn6l2%2FRbcIrRHS4IOUHK4SWIwDpvvzKguu1bRlpSl%2BIL4iyouJOjnEBmG4%2BdIZBOulBTDD8ioTUHWoIu1u2JfVXbpmNvC0LfKPuCdc1rZFnGjBCALZHGkrG4haL%2Fhzgzxokb19%2BBn8pKFPz1YqhQtine7N1ovdxbNs%2BiXyO6moouTpXjjCfvkipGEAW4MBee5%2BxEktc3g%3D%3D&rnd=Zr2mKTBmh8zb&_=1715409329098 HTTP/1.1

                //string                                                                                                                                                                                                    lpa=qD6J%2FRiJhiLkbsGzgdQVGApUAFDaqU%2BB01iIJnmBRK2hUXn6l2%2FRbcIrRHS4IOUHK4SWIwDpvvxzomcK3PMtQCTcTaxBlC8BeayWRh5qpPXtcGJGk4JgtNm3bapsHfPUzM6BzXZPgrab1uS1eTvIXhatxP%2FglBzspmme%2BknTSnazNemvDK%2BaIid%2BMw2ZEsP1UMwqIXgRW1YocFtQbI41OrzWQbL0G2Wt1IfP14XpnFDITVDIt73%2FgS%2BtoaDAerZv6kuf2inKCAt0%2BiPwQFnzcQ%3D%3D";
                // TODO 修正lpa
                string lpa =
                    "qD6J/RiJhiLkbsGzgdQVGApUAFDaqU+B01iIJnmBRK2hUXn6l2/RbcIrRHS4IOUHK4SWIwDpvvzKguu1bRlpSl+IL4iyouJOjnEBmG4+dIZBOulBTDD8ioTUHWoIu1u2JfVXbpmNvC0LfKPuCdc1rZFnGjBCALZHGkrG4haL/hzgzxokb19+Bn8pKFPz1YqhQtine7N1ovdxbNs+iXyO6moouTpXjjCfvkipGEAW4MBee5+xEktc3g==";

                string resp = "";
                string downUrl = "";
                SelfOfficeData selfOfficeData = null;
                string key = "85213800";
                string nodepath = "";
                var account = txt_acct.Text.Trim();


                // 使用相对路径创建目录，在当前应用程序的工作目录下
                string accountPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, account);

                try
                {
                    // 检查目录是否已存在
                    if (!Directory.Exists(accountPath))
                    {
                        // 不存在时，创建目录
                        Directory.CreateDirectory(accountPath);
                        ShowLog("acct目录创建成功：" + accountPath);
                        ShowLog("路径为: " + accountPath);
                    }
                    else
                    {
                        ShowLog("acct目录已存在。");
                        ShowLog("路径为: " + accountPath);
                    }
                }
                catch (Exception ex)
                {
                    // 异常处理
                    ShowLog("创建acct目录失败: " + ex.Message);
                }

                string capNum = new string(cap.Where(char.IsDigit).ToArray());
                string capPath = Path.Combine(accountPath, capNum);
                try
                {
                    // 检查目录是否已存在
                    if (!Directory.Exists(capPath))
                    {
                        // 不存在时，创建目录
                        Directory.CreateDirectory(capPath);
                        ShowLog("cap目录创建成功：" + capPath);
                        ShowLog("路径为: " + capPath);
                        ShowLog("初始化章节目录");
                        foreach (var item in ti)
                        {
                            string numPath = Path.Combine(capPath, item.Num);
                            Directory.CreateDirectory(numPath);
                        }
                    }
                    else
                    {
                        ShowLog("cap目录已存在。");
                        ShowLog("路径为: " + capPath);
                    }
                }
                catch (Exception ex)
                {
                    // 异常处理
                    ShowLog("创建cap目录失败: " + ex.Message);
                }


                var cabTempList = new ArrayList();


                foreach (var item in ti)
                {
                    try
                    {
                        string url = string.Format(siteUrl, item.Spa, lpa,
                            CommonHelper.ToUnixTimeStamp13(DateTime.Now));

                        var siteHtml = RequestHelper.SendDataByGETAjax(url, "", cookie);

                        //ShowLog("siteHtml【】:" + siteHtml);

                        var uspa = JsonConvert.DeserializeObject<Uspa>(siteHtml);

                        string capTestNum = $"/{capNum}/";
                        string loacl = capPath + "/" + item.Num;

                        string scoreXml = loacl + "/CabTemp/" + "testscore.xml";
                        nodepath = loacl + "/CabTemp/" + "kaoshi.gdoa";
                        string ip = null;
                        if (File.Exists(scoreXml))
                        {
                            Console.WriteLine("跳过第" + item.Num + "题");
                            ShowLog("跳过第" + item.Num + "题");
                            continue;
                        }

                        Console.WriteLine("当前第" + item.Num + "题");
                        ShowLog("当前第" + item.Num + "题");
                        //"85213800"

                        // "eyJTZWxmT2ZmaWNlIjoxLCJEaXNwbGF5ZXJyRGV0YWlsIjowLCJMaW5rZXkiOiJleUpoYkdjaU9pSklVekkxTmlJc0luUjVjQ0k2SWtwWFZDSjkuZXlKMWMyVnlhV1FpT2lJeU1ESXpNVEExTkRZd016STFRSHBxYTJvaUxDSnNiV2QxYVdRaU9pSkRVekF3TURBd01ESXdNVFl4TkRFeE16WXdOemt5TWpjM016YzNNemt5TmpRaUxDSnNiV2xrSWpvaU15SXNJbFJ2YTJWdVJHRjBaU0k2SWpJd01qUXRNRFV0TVRNZ01qSTZOVEk2TkRBaUxDSmxlSEFpT2pFM01UVTJNak01TmpBc0ltbHpjeUk2SW10aGIzTm9hU0o5LmF3RDM1WUl0elVXV2xZTVhocktRLVN0NEg3eUdad0g1MUVISzZWVVowbzgiLCJEaXNwbGF5QmFja0luZm8iOjEsIlVzZXJOYW1lIjoiNkxDaTZadW81YjJrIiwic3RhcnRkdGltZSI6MTcxNTYxMTk2MCwiRHJpdmVyIjoiIiwiRGlzcGxheUN0clR5cGUiOjB9"


                        string deUrl = CaozuoHelper.Decode(key, uspa.spa.TrimEnd(new char[0]));
                        var array = deUrl.Split('▲');
                        //string downUrl = array[0].Replace("●", "").Replace("/3/", "//exam/000014/Test/3/") + ".cab";
                        // TODO 修改  {cid} 000014 就是cid  
                        // string cap = ".kdtb_6";

                        // string downUrl = array[0].Replace("●", "").Replace("/3/", $"//exam/{cid}/Test/3/") + ".cab";

                        downUrl = array[0].Replace("●", "").Replace(capTestNum, $"//exam/{cid}/Test/{capTestNum}/") +
                                  ".cab";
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
                        selfOfficeData = JsonConvert.DeserializeObject<SelfOfficeData>(paramobj);
                        /*
                         * {"SelfOffice":1,"DisplayerrDetail":20,"Linkey":"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyaWQiOiIyMDIyMTU1MDQzMTUiLCJsbWd1aWQiOiJDUzAwMDAwMDIwMTYxNDExMzYwNzkyMjc3Mzc3MzkyNjQiLCJsbWlkIjoiMyIsImNpZCI6IjIwMTYxNCIsInVuaXRpZCI6IjEwNTc5MCIsIlRva2VuRGF0ZSI6IjIwMjQtMTAtMTYgMTc6NDI6MTEiLCJleHAiOjE3MjkwODM3MzEsImlzcyI6Imthb3NoaSJ9.8qr0DwdaOK3Zh5ulobd8WfrESuKlDl7h7vB-KhqyukI","DisplayBackInfo":3,"UserName":"5YiY6ICA55KL","startdtime":1729071731,"Driver":"","DisplayCtrType":0,"EncryKey":"lingnan242"}
                         */
                        
                        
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


                        XmlDocument xmlDoc = new XmlDocument();
                        xmlDoc.Load(scoreXml);

                        XmlElement element = (XmlElement)xmlDoc.SelectSingleNode("kaoshi");
                        
                        
                        
                        Random rdUsedTime = new Random();

                        if (int.Parse(capNum) == 6)
                        {
                            // rdUsedTime.Next(3600, 5400); // 生成的毫秒数
                            // this.seconds = GetWeightedRandom(rdUsedTime, 1800, 2500, 0.8);
                            this.seconds = GetWeightedRandom(rdUsedTime, 600, 720, 0.8);
                        }
                        else if (int.Parse(capNum) == 4)
                        {
                            // this.seconds = GetWeightedRandom(rdUsedTime, 600, 720, 0.8);
                            this.seconds = GetWeightedRandom(rdUsedTime, 240, 300, 0.8);
                        }
                        else if (int.Parse(capNum) == 3)
                        {
                            // this.seconds = GetWeightedRandom(rdUsedTime, 120, 240, 0.8);
                            this.seconds = GetWeightedRandom(rdUsedTime, 100, 160, 0.8);
                        }
                        else
                        {
                            // this.seconds = GetWeightedRandom(rdUsedTime, 120, 240, 0.8);
                            this.seconds = GetWeightedRandom(rdUsedTime, 100, 160, 0.8);
                        }


// 将毫秒转换为 TimeSpan
                        TimeSpan timeSpan = TimeSpan.FromSeconds(this.seconds);

// 格式化 TimeSpan 为所需的字符串格式
                        string UsedTime = string.Format("{0:D2}:{1:D2}:{2:D2}",
                            (int)timeSpan.TotalHours, timeSpan.Minutes, timeSpan.Seconds);

                        // string filename = downUrl.Split('/').Last();
                        // string ks_id = filename.Split('.').First();
                        
                        //element.SetAttribute("vision", "1.1.96.2");
                        //element.SetAttribute("Linkey",
                        //     "5FLzwnf61bYbMZnSGEGE0iZzzM0QrbWzO2huNaPhrYBrW4YikdUh8BcV8wm2APWMmlXbcFA272IrgK0Sk4T7rNN0Jbt/xKIE/4YsDphZxHbtKC1Qo9O0aM+7/fL38M8tAH4RrmX2uWxlOT3bVk6i49DtrFwvJxYG2HaUEOADy+KFqXdSLIezgIlmrKUGDWv20jXPU/CLnHSLdN2PMrs8gR6nPFxvUJ1bgdmcld5R7flJ0qLXzcMw8aplknZaMrS3j65Q7+xUgh1GtDC3D69dkpGrGWRr8RqWCy/7N2YR4X73lFyY7bnALUFk52U0AnL4tsgL2thIItcXEiKwNuiEiL9PXAD1MNhUonpHioUqn0lhujN6Ps9kDWOf25yH/3w/");
                        // 老版本linkey加密
                        
                        string linKeyParse = "gdoa_" + selfOfficeData.Linkey;
                        string linKeyOk =
                            CaozuoHelper.EncryptTextFromtext(linKeyParse.TrimEnd(new char[0]), "ggdd85213800");
                        // var tokenkey = Tokenkey(UsedTime, ks_id, linKey);
                        // 新版直接设置linkey token通过linkey获取
                        //http://202.192.128.102//TCenter/GetKaoshiToken?linkey=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyaWQiOiIyMDIyMTU1MDQzMTUiLCJsbWd1aWQiOiJDUzAwMDAwMDIwMTYxNDExMzYwNzkyMjc3Mzc3MzkyNjQiLCJsbWlkIjoiMyIsImNpZCI6IjIwMTYxNCIsInVuaXRpZCI6IjEwNTc5MCIsIlRva2VuRGF0ZSI6IjIwMjQtMTAtMTYgMTc6NDI6MTEiLCJleHAiOjE3MjkwODM3MzEsImlzcyI6Imthb3NoaSJ9.8qr0DwdaOK3Zh5ulobd8WfrESuKlDl7h7vB-KhqyukI

                        string tokenUrl = $"http://202.192.128.102/TCenter/GetKaoshiToken?linkey={selfOfficeData.Linkey}";
                        string tokenkey = ReqWebService.GetTokenKey(tokenUrl,cookie);
                        // element.SetAttribute("Token","TPVnjvNxs6fSHJEHnFaBLnfC1KwkFkeoioMu7ZhuI/4y9iToHD2gasqvqmOKMofjh0FnBFixRMxqn+6BtNtmpRxtRjsQ6nFX");
                        element.SetAttribute("Linkey",linKeyOk);
                        element.SetAttribute("Token", tokenkey);
                        element.SetAttribute("TITypeInfoList", "");
                        element.SetAttribute("TiFieldInfoList", "");
                        element.SetAttribute("vision", "1.1.118.2");
                        element.SetAttribute("isgaijuan", "1");
                        element.SetAttribute("stuid", myacct);
                        element.SetAttribute("UsedTime", UsedTime);
                        element.SetAttribute("Score", "0");
                        element.SetAttribute("Score100", "0");




                        // Stream stream = CaozuoHelper.DecryptxmlEncodingdefault(@"E:\tmp\6\1\CabTemp\KD0000002200911390558772715458560_1\kaoshi.gdoa", "85213800");
                        var scores = element.SelectNodes("score");
                        // 综测选择题答案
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
                            // 将字符串转换为浮点数
                            double value = double.Parse(st_fs);
                            // 将浮点数转换回字符串
                            string floatString = value.ToString("F2");
                            score.SetAttribute("stud_fs", floatString);
                            score.SetAttribute("TITypeInfoList", "");
                            score.SetAttribute("TiFieldInfoList", "");
                            var stype = score.GetAttribute("stype");
                            if (!stype.Equals("35001"))
                            {
                                score.SetAttribute("isStuDone", "1");
                            }


                            // 选择题答案  studan_file="NA==" defa_file="Mg=="  defa_file 是答案 studan_file 是学生选项
                            if (i < daNoList.Count)
                            {
                                score.SetAttribute("studan_file", CommonHelper.ToBase64(daNoList[i]));
                                score.SetAttribute("defa_file", CommonHelper.ToBase64(daNoList[i]));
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
                        outXml = Regex.Replace(outXml, "\"", "\"\"");
                        
                        Console.WriteLine(outXml);
                        Console.WriteLine("----------------------------------------");
                        
                        string entryName = "lin";
                        string password = "lingnan242";
                        outXml = CommonHelper.CreateEncryptedZipToData(entryName, outXml, password);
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
                        
                  
                        
                        string postXml =
                            "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://www.w3.org/2003/05/soap-envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><TransFile xmlns=\"http://tempuri.org/\"><data>{0}</data><pa>{1}</pa></TransFile></soap:Body></soap:Envelope>";
                        string postData = string.Format(postXml, encodeData, postPa);
                        Console.WriteLine(postData);
                        //ShowLog("postData【】:" + postData);

                        //string resp = ReqWebService.PostService("http://202.192.128.102/GdoaWService.asmx", postData);
                        //if (ip == null) ip = "114.132.40.197:8580";
                        // 获取当前时间
                        DateTime currentTime = DateTime.Now;
                        ShowLog("当前时间: " + currentTime.ToString("yyyy-MM-dd HH:mm:ss"));
                        ShowLog("等待" + UsedTime);
                        DateTime futureTime = currentTime.AddSeconds(this.seconds);
                        ShowLog("等待后的时间: " + futureTime.ToString("yyyy-MM-dd HH:mm:ss"));


                        try
                        {
                            await Task.Delay(this.seconds * 1000, cts.Token); // 使用CancellationToken来取消Task.Delay
                        }
                        catch (OperationCanceledException)
                        {
                            ShowLog("取消等待，直接执行后续代码...");
                        }

                        // TODO Thread.Sleep(this.seconds * 1000);
                        while (true)
                        {
                            Result result = ReqWebService.PostService($"http://{ip}/GdoaWService.asmx", postData);
                            if (result.Success)
                            {
                                resp = result.Data;
                                break;
                            }
                            else
                            {
                                ShowLog($"捕获到异常，等待5秒后重试... {result.ErrorMessage}");
                                Thread.Sleep(5000); // 等待5秒
                            }
                        }

                        //ShowLog("resp【】:" + resp);

                        XmlDocument docResp = new XmlDocument();
                        docResp.LoadXml(resp);
                        // 创建命名空间管理器
                        XmlNamespaceManager nsManager = new XmlNamespaceManager(docResp.NameTable);
                        nsManager.AddNamespace("ns", "http://tempuri.org/");
                        // 使用XPath查询提取TransFileResult节点
                        XmlNode transFileResultNode = docResp.SelectSingleNode("//ns:TransFileResult", nsManager);

                        // 将TransFileResult节点中的JSON字符串转换为对象
                        string jsonData = transFileResultNode.InnerText;
                        JObject jsonObject = JObject.Parse(jsonData);
                        // 提取 data 属性中的嵌套 JSON 字符串
                        string nestedJsonData = jsonObject.SelectToken("data")?.ToString();
                        // 解析嵌套的 JSON 字符串
                        JObject nestedJsonObject = JObject.Parse(nestedJsonData);

                        // 提取所需的数据
                        string username = nestedJsonObject.SelectToken("us.username")?.ToString();
                        double testscore = nestedJsonObject.SelectToken("us.testscore")?.ToObject<double>() ?? 0.0;
                        string msg = nestedJsonObject.SelectToken("msg")?.ToString();
                        if (resp.Contains("true"))
                        {
                            ShowLog(username + " 分数: " + testscore);
                            ShowLog(msg);
                            Console.WriteLine("答题成功" + resp);
                        }
                        else
                        {
                            ShowLog(msg);
                            Console.WriteLine("答题失败" + resp);
                        }

                        cabTempList.Add(loacl);

                        Random rd3 = new Random();
                        // int shaohou = rd3.Next(10, 30);
                        int shaohou = GetWeightedRandom(rd3, 10, 30, 0.8);
                        ShowLog("稍后" + shaohou + "秒");
                        Thread.Sleep(shaohou * 1000);
                    }
                    catch (System.Net.Sockets.SocketException ex)
                    {
                        ShowLog("捕获到 SocketException，等待5秒后重试...  " + ex.Message);
                    }
                    catch (Exception ex)
                    {
                        ShowLog("发生异常: " + ex.Message);
                        // 其他异常处理逻辑...
                    }
                }


                // aaaaa

                int cap_res = int.Parse(capNum);
                if (cap_res == 3)
                {
                    ShowLog("知识点测试完成");
                }
                else if (cap_res == 4)
                {
                    ShowLog("单元测完成");
                }
                else if (cap_res == 6)
                {
                    ShowLog("综测完成");
                }

                foreach (string loacl in cabTempList)
                {
                    try
                    {
                        if (Directory.Exists(loacl))
                        {
                            Console.WriteLine("正在删除" + loacl);
                            ShowLog("正在删除" + loacl);
                            // 获取子文件内容
                            var subItems = Directory.GetFileSystemEntries(loacl);

                            foreach (var item1 in subItems)
                            {
                                // 检查是否是文件夹
                                Console.WriteLine("正在删除" + item1);
                                ShowLog("正在删除" + item1);
                                if (Directory.Exists(item1))
                                {
                                    // 删除文件夹及其内容
                                    Directory.Delete(item1, true);
                                }
                                // 如果是文件，直接删除
                                else if (File.Exists(item1))
                                {
                                    File.Delete(item1);
                                }
                            }

                            Console.WriteLine(loacl + "删除完成");
                            ShowLog(loacl + "删除完成");
                        }
                    }
                    catch (Exception ex)
                    {
                        // 处理异常，例如记录错误日志
                        Console.WriteLine($"Error deleting {loacl}: {ex.Message}");
                    }
                }

                if (Directory.Exists(accountPath))
                {
                    if (Directory.GetFileSystemEntries(accountPath).Length > 0)
                    {
                        foreach (string file in Directory.GetFiles(accountPath))
                        {
                            File.Delete(file);
                        }

                        foreach (string dir in Directory.GetDirectories(accountPath))
                        {
                            Directory.Delete(dir, true); // 递归删除子目录
                        }
                    }

                    Directory.Delete(accountPath);
                    ShowLog(accountPath + "删除完成");
                }

                ShowLog("全部删除完成!!!");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        private static int GetWeightedRandom(Random random, int min, int max, double bias)
        {
            // 计算两个区间的分界点
            int mid = (min + max) / 2;

            // 根据bias确定哪一部分的概率更大
            if (random.NextDouble() <= bias) // bias的概率选择偏向3600的范围
            {
                return random.Next(min, mid);
            }
            else // (1 - bias) 的概率选择偏向5400的范围
            {
                return random.Next(mid, max);
            }
        }

        List<int> ParseInputBoxValue(string input)
        {
            // 移除数组周围的引号和方括号，然后按逗号分割
            string cleanedInput = input.Trim(new char[] { '[', ']', '\'' });
            cleanedInput = cleanedInput.Replace("'", "");
            string[] stringArray = cleanedInput.Split(',').Select(s => s.Trim()).ToArray();

            // 使用 List<int> 来存储结果，因为转换过程中可能会过滤掉无效的元素
            List<int> intList = new List<int>();

            foreach (string str in stringArray)
            {
                int number;
                if (int.TryParse(str, out number))
                {
                    intList.Add(number);
                }
            }

            return intList;
        }


        private void button6_Click(object sender, EventArgs e)
        {
            // .kdtb_3 是知识点测试 .kdtb_4 是单元测 .kdtb_6 综测
            string zongce = ".kdtb_6";
            caozuo(zongce);
        }

        public string Tokenkey(string usedTime, string ks_id, SelfOfficeData linKey)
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

        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        private void label15_Click(object sender, EventArgs e)
        {
        }


        private void timer1_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (this.seconds > 0)
            {
                this.seconds--; // 减少剩余秒数
                TimeSpan timeRemaining = TimeSpan.FromSeconds(this.seconds);
                label15.Text = $"剩余时间：{timeRemaining.Hours:D2}:{timeRemaining.Minutes:D2}:{timeRemaining.Seconds:D2}";
            }
            else if (this.seconds == 0)
            {
                label15.Text = "";
            }
            else
            {
                daojishi.Stop(); // 倒计时结束，停止定时器
                label15.Text = "时间到！";
            }
        }

        private void label16_Click(object sender, EventArgs e)
        {
            UpdateLabel16WithCurrentTime(sender, e);
        }

        private void UpdateLabel16WithCurrentTime(object sender, EventArgs e)
        {
            label16.Text = DateTime.Now.ToString("HH:mm:ss"); // 使用24小时格式
        }

        private void timer1_Elapsed_1(object sender, ElapsedEventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void label17_Click(object sender, EventArgs e)
        {
        }

        private void button7_Click(object sender, EventArgs e)
        {
        }
    }
}