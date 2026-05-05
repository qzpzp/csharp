using AngleSharp;
using AngleSharp.Html.Parser;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using ICSharpCode.SharpZipLib.Zip;

namespace Common
{
    public class CommonHelper
    {
        public static Dictionary<string, string> ParseQueryString(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new ArgumentNullException("url");
            }
            var uri = new Uri(url);
            if (string.IsNullOrWhiteSpace(uri.Query))
            {
                return new Dictionary<string, string>();
            }
            //1.去除第一个前导?字符
            var dic = uri.Query.Substring(1)
                    //2.通过&划分各个参数
                    .Split(new char[] { '&' }, StringSplitOptions.RemoveEmptyEntries)
                    //3.通过=划分参数key和value,且保证只分割第一个=字符
                    .Select(param => param.Split(new char[] { '=' }, 2, StringSplitOptions.RemoveEmptyEntries))
                    //4.通过相同的参数key进行分组
                    .GroupBy(part => part[0], part => part.Length > 1 ? part[1] : string.Empty)
                    //5.将相同key的value以,拼接
                    .ToDictionary(group => group.Key, group => string.Join(",", group));

            return dic;
        }
        
        
        
        public static string CreateEncryptedZipToData(string entryName, string stringData, string password)
        {
            string result;
            using (MemoryStream memoryStream = new MemoryStream())
            {
                byte[] inArray;
                using (ZipOutputStream zipOutputStream = new ZipOutputStream(memoryStream))
                {
                    zipOutputStream.Password = password;
                    ZipEntry entry = new ZipEntry(entryName);
                    zipOutputStream.PutNextEntry(entry);
                    using (StreamWriter streamWriter = new StreamWriter(zipOutputStream))
                    {
                        streamWriter.Write(stringData);
                    }
                    zipOutputStream.Finish();
                    zipOutputStream.Close();
                    inArray = memoryStream.ToArray();
                }
                memoryStream.Close();
                string text = Convert.ToBase64String(inArray);
                result = text;
            }
            return result;
        }

        public static Bitmap Base64Img(string base64, int width, int height)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(base64);
                MemoryStream s = new MemoryStream(bytes, true);
                s.Write(bytes, 0, bytes.Length);

                Image a = new Bitmap(s);

                Bitmap bit = new Bitmap(width, height);
                Graphics g = Graphics.FromImage(bit);//从指定的 Image 创建新的 Graphics(绘图)。
                g.DrawImage(a, new Rectangle(0, 0, bit.Width, bit.Height), new Rectangle(0, 0, a.Width, a.Height), GraphicsUnit.Pixel);
                return bit;
            }
            catch
            {
                return null;
            }
        }


        /// <summary>
        /// 秒级时间戳（长度10位）
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns>int64</returns>
        public static long ToUnixTimeStamp(DateTime dateTime)
        {
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1)); // 当地时区
            long timeStamp = (long)(dateTime - startTime).TotalSeconds; // 相差秒数
            return timeStamp;
        }

        /// <summary>
        /// 将秒级时间戳（10位）转换为时间
        /// </summary>
        /// <param name="unixTimeStamp"></param>
        /// <returns></returns>
        public static DateTime ToUnixDateTime(long unixTimeStamp)
        {
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1)); // 当地时区
            DateTime dt = startTime.AddSeconds(unixTimeStamp);
            return dt;
        }

        /// <summary>
        /// 毫秒级时间戳 13位
        /// </summary>
        /// <param name="bflag"></param>
        /// <returns></returns>
        public static long ToUnixTimeStamp13(DateTime dateTime)
        {
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1)); // 当地时区
            return (long)(dateTime - startTime).TotalMilliseconds; // 相差秒数
        }

        public static string EncryptMD5(string str)
        {
            MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
            byte[] data = md5Hasher.ComputeHash(Encoding.UTF8.GetBytes(str));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));//转化为小写的16进制
            }
            return sBuilder.ToString();
        }
        public static string encrypt(string str)
        {
            try
            {
                MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
                byte[] bytValue, bytHash;
                bytValue = System.Text.Encoding.UTF8.GetBytes(str);
                bytHash = md5.ComputeHash(bytValue);
                md5.Clear();
                string sTemp = "";
                for (int i = 0; i < bytHash.Length; i++)
                {
                    sTemp += bytHash[i].ToString("X").PadLeft(2, '0');
                }
                str = sTemp.ToLower();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return str;
        }

        public static string ToParameter(object source)
        {
            var buff = new StringBuilder(string.Empty);
            if (source == null)
                return "";
            foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(source))
            {
                object value = property.GetValue(source);
                if (value != null)
                {
                    buff.Append(WebUtility.UrlEncode(property.Name) + "=" + WebUtility.UrlEncode(value + "") + "&");
                }
            }
            return buff.ToString().Trim('&');
        }



        public static string DecodeUnicode(string s)
        {
            Regex reUnicode = new Regex(@"\\u([0-9a-fA-F]{4})", RegexOptions.Compiled);

            return reUnicode.Replace(s, m =>
            {
                short c;
                if (short.TryParse(m.Groups[1].Value, System.Globalization.NumberStyles.HexNumber, CultureInfo.InvariantCulture, out c))
                {
                    return "" + (char)c;
                }
                return m.Value;
            });
        }




        public static string ToBase64(string str)
        {
            byte[] b = Encoding.UTF8.GetBytes(str);
            //转成 Base64 形式的 System.String  
            str = Convert.ToBase64String(b);
            return str;
        }
        
        
        //------------------------------------------------------------------
        
        
        // "85213800"
        /*
        public static bool IsWhiteSpace(char c)
        {
            if (char.IsLatin1(c))
            {
                return char.IsWhiteSpaceLatin1(c);
            }
            return CharUnicodeInfo.IsWhiteSpace(c);
        }
        
        private static bool IsWhiteSpaceLatin1(char c)
        {
            return c == ' ' || (c >= '\t' && c <= '\r') || c == '\u00a0' || c == '\u0085';
        }
        
        
        
        private static bool IsBOMWhitespace(char c)
        {
            return false;
        }
        
        
        
        private string TrimHelper(int trimType)
        {
            int num = this.Length - 1;
            int num2 = 0;
            if (trimType != 1)
            {
                num2 = 0;
                while (num2 < this.Length && (char.IsWhiteSpace(this[num2]) || string.IsBOMWhitespace(this[num2])))
                {
                    num2++;
                }
            }
            if (trimType != 0)
            {
                num = this.Length - 1;
                while (num >= num2 && (char.IsWhiteSpace(this[num]) || string.IsBOMWhitespace(this[num2])))
                {
                    num--;
                }
            }
            return this.CreateTrimmedString(num2, num);
        }
        
        
        private string CreateTrimmedString(int start, int end)
        {
            int num = end - start + 1;
            if (num == this.Length)
            {
                return this;
            }
            if (num == 0)
            {
                return string.Empty;
            }
            return this.InternalSubString(start, num);
        }
        
        
        public string TrimEnd(params char[] trimChars)
        {
            if (trimChars == null || trimChars.Length == 0)
            {
                return this.TrimHelper(1);
            }
            return this.TrimHelper(trimChars, 1);
        }
        
        public static string DecodeDES(string Key, string DecryptText)
        {
            return null;
        }
        
        public string Substring(int startIndex, int length)
        {
            if (startIndex < 0)
            {
                throw new ArgumentOutOfRangeException("startIndex", Environment.GetResourceString("ArgumentOutOfRange_StartIndex"));
            }
            if (startIndex > this.Length)
            {
                throw new ArgumentOutOfRangeException("startIndex", Environment.GetResourceString("ArgumentOutOfRange_StartIndexLargerThanLength"));
            }
            if (length < 0)
            {
                throw new ArgumentOutOfRangeException("length", Environment.GetResourceString("ArgumentOutOfRange_NegativeLength"));
            }
            if (startIndex > this.Length - length)
            {
                throw new ArgumentOutOfRangeException("length", Environment.GetResourceString("ArgumentOutOfRange_IndexLength"));
            }
            if (length == 0)
            {
                return string.Empty;
            }
            if (startIndex == 0 && length == this.Length)
            {
                return this;
            }
            return this.InternalSubString(startIndex, length);
        }
        
        public virtual byte[] GetBytes(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s", Environment.GetResourceString("ArgumentNull_String"));
			}
			int byteCount = this.GetByteCount(s);
			byte[] array = new byte[byteCount];
			int bytes = this.GetBytes(s, 0, s.Length, array, 0);
			return array;
		}
		
		public unsafe override int GetByteCount(string chars)
		{
			if (chars == null)
			{
				throw new ArgumentNullException("s");
			}
			char* ptr = chars;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			return this.GetByteCount(ptr, chars.Length, null);
		}
		
		
				public unsafe override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			if (s == null || bytes == null)
			{
				throw new ArgumentNullException((s == null) ? "s" : "bytes", Environment.GetResourceString("ArgumentNull_Array"));
			}
			if (charIndex < 0 || charCount < 0)
			{
				throw new ArgumentOutOfRangeException((charIndex < 0) ? "charIndex" : "charCount", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (s.Length - charIndex < charCount)
			{
				throw new ArgumentOutOfRangeException("s", Environment.GetResourceString("ArgumentOutOfRange_IndexCount"));
			}
			if (byteIndex < 0 || byteIndex > bytes.Length)
			{
				throw new ArgumentOutOfRangeException("byteIndex", Environment.GetResourceString("ArgumentOutOfRange_Index"));
			}
			int byteCount = bytes.Length - byteIndex;
			if (bytes.Length == 0)
			{
				bytes = new byte[1];
			}
			char* ptr = s;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			fixed (byte* ptr2 = bytes)
			{
				return this.GetBytes(ptr + charIndex, charCount, ptr2 + byteIndex, byteCount, null);
			}
			array {byte[0x00000008]}
			0x38
            0x35
            0x32
            0x31
            0x33
            0x38
            0x30
            0x30
            
            public unsafe static byte[] FromBase64String(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			char* ptr = s;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			return Convert.FromBase64CharPtr(ptr, s.Length);
		}
		
		private unsafe static byte[] FromBase64CharPtr(char* inputPtr, int inputLength)
		{
			while (inputLength > 0)
			{
				int num = (int)inputPtr[inputLength - 1];
				if (num != 32 && num != 10 && num != 13 && num != 9)
				{
					break;
				}
				inputLength--;
			}
			int num2 = Convert.FromBase64_ComputeResultLength(inputPtr, inputLength);
			byte[] array = new byte[num2];
			fixed (byte* ptr = array)
			{
				int num3 = Convert.FromBase64_Decode(inputPtr, inputLength, ptr, num2);
			}
			return array;
		}

        */

    }
}




