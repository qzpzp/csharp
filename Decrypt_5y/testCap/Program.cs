using Decrypt_5y;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace testCap
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string text = @"F:\workspace\pythonProgram\ls\grab_courses\5y_cab\202215504315\3\18\CabTemp\testscore.xml";

            // 生成一个随机的4位数字
            Random random = new Random();
            int randomNumber = random.Next(1000, 10000); // 包括1000，不包括10000
            string newFileName = randomNumber.ToString() + ".xml";

            // 获取目录路径
            string directoryPath = Path.GetDirectoryName(text);

            // 构建新的路径
            string newText = Path.Combine(directoryPath, newFileName);

            Console.WriteLine("原路径: " + text);
            Console.WriteLine("新路径: " + newText);

        }
    }
}
