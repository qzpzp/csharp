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
                if(!baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !baseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    baseUrl = "http://" + baseUrl;
                }
                Uri uri = new Uri(baseUrl);
                if (uri == null || string.IsNullOrEmpty(uri.Host))
                {
                    MessageBox.Show("请输入正确域名!如  http://www.baidu.com");
                    return false;
                }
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
            if(!VerifiyUrl())
            {
                return;
            }
            Uri url = new Uri(baseUrl);
            var cookies = cookie.GetCookies(url);
            if (cookies == null || cookies.Count == 0)
            {
                
                RequestHelper.GetHtmlResponse(baseUrl + indexUrl, ref cookie);
            }

            string path = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Img\\" + Guid.NewGuid().ToString("N") + ".jpg");
            RequestHelper.DownFile(baseUrl + codeUrl, path, cookie);
            if (File.Exists(path))
            {
                pictureBox1.Image = Image.FromFile(path).Clone() as Image;
            }

            if (cookies == null || cookies.Count == 0)
            {
                ShowLog("【验证码】无cookie \r\n");
                return;
            }
            foreach (Cookie item in cookies)
            {
                ShowLog(item.Name + "   " + item.Value + "\r\n");
            }
        }

        private void Login(string acct, string pwd, string code)
        {
            string baseUserid  = EncryptHelper.StringToBase64(acct);
            string baseupw = EncryptHelper.StringToBase64(pwd);

            NameValueCollection collection = new NameValueCollection();
            collection.Add("loginshu","6");
            collection.Add("baseupw", baseupw);
            collection.Add("baseUserid", baseUserid);
            collection.Add("userid", "");
            collection.Add("userpw", "");
            collection.Add("valificode", code);
            collection.Add("localtime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            //ShowLog("账号:"+ baseUserid + "   密码:"+ baseupw);

            string imgPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "a.bmp");

            string html = RequestHelper.HttpPostData(baseUrl + postUrl, "a.bmp", imgPath, collection, ref cookie);

            Uri url = new Uri(baseUrl);
            var cookies = cookie.GetCookies(url);
            if (cookies == null || cookies.Count == 0)
            {
                ShowLog("【Resp】无cookie \r\n");
                return;
            }
            foreach (Cookie item in cookies)
            {
                ShowLog("【Resp】" + item.Name + "   " + item.Value + "\r\n");
            }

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

            string datiUrl = GetCourseCatalogUrl(centerHtml);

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

            var danList = FileHelper.ReadDaAn(DaAnPath);

            ShowLog("共获取到【"+ danList.Count+ "】道答案");
            ShowLog("共获取到【" + list.Count + "】道题");

            foreach (var item in danList)
            {
                ShowLog("【第"+ item.Key + "题】");
                if(list.Count < item.Key)
                {
                    break;
                }
                if(list[item.Key - 1] == null)
                {
                    continue;
                }
               
                string url = list[item.Key - 1];
                if(string.IsNullOrEmpty(url))
                {
                    ShowLog("【" + item.Key + "】已通过");
                    return;
                }


                if(list[item.Key - 1].StartsWith("/") || list[item.Key - 1].StartsWith("\\"))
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
                string jiaoJuanHtml = RequestHelper.HttpPostDataNoCookie(jiaoJuanUrl, "a.bmp", imgPath, collection, cookie);
                ShowLog("第【" + item.Key + "】交卷返回" + jiaoJuanHtml);
            }
        }

        string DaAnPath = "";
        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;//该值确定是否可以选择多个文件
            dialog.Title = "请选择答案文本";
            dialog.Filter = "所有文件(*.txt)|*.txt";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                DaAnPath = dialog.FileName;
            }
        }

        //string shipinUrl = "http://5y.lingnan.edu.cn/PublicHtml/CoureStudyLm/000014/Plan/105790_000014_admin_Study.html?_=1617027497046";
   
        //string shipinDataUrl = "http://5y.lingnan.edu.cn/TCenter/UScoreCStudy?rnd=EBbBiDK4fTpP&_=1617027497176";



        private string GetCourseCatalogUrl(string html)
        {
            var parser = new HtmlParser();
            IHtmlDocument doc = parser.ParseDocument(html);
            var js = doc.All.Where(x => x.GetType().ToString() == "AngleSharp.Html.Dom.HtmlScriptElement" && x.InnerHtml.Contains("var cid") && x.InnerHtml.Contains("var userid")).FirstOrDefault();

            string str = js.InnerHtml.Substring(0, 300);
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
            string url = str.Substring(one4 + 6, two4 - one4 - 6).Trim().Trim(';').Trim('\'').Replace("cid", cid).Replace("unitid", unitid).Replace("userid", userid).Replace("+", "").Replace("\"", "").Replace(" ", "");

            return url;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!VerifiyUrl())
            {
                return;
            }

            string courseUrl = baseUrl + "/Shiti/CourseCatalog?rnd=mEn7HPSSFHJr&_=1617203684698";

            var courseHtml = RequestHelper.SendDataByGETAjax(courseUrl, "", cookie);

            string shipinUrl = GetCourseCatalogUrl(courseHtml);

            ShowLog("【视频URL】" + shipinUrl);

            var shipinHtml = RequestHelper.SendDataByGETAjax(shipinUrl, "", cookie);

            var parser = new HtmlParser();
            IHtmlDocument shipinDoc = parser.ParseDocument(shipinHtml);

            List<Selector> daanList = new List<Selector>();

            var codes = shipinDoc.QuerySelectorAll("li .catalog_icon img").Where(x => x.GetAttribute("alt") == "视频" && (x.GetAttribute("title") == null ? "" : x.GetAttribute("title")).Contains("未观看")).Select(x => x.ParentElement).Select(tag => tag.GetAttribute("onclick").Replace("cinfoplan(", "").Replace(")", "")).ToList();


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
                var split = item.Replace("'","").Split(',');

                var video = shiPinList.uslist.Where(x => x.lmguid == split[0] && x.usvlst.Select(u => u.videolabel).Contains(split[1])).FirstOrDefault();

                if (video != null)
                {
                    ShowLog("第【" + i + "】个视频已观看");
                    continue;
                }

                for (int j = 0; j < 5; j++)
                {
                    var jilu = RequestHelper.GetHtmlResponseNoCookie(baseUrl + "/Statistics/update_CourseExamUScore_videoviewshu?lmguid="+ split[0] + "&&lmid=3&rnd=TJHwEDWkPBt2&_=1617019259077", cookie);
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
        }
    }
}
