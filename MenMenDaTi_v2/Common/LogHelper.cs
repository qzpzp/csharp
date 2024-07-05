using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class LogHelper
    {
        public static void SaveFile(string strInPut)
        {
            try
            {
                string path = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Log\\Log.txt");
                string direct = Path.GetDirectoryName(path);
                if (!Directory.Exists(direct))
                {
                    Directory.CreateDirectory(direct);
                }
                TextWriter output = File.AppendText(path); //文件中添加字符串
                output.Write(strInPut);
                // output.WriteLine(strInPut);
                output.Close();
            }
            catch(Exception ex)
            {
                throw new Exception("记录日志出错:" + ex.Message);
            }
        }
    }
}
