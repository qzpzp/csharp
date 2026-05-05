using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenMenDaTi
{
    public class DESEncoder
    {
        public DESEncoder()
        {
        }

        public static string decodecmd(object obj)
        {
            try
            {
                return CaozuoHelper.Decode("wxkdijpa", Convert.ToString(obj).TrimEnd(new char[0]));
            }
            catch
            {
                return "";
            }
        }

        public static string encodecmd(object obj)
        {
            try
            {
                return CaozuoHelper.Encode("wxkdijpa", Convert.ToString(obj).TrimEnd(new char[0]));
            }
            catch
            {
                return "";
            }
        }
    }
}
