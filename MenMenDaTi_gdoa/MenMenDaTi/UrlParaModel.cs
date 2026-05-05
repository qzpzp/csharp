using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace MenMenDaTi
{
    public class UrlParaModel
    {
        public string GetPA(Dictionary<string, string> dic)
        {
            string str = "";
            foreach (var item in dic)
            {
                if (str.Length > 0)
                {
                    str = str + "\x0004";
                }
                str = str + item.Key + "\x0005" + item.Value;
            };
            string cd = Format.format_datetime(DateTime.Now, 5);
            str = str + "\x0004" + "CD" + "\x0005" + cd;
            return HttpUtility.UrlEncode(DESEncoder.encodecmd(str));
        }
    }
}
