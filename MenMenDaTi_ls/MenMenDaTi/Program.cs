using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace MenMenDaTi
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        
            
            
            
            
            
            // string tokenKey = ReqWebService.GetTokenKey(
            //     "http://202.192.128.102//TCenter/GetKaoshiToken?linkey=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyaWQiOiIyMDIyMTU1MDQzMTUiLCJsbWd1aWQiOiJDUzAwMDAwMDIwMTYxNDExMzYwNzkyMjc3Mzc3MzkyNjQiLCJsbWlkIjoiMyIsImNpZCI6IjIwMTYxNCIsInVuaXRpZCI6IjEwNTc5MCIsIlRva2VuRGF0ZSI6IjIwMjQtMTAtMTYgMTc6NDI6MTEiLCJleHAiOjE3MjkwODM3MzEsImlzcyI6Imthb3NoaSJ9.8qr0DwdaOK3Zh5ulobd8WfrESuKlDl7h7vB-KhqyukI");
            // Console.WriteLine(tokenKey);
           
            /* lpa = "qD6J/RiJhiLkbsGzgdQVGApUAFDaqU+B01iIJnmBRK2hUXn6l2/RbcIrRHS4IOUHK4SWIwDpvvzKguu1bRlpSl+IL4iyouJOjnEBmG4+dIZBOulBTDD8ioTUHWoIu1u2JfVXbpmNvC0LfKPuCdc1rZFnGjBCALZHGkrG4haL/hzgzxokb19+Bn8pKFPz1YqhQtine7N1ovdxbNs+iXyO6moouTpXjjCfvkipGEAW4MBee5+xEktc3g==";
            string uspa = "mhnsbmp8VNW2%252blBUsynLQSHcrhY2qkh%252fiZpqdnRDmHntbwuCKFRdceUwoW8KwP5AKoxTOB8nKfBx1X7zPf1WF7ZsiWOIq9yf9AO5MaMTMcZJCnx2V9eL%252byhNLipGRFlbB6Ki%252bekZs7I%253d";
            string key = "85213800";
            string lpaText = CaozuoHelper.Decode(key,lpa);
            string uspaText = CaozuoHelper.Decode(key,uspa);
            Console.WriteLine(lpaText);
            Console.WriteLine(uspaText);


            string spa = "v3uEvOiMPMt9axaFXll3bKMhwXi215ASala8Qh9tryb6Kqm48djrOd3K5dXISAcIMzDOC4PdPI59PQMeD8cdcXSyFABfS/BSrnMqXLIPMfjRCTaEAgIr40H2J6h1nvU+Nkm1cEBJQ0EEHfyZw+efnCvdRvrBUayKqpLFnwO7eoTeGH8sHzedqEJiNXvp5cAmAOwLdcVEZpwpOxzbFuHlv0/VKAr18DiRRcV7S7FwiCHau9M6Afzb1ry46buut+CuisG1rCh1oH4nvrBa24WTba8E56hToGIVHYbU9DeO6QLymgOP1mIeH0STlM2WxXaXa0lmJOiMWkFfhppdiiQR3PsC4ij6owx8gltugfgSyg7h2bKXa44krGllIoYDRy7c1ZITfwNndv4k1bZaEVhA58w+BOYSZzXBHP0Ks138mmNKmDHo8yg+RmO9Hxc36TwEp5qCViYofgUhcomxUuVSa8zPIX615gVsuxgkUuIYpsjsYP0QBDdNSwYAt3YAeNRakxVSDZh2xGHkPyzUUdOihfgSTKHVZ82ATXmcgfsrGZh300M/yjYLLisUgSeS8T4rixw+AHBobqSjHfo40Gw0gOksfjIH5d9r1u2u4q1UJx0EZWWKjnP41ILJ8ukxCCsfonACAThxiCPLMjk0CqKRH88LZcJtZ288T5oCT07OOXQBYpEaiVmIY0hkXenbuICVG/06bmvNzHydLovxhpdmNzAZeSFR82MrBylC5wcocf8coeGO8u0A6mw2MhCd+5LOGSXA/2Z+W59Y/gRipE0D2Aoqg2kzImkjbfYB91Z880YVcRBfxMUxx8SfuG+B+MUwkzrHVMV9P0vR6oU9TSaiKl6ExK44VR0AcluA8rh6xhWb+YMzrCjwZRpPWgVZah1TM7afPJVVFGJ5z4rN5tORTK7bYnmnY24uaeKqZ3TcD5zaF5RNjaxlBjbypgZGVDBl3YxZZBP+u/pmPyqKNVeG735pyCwboR9I9P0cY/H08/nLjViSnyrtoL3ngWKQ/xHwlzTe0xBRCudWQUgPOTaIsq76u1tO4H4/Ysx1+ZvyJDxntQ6OmEgTXF/XmMECktkaIIjR8/L8+OO5a1fvMg6Bq7BHsUApt8XdVkcxwah2M6jxtMuD/JW8vxSqn/ew3rQqmYjk6qRCZQ8OKm+EO8/1zBb4EPZT7GtV4Sn0NQuii8Sf3xhzIB/+Vyd4G0VWMhcasBbwf2QoltgxXtxZkP0RsxAm9VEZxUTZEl+zw0Tsa13889/ghKQKA6T7bYNjDFX8j1Z+8efHPrbNm144KN9ACMlbXjCqH7bh0VcePjYtuqpKyGkClr+MYtnfp/HmWVNgG96XV6gsR+tuhOGQtjq6dyOAVBf56gW885SSGqAhlLDRb8PzfqTsS4t1gZnocwviHYCYLiFjR/4e4+Hjs0EbXYwo64GGyunhoFzdrYeVYgDuIH654XDRPwPcS0Edx1XCbwfExVF2S52ejfDQ5yo18VOsqFV068YEtXnSGAshKFJWNVsoH9uECJBPKWI9TQAcc18TXo5gzboxP7eOoRN34ntirZDWLB0yhDqJFSyrD1xYn2SOmFTvfpMbfUmHUUjfgi38fKRraaG+GTJPbR/s2xRKc9Zrg1BHwGC/t9R+dKMk0aKZJwxhxJHI9LIxg8359Nk3F1AJEv76tTAfEGwRmOhCyQspiT+a8vOmOSe7PksYwS/FHFh06VkPQath75W7ZbLDwIktWX4p8YOuVvmEW/4EHsEtLKkw";
            string spaText = CaozuoHelper.Decode(key,spa);
            Console.WriteLine(spaText);
            var array = spaText.Split('▲');
            string downUrl = array[0].Replace("●", "").Replace("/3/", "//exam/000014/Test/3/") + ".cab";
            Console.WriteLine(downUrl);
            string spa = "v3uEvOiMPMt9axaFXll3bKMhwXi215ASala8Qh9tryb6Kqm48djrOd3K5dXISAcIMzDOC4PdPI59PQMeD8cdcXSyFABfS/BSrnMqXLIPMfjRCTaEAgIr40H2J6h1nvU+Nkm1cEBJQ0EEHfyZw+efnCvdRvrBUayKqpLFnwO7eoTeGH8sHzedqEJiNXvp5cAmAOwLdcVEZpwpOxzbFuHlv0/VKAr18DiRRcV7S7FwiCHau9M6Afzb1ry46buut+CuisG1rCh1oH4nvrBa24WTba8E56hToGIVHYbU9DeO6QLymgOP1mIeH0STlM2WxXaXa0lmJOiMWkFfhppdiiQR3PsC4ij6owx8gltugfgSyg7h2bKXa44krGllIoYDRy7c1ZITfwNndv4k1bZaEVhA58w+BOYSZzXBHP0Ks138mmNKmDHo8yg+RmO9Hxc36TwEp5qCViYofgUhcomxUuVSa8zPIX615gVsuxgkUuIYpsjsYP0QBDdNSwYAt3YAeNRakxVSDZh2xGHkPyzUUdOihfgSTKHVZ82ATXmcgfsrGZh300M/yjYLLisUgSeS8T4rixw+AHBobqSjHfo40Gw0gOksfjIH5d9r1u2u4q1UJx0EZWWKjnP41ILJ8ukxCCsfonACAThxiCPLMjk0CqKRH88LZcJtZ288T5oCT07OOXQBYpEaiVmIY0hkXenbuICVG/06bmvNzHydLovxhpdmNzAZeSFR82MrBylC5wcocf8coeGO8u0A6mw2MhCd+5LOGSXA/2Z+W59Y/gRipE0D2Aoqg2kzImkjbfYB91Z880YVcRBfxMUxx8SfuG+B+MUwkzrHVMV9P0vR6oU9TSaiKl6ExK44VR0AcluA8rh6xhWb+YMzrCjwZRpPWgVZah1TM7afPJVVFGJ5z4rN5tORTK7bYnmnY24uaeKqZ3TcD5zaF5RNjaxlBjbypgZGVDBl3YxZZBP+u/pmPyqKNVeG735pyCwboR9I9P0cY/H08/nLjViSnyrtoL3ngWKQ/xHwlzTe0xBRCudWQUgPOTaIsq76u1tO4H4/Ysx1+ZvyJDxntQ6OmEgTXF/XmMECktkaIIjR8/L8+OO5a1fvMg6Bq7BHsUApt8XdVkcxwah2M6jxtMuD/JW8vxSqn/ew3rQqmYjk6qRCZQ8OKm+EO8/1zBb4EPZT7GtV4Sn0NQuii8Sf3xhzIB/+Vyd4G0VWMhcasBbwf2QoltgxXtxZkP0RsxAm9VEZxUTZEl+zw0Tsa13889/ghKQKA6T7bYNjDFX8j1Z+8efHPrbNm144KN9ACMlbXjCqH7bh0VcePjYtuqpKyGkClr+MYtnfp/HmWVNgG96XV6gsR+tuhOGQtjq6dyOAVBf56gW885SSGqAhlLDRb8PzfqTsS4t1gZnocwviHYCYLiFjR/4e4+Hjs0EbXYwo64GGyunhoFzdrYeVYgDuIH654XDRPwPcS0Edx1XCbwfExVF2S52ejfDQ5yo18VOsqFV068YEtXnSGAshKFJWNVsoH9uECJBPKWI9TQAcc18TXo5gzboxP7eOoRN34ntirZDWLB0yhDqJFSyrD1xYn2SOmFTvfpMbfUmHUUjfgi38fKRraaG+GTJPbR/s2xRKc9Zrg1BHwGC/t9R+dKMk0aKZJwxhxJHI9LIxg8359Nk3F1AJEv76tTAfEGwRmOhCyQspiT+a8vOmOSe7PksYwS/FHFh06VkPQath75W7ZbLDwIktWX4p8YOuVvmEW/4EHsEtLKkw";

            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add("CMD", "80001");
            dic.Add("TM", "2");
            dic.Add("LID", "");
            dic.Add("A", spa);
            dic.Add("B", "True");
            dic.Add("C", "");
            UrlParaModel urlPara = new UrlParaModel();
            string postPa = urlPara.GetPA(dic);
            Console.WriteLine(postPa);
            
            // 首先进行 DES 解密
            string decryptedString = DESEncoder.decodecmd(postPa);

            // 然后进行 URL 解码
            string decodedString = HttpUtility.UrlDecode(decryptedString);

            // 解析解码后的字符串，提取键值对
            Dictionary<string, string> dict = new Dictionary<string, string>();
            string[] pairs = decodedString.Split('\x0004');
            foreach (string pair in pairs)
            {
                if (!string.IsNullOrEmpty(pair))
                {
                    string[] keyValue = pair.Split('\x0005');
                    dict.Add(keyValue[0], keyValue[1]);
                }
            }

            Console.WriteLine("=================================");
            foreach (var item in dict)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }
            */

            
        }
        
    }   
}
