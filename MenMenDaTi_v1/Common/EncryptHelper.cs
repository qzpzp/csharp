using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class EncryptHelper
    {

        /// <summary>
        /// 字符串转换为16进制字符
        /// </summary>
        /// <param name="s"></param>
        /// <param name="encode"></param>
        /// <returns></returns>
        public static string StringToBase64(string s)
        {
            byte[] b = Encoding.UTF8.GetBytes(s);
            //转成 Base64 形式的 System.String  
            return Convert.ToBase64String(b);
        }





        /// <summary>
        /// 16进制字符转换为字符串
        /// </summary>
        /// <param name="hs"></param>
        /// <param name="encode"></param>
        /// <returns></returns>
        public static string Base64ToString(string a)
        {
            byte[] c = Convert.FromBase64String(a);
            return Encoding.UTF8.GetString(c);
        }
        
        
        
        
        
    }
}
