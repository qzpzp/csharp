using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MenMenDaTi
{
    public class CaozuoHelper
    {

        public static string Decode(string Key, string DecryptText)
        {
            var IV = new byte[] { 0x12, 0x34, 0x56, 120, 0x90, 0xab, 0xcd, 0xef };
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(Key.Substring(0, 8));
                byte[] iV = IV;
                byte[] buffer3 = Convert.FromBase64String(DecryptText);
                DESCryptoServiceProvider provider = new DESCryptoServiceProvider();
                MemoryStream stream = new MemoryStream();
                CryptoStream stream2 = new CryptoStream(stream, provider.CreateDecryptor(bytes, iV), CryptoStreamMode.Write);
                stream2.Write(buffer3, 0, buffer3.Length);
                stream2.FlushFinalBlock();
                return Encoding.UTF8.GetString(stream.ToArray());
            }
            catch
            {
                return string.Empty;
            }
        }


        public static string Encode(string Key, string ClearText)
        {

            byte[] bytes = Encoding.UTF8.GetBytes(Key.Substring(0, 8));
            byte[] rgbIV = new byte[] { 0x12, 0x34, 0x56, 120, 0x90, 0xab, 0xcd, 0xef }; ;
            byte[] buffer = Encoding.UTF8.GetBytes(ClearText);
            try
            {
                DESCryptoServiceProvider provider = new DESCryptoServiceProvider();
                MemoryStream stream = new MemoryStream();
                CryptoStream stream2 = new CryptoStream(stream, provider.CreateEncryptor(bytes, rgbIV), CryptoStreamMode.Write);
                stream2.Write(buffer, 0, buffer.Length);
                stream2.FlushFinalBlock();
                return Convert.ToBase64String(stream.ToArray());
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string format_datetime(object dtime, int format_type)
        {
            DateTime time = Converter.to_dtime(dtime);
            switch (format_type)
            {
                case 1:
                    return (time.Year.ToString() + "-" + time.Month.ToString() + "-" + time.Day.ToString());

                case 2:
                    return (time.Hour.ToString() + ":" + time.Minute.ToString() + ":" + time.Second.ToString());

                case 3:
                    return (time.Hour.ToString() + "时" + time.Minute.ToString() + "分");

                case 4:
                    return (time.Year.ToString() + "年" + time.Month.ToString() + "月" + time.Day.ToString() + "日 " + time.Hour.ToString() + "时" + time.Minute.ToString() + "分");

                case 5:
                    return string.Concat(new object[] { time.Year.ToString(), "-", time.Month.ToString(), "-", time.Day.ToString(), " ", time.Hour.ToString(), ":", time.Minute.ToString(), ":", time.Second });

                case 6:
                    return (format_int((long)time.Year, 4) + format_int((long)time.Month, 2) + format_int((long)time.Day, 2) + "_" + format_int((long)time.Hour, 2) + format_int((long)time.Minute, 2) + format_int((long)time.Second, 2));

                case 7:
                    return (format_int((long)time.Year, 4) + format_int((long)time.Month, 2) + format_int((long)time.Day, 2) + format_int((long)time.Hour, 2) + format_int((long)time.Minute, 2) + format_int((long)time.Second, 2) + format_int((long)time.Date.Millisecond, 4));

                case 8:
                    return (((time.Year.ToString().Length > 2) ? time.Year.ToString().Substring(2, 2) : time.Year.ToString()) + "/" + time.Month.ToString() + "/" + time.Day.ToString() + " " + time.Hour.ToString() + ":" + time.Minute.ToString());

                case 9:
                    return (time.Month.ToString() + "/" + time.Day.ToString());
            }
            return (time.Year.ToString() + "年" + time.Month.ToString() + "月" + time.Day.ToString() + "日");
        }


        public static string format_int(long val, int wid)
        {
            if (wid < 1)
            {
                return "";
            }
            string str = "";
            for (int i = 1; i <= wid; i++)
            {
                if (val == 0L)
                {
                    str = "0" + str;
                }
                else
                {
                    str = ((val % 10L)).ToString() + str;
                    val /= 10L;
                }
            }
            if (val > 0L)
            {
                return "";
            }
            return str;
        }
    }
}
