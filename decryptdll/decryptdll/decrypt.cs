using ICSharpCode.SharpZipLib.Zip;

namespace decryptdll
{
    public class DecyrptHelper
    {
        public static string CreateEncryptedZipToData(string entryName, string stringData, string password)
        {
            string result;
            using (MemoryStream memoryStream = new MemoryStream())
            {
                byte[] inArray;
                using (ZipOutputStream zipOutputStream = new ZipOutputStream(memoryStream))
                {
                    zipOutputStream.Password = password;
                    ZipEntry zipEntry = new ZipEntry(entryName);
                    zipOutputStream.PutNextEntry(zipEntry);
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

        /*static void Main(string[] args)
        {
            string data =
                @"<?xml version=""""1.0"""" encoding=""""UTF-8""""?><kaoshi Linkey=""""5FLzwnf61bYbMZnSGEGE0iZzzM0QrbWzO2huNaPhrYBrW4YikdUh8BcV8wm2APWMmlXbcFA272KdxHE5SB/KMfsPGZVPZcg/bInR2FYUbXOCsTH5VUUg0udAZBFOqg3Mw6btrCe7Ob9GnIE5A9qcEFh6OQobgeoNxxB3Lk2u5d4alfu9AUhZAjPmxkcqM0hglYLhnvV3p1gh483CRnOJCkESBuVYiB2S2rjQn/Am1Xs1d6HGWgFcuhrTzgLXgrDFD1Wzatpfkvo6UbDeYgj38hYsowv+JWu7n2JaetKxRogrhBW3RLfqRgVKoq64iPAqr9CAwpEvz1EhTmc3TFuk4tvngtpcxJWDMh/2F8zq+tPuuzhDhbo7/6rrSWX1iuMThstqO2pTPqou5xZiA3dwBCzb8IrYaiKZKA8z0a/giY6wn9pLeZBvgA=="""" Token=""""eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyaWQiOiIyMDIyMTU1MDQzMTUiLCJsbWd1aWQiOiJDUzAwMDAwMDIwMTYxNDExMzYwNzkyMjc3Mzc3MzkyNjQiLCJsbWlkIjoiMyIsImNpZCI6IjIwMTYxNCIsInVuaXRpZCI6IjEwNTc5MCIsImlzcyI6Imthb3NoaSIsInRlc3RsYXN0ZHRpbWUiOiIyMDI0LzEwLzE4IDIzOjE0OjUyIiwidGVzdHN0YXJ0ZHRpbWUiOiIyMDI0LzEwLzE4IDIwOjA4OjM4IiwiVG9rZW5EYXRlIjoiMjAyNC0xMC0xOCAyMzoxNDo1MiIsImV4cCI6MTcyOTI3NjQ5Mn0.sLW-2Vre114cNY7NtApYg9nt1havQRUOMLwpCIEt0TA"""" TITypeInfoList="""""""" TiFieldInfoList="""""""" vision=""""1.1.118.2"""" isgaijuan=""""1"""" stuid=""""202215504315"""" UsedTime=""""0:01:18"""" Score=""""0"""" Score100=""""0""""><score mid=""""1"""" m_title=""""管理文件和文件夹"""" msid=""""0"""" ms_title="""""""" st_idx=""""1"""" stype=""""10001"""" sttype=""""000000-150"""" type_id=""""7"""" b_lin=""""true"""" b_gj=""""false"""" qid=""""2253105"""" lin_id=""""TM000000201614100011164841093334962176"""" studan_file="""""""" defa_file="""""""" st_fs=""""4"""" stud_fs=""""4.00"""" key01="""""""" key02="""""""" key03="""""""" key04="""""""" key05="""""""" key06="""""""" TITypeInfoList="""""""" TiFieldInfoList="""""""" isStuDone=""""1"""" /><score mid=""""1"""" m_title=""""管理文件和文件夹"""" msid=""""0"""" ms_title="""""""" st_idx=""""2"""" stype=""""10001"""" sttype=""""000000-150"""" type_id=""""7"""" b_lin=""""true"""" b_gj=""""false"""" qid=""""2252104"""" lin_id=""""TM000000201614100011164840891077234688"""" studan_file="""""""" defa_file="""""""" st_fs=""""4"""" stud_fs=""""4.00"""" key01="""""""" key02="""""""" key03="""""""" key04="""""""" key05="""""""" key06="""""""" TITypeInfoList="""""""" TiFieldInfoList="""""""" isStuDone=""""1"""" /><score mid=""""1"""" m_title=""""管理文件和文件夹"""" msid=""""0"""" ms_title="""""""" st_idx=""""3"""" stype=""""10001"""" sttype=""""000000-150"""" type_id=""""7"""" b_lin=""""true"""" b_gj=""""false"""" qid=""""2241107"""" lin_id=""""TM000000201614100011164839836490797056"""" studan_file="""""""" defa_file="""""""" st_fs=""""4"""" stud_fs=""""4.00"""" key01="""""""" key02="""""""" key03="""""""" key04="""""""" key05="""""""" key06="""""""" TITypeInfoList="""""""" TiFieldInfoList="""""""" isStuDone=""""1"""" /><score mid=""""1"""" m_title=""""管理文件和文件夹"""" msid=""""0"""" ms_title="""""""" st_idx=""""4"""" stype=""""10001"""" sttype=""""000000-150"""" type_id=""""7"""" b_lin=""""true"""" b_gj=""""false"""" qid=""""2241103"""" lin_id=""""TM000000201614100011164838009405837312"""" studan_file="""""""" defa_file="""""""" st_fs=""""4"""" stud_fs=""""4.00"""" key01="""""""" key02="""""""" key03="""""""" key04="""""""" key05="""""""" key06="""""""" TITypeInfoList="""""""" TiFieldInfoList="""""""" isStuDone=""""1"""" /><score mid=""""1"""" m_title=""""管理文件和文件夹"""" msid=""""0"""" ms_title="""""""" st_idx=""""5"""" stype=""""10001"""" sttype=""""000000-150"""" type_id=""""7"""" b_lin=""""true"""" b_gj=""""false"""" qid=""""2231115"""" lin_id=""""TM000000201614100011164837074407395328"""" studan_file="""""""" defa_file="""""""" st_fs=""""4"""" stud_fs=""""4.00"""" key01="""""""" key02="""""""" key03="""""""" key04="""""""" key05="""""""" key06="""""""" TITypeInfoList="""""""" TiFieldInfoList="""""""" isStuDone=""""1"""" /></kaoshi>";
            string da = CreateEncryptedZipToData("lin", data, "lingnan242");
            Console.WriteLine(da);
        }*/
    }
}
