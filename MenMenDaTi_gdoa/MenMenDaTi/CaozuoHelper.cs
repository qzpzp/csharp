using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace MenMenDaTi
{   


    public class CaozuoHelper
    {

        
        public static string smethod_1(string Key, string DecryptText)
        {
            var IV  = new byte[] 
            {
                18,
                52,
                86,
                120,
                144,
                171,
                205,
                239
            };
            string result;
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(Key.Substring(0, 8));
                byte[] iv = IV;
                byte[] array = Convert.FromBase64String(DecryptText);
                DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
                MemoryStream memoryStream = new MemoryStream();
                CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateDecryptor(bytes, iv), CryptoStreamMode.Write);
                cryptoStream.Write(array, 0, array.Length);
                cryptoStream.FlushFinalBlock();
                result = Encoding.UTF8.GetString(memoryStream.ToArray());
            }
            catch
            {
                result = string.Empty;
            }
            return result;
        }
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
        public static string SerializeObject(object o, byte Format = 0)
        {   
            IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter();
            isoDateTimeConverter.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            return JsonConvert.SerializeObject(o, (Format == 0) ? Formatting.None : Formatting.Indented, new JsonConverter[]
            {
                isoDateTimeConverter
            });
        }
        
        public static string EncryptTextFromtext(string encryptString, string sKey)
        {
            string result;
            try
            {
                byte[] rgbIV = new byte[]
                {
                    18,
                    52,
                    86,
                    120,
                    144,
                    171,
                    205,
                    239
                };
                DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
                descryptoServiceProvider.Key = Encoding.UTF8.GetBytes(sKey.Substring(0, 8));
                byte[] bytes = Encoding.UTF8.GetBytes(encryptString);
                MemoryStream memoryStream = new MemoryStream();
                CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateEncryptor(descryptoServiceProvider.Key, rgbIV), CryptoStreamMode.Write);
                cryptoStream.Write(bytes, 0, bytes.Length);
                cryptoStream.FlushFinalBlock();
                result = Convert.ToBase64String(memoryStream.ToArray());
            }
            catch (Exception ex)
            {
                result = "-1";
            }
            return result;
        }
        // 选择流读取
        public static Stream DecryptxmlEncodingdefault(string sInputFilename, string sKey)
        {
            Stream result;
            try
            {
                DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
                descryptoServiceProvider.Key = Encoding.Default.GetBytes(sKey);
                descryptoServiceProvider.IV = Encoding.Default.GetBytes(sKey);
                FileStream stream = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
                ICryptoTransform transform = descryptoServiceProvider.CreateDecryptor();
                result = new CryptoStream(stream, transform, CryptoStreamMode.Read);
            }
            catch (Exception ex)
            {
                result = null;
            }
            return result;
        }
        
        
        public static string DecryptTextFromFile(string FileName, string keystring)
        {
            string text = "";
            FileStream fileStream = File.Open(FileName, FileMode.Open);
            StreamReader streamReader = new StreamReader(fileStream);
            try
            {
                text = streamReader.ReadToEnd();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                streamReader.Close();
                fileStream.Close();
            }
            
            string result;
            try
            {
                DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
                descryptoServiceProvider.Key = Encoding.ASCII.GetBytes(keystring);
                descryptoServiceProvider.IV = Encoding.ASCII.GetBytes(keystring);
                byte[] array = Convert.FromBase64String(text);
                MemoryStream memoryStream = new MemoryStream();
                CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateDecryptor(), CryptoStreamMode.Write);
                cryptoStream.Write(array, 0, array.Length);
                cryptoStream.FlushFinalBlock();
                text = Encoding.Unicode.GetString(memoryStream.ToArray());
                result = text;
            }
            catch (CryptographicException ex2)
            {
                Console.WriteLine("A Cryptographic error occurred: {0}", ex2.Message);
                Console.WriteLine(string.Format("解密文件:{0}出错", FileName), 16, true);
                result = "";
            }
            catch (UnauthorizedAccessException ex3)
            {
                Console.WriteLine("A file error occurred: {0}", ex3.Message);
                result = "";
            }
            return result;
        }
    }
}
