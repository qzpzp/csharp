using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenMenDaTi
{
    public class Format
    {
        public Format()
        {
        }

        public static string DateDiff(DateTime dateTime)
        {
            TimeSpan span = new TimeSpan(dateTime.Ticks);
            DateTime time2 = new DateTime();
            TimeSpan ts = new TimeSpan(time2.Ticks);
            TimeSpan span3 = span.Subtract(ts).Duration();
            return (span3.Days.ToString() + "天" + span3.Hours.ToString() + "小时" + span3.Minutes.ToString() + "分钟" + span3.Seconds.ToString() + "秒");
        }

        public static string DateDiff(DateTime DateTime1, DateTime DateTime2)
        {
            TimeSpan span = new TimeSpan(DateTime1.Ticks);
            TimeSpan ts = new TimeSpan(DateTime2.Ticks);
            TimeSpan span3 = span.Subtract(ts).Duration();
            return (span3.Days.ToString() + "天" + span3.Hours.ToString() + "小时" + span3.Minutes.ToString() + "分钟" + span3.Seconds.ToString() + "秒");
        }

        public static string DateDiffTwo(DateTime dateTime)
        {
            DateTime time = Convert.ToDateTime(DateTime.Now);
            DateTime time2 = Convert.ToDateTime(dateTime);
            TimeSpan span = time.Subtract(time2);
            return (((span.Days > 0) ? (span.Days + "天") : "") + ((span.Hours > 0) ? (span.Hours + "小时") : "") + ((span.Minutes > 0) ? (span.Minutes + "分钟") : "") + ((span.Seconds > 0) ? (span.Seconds + "秒") : "") + ((span.TotalDays > 0.0) ? (span.TotalDays + "前") : ""));
        }

        public static string DateStringFromNow(DateTime dt)
        {
            TimeSpan span = (TimeSpan)(DateTime.Now - dt);
            if (span.TotalDays > 120.0)
            {
                return dt.ToShortDateString();
            }
            if (span.TotalDays > 90.0)
            {
                return "3个月前";
            }
            if (span.TotalDays > 60.0)
            {
                return "2个月前";
            }
            if (span.TotalDays > 30.0)
            {
                return "1个月前";
            }
            if (span.TotalDays > 14.0)
            {
                return "2周前";
            }
            if (span.TotalDays > 7.0)
            {
                return "1周前";
            }
            if (span.TotalDays > 1.0)
            {
                return $"{((int)Math.Floor(span.TotalDays))}天前";
            }
            if (span.TotalHours > 1.0)
            {
                return $"{((int)Math.Floor(span.TotalHours))}小时前";
            }
            if (span.TotalMinutes > 1.0)
            {
                return $"{((int)Math.Floor(span.TotalMinutes))}分钟前";
            }
            if (span.TotalSeconds >= 1.0)
            {
                return $"{((int)Math.Floor(span.TotalSeconds))}秒前";
            }
            return "1秒前";
        }

        public static string format_bool_2_str(bool b)
        {
            if (b)
            {
                return "√";
            }
            return "\x00d7";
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

        public static string format_nodeid2chapter(string nodeid)
        {
            int num = nodeid.Length / 2;
            if (num < 1)
            {
                return Converter.to_int_0(nodeid).ToString();
            }
            string str = "";
            for (int i = 0; i < num; i++)
            {
                int num3 = Converter.to_int_0(nodeid.Substring(i * 2, 2));
                str = str + ((str == "") ? num3.ToString() : ("." + num3));
            }
            return str;
        }

        public static string format_qid(string cid, string stype, long sttype, long maxqid) =>
            (cid + format_str(stype.ToString(), 4) + format_str(sttype.ToString(), 8) + format_str(maxqid.ToString(), 0x10));

        public static string format_str(string val, int wid)
        {
            if (wid < 1)
            {
                return "";
            }
            string str = "";
            for (int i = val.Length + 1; i <= wid; i++)
            {
                str = str + "0";
            }
            return (str + val);
        }

        public static string format_time(int minute)
        {
            string str;
            try
            {
                int num = minute % 60;
                int num2 = minute / 60;
                str = string.Concat(new object[] { num2.ToString(), ":", num, ":00" });
            }
            catch (Exception exception)
            {
                throw exception;
            }
            return str;
        }

        public static string format_time2dtime(long second)
        {
            string str;
            try
            {
                long num = second % 60L;
                long num2 = second / 60L;
                long num3 = num2 % 60L;
                long num4 = num2 / 60L;
                long num5 = num4 / 60L;
                long num6 = num4 % 60L;
                if (num5 > 0L)
                {
                    return string.Concat(new object[] { num5, "天 ", num6.ToString(), ":", num3, ":", num });
                }
                str = string.Concat(new object[] { num6.ToString(), ":", num3, ":", num });
            }
            catch (Exception exception)
            {
                throw exception;
            }
            return str;
        }

        public static float make_ceil(float f, int wei)
        {
            try
            {
                int num = 1;
                for (int i = 1; i <= wei; i++)
                {
                    num *= 10;
                }
                f = (f * num) + 0.5f;
                long num3 = (long)f;
                return ((1f * num3) / ((float)num));
            }
            catch
            {
                return -1f;
            }
        }

        public static long make_long(object d)
        {
            try
            {
                return Converter.to_long_0(make_ceil(Converter.to_float_0(d), 0));
            }
            catch
            {
                return -1L;
            }
        }

        public static float makebfb(object part, object all, int wei = 0)
        {
            float num = Converter.to_float_0(part);
            float num2 = Converter.to_float_0(all);
            if (num2 == 0f)
            {
                return 0f;
            }
            float f = (num / num2) * 100f;
            return make_ceil(f, wei);
        }

        public static string replace_htmltag(string source)
        {
            char[] chArray = new char[source.Length];
            int index = 0;
            bool flag = false;
            for (int i = 0; i < source.Length; i++)
            {
                char ch = source[i];
                switch (ch)
                {
                    case '<':
                        flag = true;
                        break;

                    case '>':
                        flag = false;
                        break;

                    default:
                        if (!flag)
                        {
                            chArray[index] = ch;
                            index++;
                        }
                        break;
                }
            }
            return new string(chArray, 0, index);
        }

        public static string rn2br(string txt)
        {
            if (txt == null)
            {
                return "";
            }
            txt = txt.Replace("\t", "");
            string[] strArray = txt.Split(new char[] { '\n' });
            string str = "";
            foreach (string str2 in strArray)
            {
                if (str2.Length > 0)
                {
                    str = str + "<p>" + str2.TrimStart(new char[0]) + "</p>";
                }
            }
            return str;
        }

        //public static string this[int no]
        //{
        //    get
        //    {
        //        switch (no)
        //        {
        //            case 1:
        //                return "A";

        //            case 2:
        //                return "B";

        //            case 3:
        //                return "C";

        //            case 4:
        //                return "D";

        //            case 5:
        //                return "E";

        //            case 6:
        //                return "F";

        //            case 7:
        //                return "G";

        //            case 8:
        //                return "H";

        //            case 9:
        //                return "I";

        //            case 10:
        //                return "J";

        //            case 11:
        //                return "K";

        //            case 12:
        //                return "L";

        //            case 13:
        //                return "N";

        //            case 14:
        //                return "M";

        //            case 15:
        //                return "O";

        //            case 0x10:
        //                return "P";

        //            case 0x11:
        //                return "Q";

        //            case 0x12:
        //                return "R";

        //            case 0x13:
        //                return "S";

        //            case 20:
        //                return "T";

        //            case 0x15:
        //                return "U";

        //            case 0x16:
        //                return "V";

        //            case 0x17:
        //                return "W";

        //            case 0x18:
        //                return "X";

        //            case 0x19:
        //                return "Y";

        //            case 0x1a:
        //                return "Z";

        //            case 0:
        //                return "?";
        //        }
        //        return "?";
        //    }
        //}

        //public static int this[string selection]
        //{
        //    get
        //    {
        //        if (selection != null)
        //        {
        //            switch (selection.ToUpper())
        //            {
        //                case "1":
        //                case "A":
        //                    return 1;

        //                case "2":
        //                case "B":
        //                    return 2;

        //                case "3":
        //                case "C":
        //                    return 3;

        //                case "4":
        //                case "D":
        //                    return 4;

        //                case "5":
        //                case "E":
        //                    return 5;

        //                case "6":
        //                case "F":
        //                    return 6;

        //                case "7":
        //                case "G":
        //                    return 7;

        //                case "8":
        //                case "H":
        //                    return 8;

        //                case "9":
        //                case "I":
        //                    return 9;

        //                case "10":
        //                case "J":
        //                    return 10;

        //                case "11":
        //                case "K":
        //                    return 11;

        //                case "12":
        //                case "L":
        //                    return 12;

        //                case "13":
        //                case "M":
        //                    return 13;

        //                case "14":
        //                case "N":
        //                    return 14;

        //                case "15":
        //                case "O":
        //                    return 15;

        //                case "16":
        //                case "P":
        //                    return 0x10;

        //                case "17":
        //                case "Q":
        //                    return 0x11;

        //                case "18":
        //                case "R":
        //                    return 0x12;

        //                case "19":
        //                case "S":
        //                    return 0x13;

        //                case "20":
        //                case "T":
        //                    return 20;

        //                case "21":
        //                case "U":
        //                    return 0x15;

        //                case "22":
        //                case "V":
        //                    return 0x16;

        //                case "23":
        //                case "W":
        //                    return 0x17;

        //                case "24":
        //                case "X":
        //                    return 0x18;

        //                case "25":
        //                case "Y":
        //                    return 0x19;

        //                case "26":
        //                case "Z":
        //                    return 0x1a;
        //            }
        //        }
        //        return 0;
        //    }
        //}

        //public static string this[float score]
        //{
        //    get
        //    {
        //        if (score < 0f)
        //        {
        //            return "未测";
        //        }
        //        if (score < 60f)
        //        {
        //            return "不合格";
        //        }
        //        if (score < 85f)
        //        {
        //            return "合格";
        //        }
        //        return "优秀";
        //    }
        //}

        //public static string this[float score]
        //{
        //    get
        //    {
        //        if (score < 0f)
        //        {
        //            return "(不通过)";
        //        }
        //        if (score < 60f)
        //        {
        //            return "(不通过)";
        //        }
        //        if (score < 85f)
        //        {
        //            return "(通过)";
        //        }
        //        return "(掌握)";
        //    }
        //}
    }
}
