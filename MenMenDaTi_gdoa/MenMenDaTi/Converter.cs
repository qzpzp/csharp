using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenMenDaTi
{
    public class Converter
    {
        public Converter()
        {
        }

        public static string clear_empty(object obj)
        {
            try
            {
                return Convert.ToString(obj).Replace("&nbsp;", "").TrimEnd(new char[0]).TrimStart(new char[0]);
            }
            catch
            {
                return "";
            }
        }

        public static string getdayofweek(DateTime dt) =>
            new string[] { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六" }[Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"))].ToString();

        public static int getschtermweek(DateTime sdate, DateTime dnow)
        {
            if (dnow.Year < sdate.Year)
            {
                return 0;
            }
            if (dnow.Year == sdate.Year)
            {
                int num = getweekofyear(sdate);
                return ((getweekofyear(dnow) - num) + 1);
            }
            DateTime dt = new DateTime(dnow.Year, 1, 1);
            dt = dt.AddDays(-1.0);
            int num4 = getweekofyear(sdate);
            int num5 = getweekofyear(dt);
            Convert.ToInt32(dt.AddDays(1.0).DayOfWeek.ToString("d"));
            int num6 = getweekofyear(dnow);
            int num7 = ((num5 - num4) + 1) + num6;
            if (num6 != 0)
            {
                num7--;
            }
            return num7;
        }

        public static int getweekofyear(DateTime dt)
        {
            int dayOfYear = dt.DayOfYear;
            DateTime time = new DateTime(dt.Year, 1, 1);
            return ((((dayOfYear - time.DayOfWeek) - dt.DayOfWeek) / 7) + 2);
        }

        public static string list2str_html(List<string> ls)
        {
            string str = "";
            int num = 0;
            foreach (string str2 in ls)
            {
                num++;
                object obj2 = str;
                str = string.Concat(new object[] { obj2, num, "、", str2, "<br>" });
            }
            return str;
        }

        public static string list2str_js(List<string> ls)
        {
            string str = "";
            int num = 0;
            foreach (string str2 in ls)
            {
                num++;
                object obj2 = str;
                str = string.Concat(new object[] { obj2, num, "、", str2, "\r\n" });
            }
            return str;
        }

        public static string list2str_sql(List<string> ls, string ch)
        {
            string str = "";
            int num = 0;
            if (ls.Count < 1)
            {
                return "";
            }
            if (ls.Count == 1)
            {
                return (" cid='" + ls[0] + "'");
            }
            str = " cid in (";
            foreach (string str2 in ls)
            {
                num++;
                if (num > 1)
                {
                    str = str + ch;
                }
                str = str + " " + str2 + " ";
            }
            return (str + ")");
        }

        public static string qidlist2where(List<string> qidlist)
        {
            if (qidlist.Count < 1)
            {
                return "";
            }
            string str = "";
            foreach (string str2 in qidlist)
            {
                if (str.Length > 0)
                {
                    str = str + ",";
                }
                str = str + "'" + str2 + "'";
            }
            return ("(" + str + ")");
        }

        public static string stype2tbname(string stype)
        {
            switch (stype)
            {
                case "10001":
                case "10002":
                case "10003":
                case "10004":
                case "10005":
                case "10006":
                    return "COpTmTbl";

                case "35001":
                case "35002":
                case "35003":
                case "35004":
                case "35006":
                case "13001":
                case "13008":
                case "13014":
                case "13016":
                case "13021":
                case "13022":
                case "13010":
                case "13011":
                case "13012":
                case "13013":
                case "13050":
                case "13051":
                case "13052":
                case "13057":
                case "13053":
                case "13054":
                case "13055":
                case "13056":
                case "13058":
                case "13059":
                case "13004":
                case "13005":
                case "13002":
                case "13009":
                case "13003":
                case "13007":
                case "13015":
                    return "CEngTmTbl";
            }
            return "";
        }

        public static bool to_bool(object obj)
        {
            try
            {
                return Convert.ToBoolean(obj);
            }
            catch
            {
                return false;
            }
        }

        public static DateTime to_dtime(object obj)
        {
            try
            {
                DateTime time = Convert.ToDateTime(obj);
                if (time.Year < 0x7d1)
                {
                    time = Convert.ToDateTime("2001-1-1");
                }
                return time;
            }
            catch
            {
                return Convert.ToDateTime("2001-1-1");
            }
        }

        public static float to_float(object val)
        {
            try
            {
                return Convert.ToSingle(val);
            }
            catch
            {
                return -1f;
            }
        }

        public static float to_float_0(object val)
        {
            try
            {
                return Convert.ToSingle(val);
            }
            catch
            {
                return 0f;
            }
        }

        public static int to_int(object obj)
        {
            try
            {
                return Convert.ToInt16(obj);
            }
            catch
            {
                return -1;
            }
        }

        public static int to_int_0(object obj)
        {
            try
            {
                return Convert.ToInt16(obj);
            }
            catch
            {
                return 0;
            }
        }

        public static int to_int_1(object obj)
        {
            try
            {
                return Convert.ToInt16(obj);
            }
            catch
            {
                return -1;
            }
        }

        public static long to_long(object obj)
        {
            try
            {
                return Convert.ToInt64(obj);
            }
            catch
            {
                return -1L;
            }
        }

        public static long to_long_0(object obj)
        {
            try
            {
                return Convert.ToInt64(obj);
            }
            catch
            {
                return 0L;
            }
        }

        public static string to_str(object obj)
        {
            try
            {
                return Convert.ToString(obj).TrimEnd(new char[0]);
            }
            catch
            {
                return "";
            }
        }

        public static string to_strTAll(object obj)
        {
            try
            {
                return Convert.ToString(obj).TrimEnd(new char[0]).TrimStart(new char[0]);
            }
            catch
            {
                return "";
            }
        }
    }
}
