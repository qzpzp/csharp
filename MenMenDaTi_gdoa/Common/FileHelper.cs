using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class FileHelper
    {
        // 读操作
        public static string Read(string strReadFilePath)
        {
            StreamReader srReadFile = new StreamReader(strReadFilePath);

            string strReadLine = "";
            // 读取流直至文件末尾结束
            while (!srReadFile.EndOfStream)
            {
                strReadLine += srReadFile.ReadLine(); //读取每行数据
            }

            // 关闭读取流文件
            srReadFile.Close();
            return strReadLine;
        }

        public static Dictionary<int, List<string>> ReadDaAn(string strReadFilePath)
        {
            Dictionary<int,List<string>> dic = new Dictionary<int, List<string>>();

            List<string> danList = null;
            StreamReader srReadFile = new StreamReader(strReadFilePath);
            int num = 0;
            // 读取流直至文件末尾结束
            while (!srReadFile.EndOfStream)
            {
                string line = srReadFile.ReadLine();//读取每行数据
                if (!string.IsNullOrEmpty(line))
                {
                    if (line.Contains("【【"))
                    {
                        string numberString = System.Text.RegularExpressions.Regex.Replace(line, @"[^0-9]+", "");

                        if (danList != null)
                        {
                            dic.Add(num, danList);
                            num = int.Parse(numberString);
                        }
                        else
                        {
                            num = int.Parse(numberString);
                        }
                        danList = new List<string>();
                    }
                    else
                    {
                        danList.Add(line);
                    }
                }
            }
            if(srReadFile.EndOfStream){
                dic.Add(num, danList);
            }

            // 关闭读取流文件
            srReadFile.Close();
            return dic;
        }
    }
}
