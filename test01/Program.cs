using System.Buffers.Text;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace test01
{


class Program
    {
        static void Main(string[] args)
        {
            string name = "Linkey";
            int num = name.IndexOf(':');
            Console.WriteLine(num);
            int aa = GetHashCode(name);
            Console.WriteLine(aa);
        }
        public static int GetHashCode(string name)
        {
            int num = 0;
            if (name != null)
            {
                for (int i = name.Length - 1; i >= 0; i--)
                {
                    char c = name[i];
                    if (c == ':')
                    {
                        break;
                    }
                    num += (num << 7 ^ (int)c);
                }
                num -= num >> 17;
                num -= num >> 11;
                num -= num >> 5;
            }
            return num;
        }


    }

}

