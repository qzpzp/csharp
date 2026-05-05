using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Xml;
using ICSharpCode.SharpZipLib.Checksum;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Xml;
using Common;
using ICSharpCode.SharpZipLib.Checksum;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.VisualBasic;
using static System.Net.Mime.MediaTypeNames;


namespace TestConsole
{
    class Program
    {
        static void Main(string[] args)

        {
            string tempStuKdDir =
                "F:\\\\data\\\\workspace\\\\python\\\\ls\\\\grab_courses\\\\5y_cab\\\\202412394142\\\\6\\\\1\\\\CabTemp/testscore.xml";
            string linkey =
                "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyaWQiOiIyMDI0MTIzOTQxNDIiLCJsbWd1aWQiOiJDUzAwMDAwMDIwMTYxNDExNzc1MjI3MTQ1MDg5MjI4ODAiLCJsbWlkIjoiMyIsImNpZCI6IjIwMTYxNCIsInVuaXRpZCI6IjEwNTc5MCIsIlRva2VuRGF0ZSI6IjIwMjQtMTEtMjEgMjM6MjQ6MTAiLCJleHAiOjE3MzIyMTQ2NTAsImlzcyI6Imthb3NoaSJ9.EO3rSD80g76f8LqUuRj2xO2FeHZI6KG8GKhGh5ubmZ4";
            string bkpa =
                "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VyaWQiOiIyMDI0MTIzOTQxNDIiLCJsbWd1aWQiOiJDUzAwMDAwMDIwMTYxNDExNzc1MjI3MTQ1MDg5MjI4ODAiLCJsbWlkIjoiMyIsImNpZCI6IjIwMTYxNCIsInVuaXRpZCI6IjEwNTc5MCIsImlzcyI6Imthb3NoaSIsInRlc3RsYXN0ZHRpbWUiOiIyMDI0LzExLzIxIDIzOjI0OjE0IiwidGVzdHN0YXJ0ZHRpbWUiOiIyMDI0LzExLzIxIDIzOjI0OjEwIiwiVG9rZW5EYXRlIjoiMjAyNC0xMS0yMSAyMzoyNDoxNCIsImV4cCI6MTczMjIxNDY1NH0.q1xCJwj7UN1E7Qbf1LGnRnY9lPXPVG3nwaeoWIXtC0I";
            string student_name = "202412394142";
            string Used_Time = "0:10:31";
            string encryKey = "lingnan242";
            DecyrptHelper.Importxml(tempStuKdDir, linkey, bkpa, student_name, Used_Time, encryKey);
        }
    }

    public class DecyrptHelper
    {
        public static string Importxml(string tempStuKdDir, string linkey, string bkpa, string student_name,
            string Used_Time, string encryKey)
        {
            // tempStuKdDir F:\workspace\pythonProgram\ls\grab_courses\5y_cab\202215504315\3\18\CabTemp\testscore.xml
            //string text = @"F:\workspace\pythonProgram\ls\grab_courses\5y_cab\202215504315\3\18\CabTemp\testscore.xml";
            // string text1 = @"F:\workspace\pythonProgram\ls\grab_courses\5y_cab\202215504315\3\18\CabTemp\temp.xml";
            Random random = new Random();
            int randomNumber = random.Next(1000, 10000); // 包括1000，不包括10000
            string newFileName = randomNumber.ToString() + ".xml";

            // 获取目录路径
            string directoryPath = Path.GetDirectoryName(tempStuKdDir);

            // 选择题答案路径                                                                                                                                                                                                                                           
            string nodePath = Path.Combine(directoryPath, "kaoshi.gdoa");

            // 构建新的路径
            string newText = Path.Combine(directoryPath, newFileName);
            // string encryKey = "lingnan242";
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(tempStuKdDir);
            XmlElement element = (XmlElement)xmlDocument.SelectSingleNode("kaoshi");

            element.SetAttribute("Linkey", LyyCryption.EncryptTextFromtext("gdoa_" + linkey, "ggdd85213800"));
            element.SetAttribute("Token", bkpa);
            element.SetAttribute("TITypeInfoList", "");
            element.SetAttribute("TiFieldInfoList", "");
            element.SetAttribute("vision", "1.1.118.2");
            element.SetAttribute("isgaijuan", "1");
            element.SetAttribute("stuid", student_name);
            element.SetAttribute("UsedTime", Used_Time);
            element.SetAttribute("Score", "0");
            element.SetAttribute("Score100", "0");
            var scores = element.SelectNodes("score");
            XmlNode documentElement = xmlDocument.DocumentElement;
            documentElement.SelectNodes("//score");


            // 综测选择题答案
            Stream stream = DecryptxmlEncodingdefault(nodePath, "85213800");
            XmlDocument xmlDocumentxz = new XmlDocument();
            xmlDocumentxz.Load(stream);
            XmlElement kaoshirootnode = xmlDocumentxz.DocumentElement;
            stream.Dispose();
            Testaa.ServiceXml serviceXml = new Testaa.ServiceXml(kaoshirootnode, "//msub[@type_id=12]/st");
            var outerXuanZeXml = serviceXml.XmlMainElement.OuterXml;
            // 创建一个字典来存储每个 score 对应的 daNo
            List<string> daNoList = new List<string>();

// 加载 XML 字符串
            XmlDocument docXuanZe = new XmlDocument();
            docXuanZe.LoadXml(outerXuanZeXml);

// 选择所有的 st 节点
            XmlNodeList stNodes = docXuanZe.SelectNodes("/kaoshi/module/msub/st");

// 遍历 stNodes 并获取 daNo
            foreach (XmlNode stNode in stNodes)
            {
                XmlNodeList daTblNodes = stNode.SelectNodes("da_tbl[@st_result='1']");
                foreach (XmlNode daTblNode in daTblNodes)
                {
                    string daNo = daTblNode.Attributes["da_no"]?.Value; // 获取 da_no 的值
                    // 假设每个 daTblNode 对应一个 score，将 daNo 存储到字典中
                    if (daNo != null)
                    {
                        daNoList.Add(daNo);
                    }
                }
            }

            for (int i = 0; i < scores.Count; i++)
            {
                XmlElement score = (XmlElement)scores[i];
                string st_fs = score.GetAttribute("st_fs");
                // 将字符串转换为浮点数
                double value = double.Parse(st_fs);
                // 将浮点数转换回字符串
                string floatString = value.ToString("F2");
                score.SetAttribute("stud_fs", floatString);
                score.SetAttribute("TITypeInfoList", "");
                score.SetAttribute("TiFieldInfoList", "");
                var stype = score.GetAttribute("stype");
                if (!stype.Equals("35001"))
                {
                    score.SetAttribute("isStuDone", "1");
                }
                
                // 写入选择题答案
                if (i < daNoList.Count)
                {
                    score.SetAttribute("studan_file", CommonHelper.ToBase64(daNoList[i]));
                    score.SetAttribute("defa_file", CommonHelper.ToBase64(daNoList[i]));
                }
            }

            string outputstring = xmlDocument.OuterXml;
            string xmlstring = Encryxml(outputstring, encryKey);
            File.WriteAllText(newText, xmlstring, Encoding.GetEncoding("utf-8"));
            return newText;
        }

        public static string Encryxml(string xmlstring, string encryKey)
        {
            string text = ZipHelper.CreateEncryptedZipToData("lin", xmlstring, encryKey);
            return text;
        }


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
    }

    public class Testaa
    {
        /*static void Main()
        {
            // E:\tmp\5YStudyV2\data\temp\KD0000002016141740632858294358016_1 + "\\kaoshi.gdoa"
            // E:\tmp\5YStudyV2\data\temp\KD0000002016141740632858294358016_1\kaoshi.gdoa
            // testxml.getfen.mykaoshi.tempStuKdDir + "\\kaoshi.gdoa"
            Stream stream = CaozuoHelper.DecryptxmlEncodingdefault(@"E:\tmp\6\1\CabTemp\KD0000002200911390558772715458560_1\kaoshi.gdoa", "85213800");
            XmlDocument xmlDocument = new XmlDocument();
            XmlDocument xmlDocument2 = new XmlDocument();
            xmlDocument.Load(stream);
            XmlElement kaoshirootnode = xmlDocument.DocumentElement;
            //Console.WriteLine(kaoshirootnode.OuterXml);
            stream.Dispose();
            // 		text	"E:\tmp\5YStudyV2\data\temp\KD0000002016141740634574301564928_1\dat"	String
            //StringBuilder stringBuilder = new StringBuilder();
            //foreach (string fileName in Directory.GetFiles(@"E:\5YStudyV2\data\temp\KD0000002200911390558772715458560_1\dat", "*.dat"))
            //{
            //    string value = CaozuoHelper.DecryptTextFromFile(fileName, "85213800");
          //      stringBuilder.Append(value);
          //  }
           // xmlDocument2.LoadXml("<ctrlmsg>" + stringBuilder.ToString() + "</ctrlmsg>");
           // XmlElement sjdetailnode = xmlDocument2.DocumentElement;*/

        //  ServiceXml serviceXml = new ServiceXml(kaoshirootnode, "//msub[@type_id=12]/st");
        //   Console.WriteLine(serviceXml.XmlMainElement.OuterXml);

        //  }*/
        public class ServiceXml : IDisposable
        {
            // Token: 0x060009D6 RID: 2518 RVA: 0x00039F8C File Offset: 0x0003818C
            public ServiceXml(string content)
            {
                this.disposedValue = false;
                try
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(content);
                    this.XmlMainElement = xmlDocument.DocumentElement;
                }
                catch (Exception ex)
                {
                }
            }

            // Token: 0x060009D7 RID: 2519 RVA: 0x00039FE0 File Offset: 0x000381E0
            public ServiceXml(string[] filepath)
            {
                this.disposedValue = false;
                try
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.LoadXml(filepath[0]);
                    this.XmlMainElement = xmlDocument.DocumentElement;
                }
                catch (Exception ex)
                {
                }
            }

            // Token: 0x060009D8 RID: 2520 RVA: 0x0003A038 File Offset: 0x00038238
            public ServiceXml(string filepath, string xmlsql)
            {
                this.disposedValue = false;
                try
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.Load(filepath);
                    this.XmlMainElement = xmlDocument.DocumentElement;
                    this.nodelist = xmlDocument.SelectNodes(xmlsql);
                    this.i = -1;
                }
                catch (Exception ex)
                {
                }
            }

            // Token: 0x060009D9 RID: 2521 RVA: 0x0003A0BC File Offset: 0x000382BC
            public void GetReader(string xmlsql)
            {
                try
                {
                    if (this.XmlMainElement != null)
                    {
                        this.nodelist = this.XmlMainElement.SelectNodes(xmlsql);
                    }

                    this.i = -1;
                }
                catch (Exception ex)
                {
                }
            }

            // Token: 0x060009DA RID: 2522 RVA: 0x0003A120 File Offset: 0x00038320
            public ServiceXml(XmlElement ParentXmlElement, string xmlsql)
            {
                this.disposedValue = false;
                try
                {
                    this.XmlMainElement = ParentXmlElement;
                    this.nodelist = ParentXmlElement.SelectNodes(xmlsql);
                    this.i = -1;
                }
                catch (Exception ex)
                {
                }
            }

            // Token: 0x060009DB RID: 2523 RVA: 0x0000537B File Offset: 0x0000357B
            protected virtual void Dispose(bool disposing)
            {
                if (!this.disposedValue && disposing)
                {
                    GC.Collect(GC.GetGeneration(this));
                    GC.SuppressFinalize(this);
                }

                this.disposedValue = true;
            }

            // Token: 0x060009DC RID: 2524 RVA: 0x000053A0 File Offset: 0x000035A0
            public void Dispose()
            {
                this.Dispose(true);
                GC.SuppressFinalize(this);
            }

            // Token: 0x060009DD RID: 2525 RVA: 0x000053AF File Offset: 0x000035AF
            private static XmlNamespaceManager getxmlmanager(XmlDocument XmlDoc)
            {
                XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(XmlDoc.NameTable);
                xmlNamespaceManager.AddNamespace("dc", "http://purl.org/dc/elements/1.1/");
                xmlNamespaceManager.AddNamespace("cp",
                    "http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
                return xmlNamespaceManager;
            }

            // Token: 0x060009DE RID: 2526 RVA: 0x0003A178 File Offset: 0x00038378
            public static void GetElementValue(string xmlfile, ref Hashtable hastable)
            {
                new List<string>();
                try
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.Load(xmlfile);
                    XmlNamespaceManager nsmgr = ServiceXml.getxmlmanager(xmlDocument);
                    Hashtable hashtable = new Hashtable();
                    foreach (object obj in hastable)
                    {
                        DictionaryEntry dictionaryEntry =
                            (obj != null) ? ((DictionaryEntry)obj) : default(DictionaryEntry);
                        try
                        {
                            XmlElement xmlElement =
                                (XmlElement)xmlDocument.SelectSingleNode("//" + Convert.ToString(dictionaryEntry.Key),
                                    nsmgr);
                            hashtable.Add(RuntimeHelpers.GetObjectValue(dictionaryEntry.Key), xmlElement.InnerText);
                        }
                        catch (Exception ex)
                        {
                            hashtable.Add(RuntimeHelpers.GetObjectValue(dictionaryEntry.Key), "");
                        }
                    }

                    hastable = (Hashtable)hashtable.Clone();
                }
                catch (Exception ex2)
                {
                }
            }

            // Token: 0x060009DF RID: 2527 RVA: 0x0003A278 File Offset: 0x00038478
            public static void SetOfficeElementValue(string xmlfile, string Prefix, string nodename, string NodeValue)
            {
                try
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.Load(xmlfile);
                    XmlNamespaceManager xmlNamespaceManager = ServiceXml.getxmlmanager(xmlDocument);
                    try
                    {
                        XmlElement xmlElement =
                            (XmlElement)xmlDocument.SelectSingleNode("//" + Prefix + ":" + nodename,
                                xmlNamespaceManager);
                        if (xmlElement != null)
                        {
                            xmlElement.InnerText = NodeValue;
                        }
                        else
                        {
                            XmlElement xmlElement2 =
                                (XmlElement)xmlDocument.SelectSingleNode("//cp:coreProperties", xmlNamespaceManager);
                            if (xmlElement2 != null)
                            {
                                XmlElement xmlElement3 = xmlDocument.CreateElement(Prefix, nodename,
                                    xmlNamespaceManager.LookupNamespace(Prefix));
                                xmlElement3.InnerText = NodeValue;
                                xmlElement2.AppendChild(xmlElement3);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                    }

                    xmlDocument.Save(xmlfile);
                }
                catch (Exception ex2)
                {
                }
            }

            // Token: 0x060009E0 RID: 2528 RVA: 0x0003A340 File Offset: 0x00038540
            public static void GetAttValue(string xmlfile, ref Hashtable hastable)
            {
                try
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.Load(xmlfile);
                    XmlNamespaceManager nsmgr = ServiceXml.getxmlmanager(xmlDocument);
                    foreach (object obj in hastable)
                    {
                        DictionaryEntry dictionaryEntry =
                            (obj != null) ? ((DictionaryEntry)obj) : default(DictionaryEntry);
                        XmlAttribute xmlAttribute =
                            (XmlAttribute)xmlDocument.SelectSingleNode(dictionaryEntry.Key.ToString(), nsmgr);
                        hastable[RuntimeHelpers.GetObjectValue(dictionaryEntry.Key)] = xmlAttribute.Value;
                    }
                }
                catch (Exception ex)
                {
                }
            }

            // Token: 0x060009E1 RID: 2529 RVA: 0x0003A3E4 File Offset: 0x000385E4
            public static void SetAttValue(string xmlfile, Hashtable hastable)
            {
                try
                {
                    XmlDocument xmlDocument = new XmlDocument();
                    xmlDocument.Load(xmlfile);
                    XmlNamespaceManager nsmgr = ServiceXml.getxmlmanager(xmlDocument);
                    foreach (object obj in hastable)
                    {
                        DictionaryEntry dictionaryEntry =
                            (obj != null) ? ((DictionaryEntry)obj) : default(DictionaryEntry);
                        ((XmlAttribute)xmlDocument.SelectSingleNode(dictionaryEntry.Key.ToString(), nsmgr)).Value =
                            dictionaryEntry.Value.ToString();
                    }
                }
                catch (Exception ex)
                {
                }
            }

            // Token: 0x060009E2 RID: 2530 RVA: 0x0003A47C File Offset: 0x0003867C
            public string GetSingleInnerText(string xmlpath)
            {
                try
                {
                    this.nodelist = this.XmlMainElement.SelectNodes(xmlpath);
                    this.i = -1;
                    if (this.read())
                    {
                        return this.nodelist[(int)this.i].InnerText;
                    }
                }
                catch (Exception ex)
                {
                }

                return "";
            }

            // Token: 0x060009E3 RID: 2531 RVA: 0x0003A4EC File Offset: 0x000386EC
            public string GetFirstNodeText(string xmlpath)
            {
                try
                {
                    this.i = -1;
                    if (this.read())
                    {
                        return this.nodelist[(int)this.i].InnerText;
                    }
                }
                catch (Exception ex)
                {
                }

                return "";
            }

            // Token: 0x060009E4 RID: 2532 RVA: 0x0003A54C File Offset: 0x0003874C
            public string GetFirstNodeAttributeValue(string AttributeName)
            {
                try
                {
                    this.i = -1;
                    if (this.read())
                    {
                        return this.nodelist[(int)this.i].Attributes[AttributeName].Value;
                    }
                }
                catch (Exception ex)
                {
                }

                return "";
            }

            // Token: 0x060009E5 RID: 2533 RVA: 0x0003A5B4 File Offset: 0x000387B4
            public ArrayList GetListInnerText(string xmlpath)
            {
                ArrayList arrayList = new ArrayList();
                this.nodelist = this.XmlMainElement.SelectNodes(xmlpath);
                this.i = -1;
                while (this.read())
                {
                    arrayList.Add(this.nodelist[(int)this.i].InnerText);
                }

                return arrayList;
            }

            // Token: 0x060009E6 RID: 2534 RVA: 0x0003A608 File Offset: 0x00038808
            public XmlElement getelement()
            {
                return (XmlElement)this.nodelist[(int)this.i].Clone();
            }

            // Token: 0x060009E7 RID: 2535 RVA: 0x000053DC File Offset: 0x000035DC
            public short listcount()
            {
                return checked((short)this.nodelist.Count);
            }

            // Token: 0x060009E8 RID: 2536 RVA: 0x0003A634 File Offset: 0x00038834
            public bool read()
            {
                if (this.nodelist == null || this.nodelist.Count == 0)
                {
                    return false;
                }

                // 假设 this.i 是 int 类型，并且您想要增加它的值
                int i = this.i;
                i = checked(i + 1); // 增加 i 的值，并检查溢出

                // 检查 i 是否小于 nodelist 的元素数量
                return i < this.nodelist.Count;
            }


            // Token: 0x060009E9 RID: 2537 RVA: 0x0003A688 File Offset: 0x00038888
            public string getnodevalue(string fieldname)
            {
                string result;
                try
                {
                    result = this.nodelist[(int)this.i][fieldname].InnerText;
                }
                catch (Exception ex)
                {
                    if (fieldname.IndexOf("field", StringComparison.Ordinal) == 0 &&
                        byte.TryParse(fieldname.Substring(5), out byte fieldValue) &&
                        fieldValue >= 19)
                    {
                        result = "0";
                    }
                    else
                    {
                        result = "";
                    }
                }

                return result;
            }

            // Token: 0x060009EA RID: 2538 RVA: 0x0003A70C File Offset: 0x0003890C
            public string getAttributes(string Attributename)
            {
                try
                {
                    if (this.nodelist != null && this.nodelist.Count >= (int)this.i)
                    {
                        return this.nodelist[(int)this.i].Attributes[Attributename].Value.ToString();
                    }
                }
                catch (Exception ex)
                {
                }

                return "";
            }

            // Token: 0x0400042E RID: 1070
            public XmlElement XmlMainElement;

            // Token: 0x0400042F RID: 1071
            private XmlNodeList nodelist;

            // Token: 0x04000430 RID: 1072
            private bool disposedValue;

            // Token: 0x04000431 RID: 1073
            private short i;
        }
    }

    public class ZipHelper
    {
        // Token: 0x0600041D RID: 1053 RVA: 0x0001F010 File Offset: 0x0001D210
        public byte[] Compress(byte[] data)
        {
            MemoryStream memoryStream = new MemoryStream();
            Stream stream = new GZipStream(memoryStream, CompressionMode.Compress, true);
            stream.Write(data, 0, data.Length);
            stream.Close();
            memoryStream.Position = 0L;
            byte[] array = new byte[memoryStream.Length];
            memoryStream.Read(array, 0, int.Parse(memoryStream.Length.ToString()));
            return array;
        }

        // Token: 0x0600041E RID: 1054 RVA: 0x0001F07C File Offset: 0x0001D27C
        public static byte[] Decompress(byte[] data)
        {
            byte[] result;
            try
            {
                MemoryStream stream = new MemoryStream(data);
                Stream zipStream = new GZipStream(stream, CompressionMode.Decompress);
                byte[] array = ZipHelper.EtractBytesFormStream(zipStream, data.Length);
                result = array;
            }
            catch
            {
                result = null;
            }

            return result;
        }

        // Token: 0x0600041F RID: 1055 RVA: 0x0001F0C4 File Offset: 0x0001D2C4
        public static byte[] EtractBytesFormStream(Stream zipStream, int dataBlock)
        {
            byte[] result;
            try
            {
                byte[] array = null;
                int num = 0;
                for (;;)
                {
                    Array.Resize<byte>(ref array, num + dataBlock + 1);
                    int num2 = zipStream.Read(array, num, dataBlock);
                    if (num2 == 0)
                    {
                        break;
                    }

                    num += num2;
                }

                Array.Resize<byte>(ref array, num);
                result = array;
            }
            catch
            {
                result = null;
            }

            return result;
        }

        // Token: 0x06000420 RID: 1056 RVA: 0x0001F120 File Offset: 0x0001D320
        public static byte[] UnZipData(byte[] data, string password = "")
        {
            MemoryStream memoryStream = new MemoryStream();
            memoryStream.Write(data, 0, data.Length);
            using (ZipInputStream zipInputStream = new ZipInputStream(memoryStream))
            {
                zipInputStream.Password = password;
                byte[] array = new byte[2048];
                if (zipInputStream.GetNextEntry() != null)
                {
                    zipInputStream.Read(array, 0, array.Length);
                }
            }

            byte[] result = memoryStream.ToArray();
            memoryStream.Close();
            return result;
        }

        // Token: 0x06000421 RID: 1057 RVA: 0x0001F1A0 File Offset: 0x0001D3A0
        public static string UncryptedZipFromData(string ZipString, string zipPath, string password)
        {
            byte[] array = Convert.FromBase64String(ZipString);
            FileStream fileStream = new FileStream(zipPath, FileMode.Create);
            fileStream.Write(array, 0, array.Length);
            fileStream.Flush();
            fileStream.Close();
            MemoryStream memoryStream = new MemoryStream();
            string @string;
            using (ZipInputStream zipInputStream = new ZipInputStream(File.OpenRead(zipPath)))
            {
                zipInputStream.Password = password;
                if (zipInputStream.GetNextEntry() != null)
                {
                    long length = zipInputStream.Length;
                    byte[] array2 = new byte[length];
                    int count = zipInputStream.Read(array2, 0, array2.Length);
                    memoryStream.Write(array2, 0, count);
                }

                byte[] bytes = memoryStream.ToArray();
                memoryStream.Close();
                @string = Encoding.UTF8.GetString(bytes);
            }

            return @string;
        }

        // Token: 0x06000422 RID: 1058 RVA: 0x0001F268 File Offset: 0x0001D468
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

        // Token: 0x06000423 RID: 1059 RVA: 0x0001F31C File Offset: 0x0001D51C
        public static byte[] ZipData(byte[] data, string password = "")
        {
            MemoryStream memoryStream = new MemoryStream();
            ZipOutputStream zipOutputStream = new ZipOutputStream(memoryStream);
            ZipEntry entry = new ZipEntry("newborns")
            {
                DateTime = DateTime.Now
            };
            zipOutputStream.PutNextEntry(entry);
            zipOutputStream.Password = password;
            zipOutputStream.Write(data, 0, data.Length);
            zipOutputStream.CloseEntry();
            zipOutputStream.Finish();
            zipOutputStream.Close();
            byte[] result = memoryStream.ToArray();
            memoryStream.Close();
            return result;
        }

        // Token: 0x06000424 RID: 1060 RVA: 0x0001F38C File Offset: 0x0001D58C
        public static void EnZip(string directory, string filename)
        {
            try
            {
                new FastZip
                {
                    CreateEmptyDirectories = true
                }.CreateZip(filename, directory, true, "");
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Token: 0x06000425 RID: 1061 RVA: 0x0001F3CC File Offset: 0x0001D5CC
        public static bool EnZip(string FileToZip, string ZipedFile, int level)
        {
            bool result;
            if (Directory.Exists(FileToZip))
            {
                result = ZipHelper.ZipFileDictory(FileToZip, ZipedFile, level);
            }
            else
            {
                result = (File.Exists(FileToZip) && ZipHelper.ZipFile(FileToZip, ZipedFile, level));
            }

            return result;
        }

        // Token: 0x06000426 RID: 1062 RVA: 0x0001F404 File Offset: 0x0001D604
        public static void UnZip(string ZipFile, string TargetDirectory, string Password, bool OverWrite = true)
        {
            if (!Directory.Exists(TargetDirectory))
            {
                throw new FileNotFoundException("指定的目录: " + TargetDirectory + " 不存在!");
            }

            if (!TargetDirectory.EndsWith("\\"))
            {
                TargetDirectory += "\\";
            }

            using (ZipInputStream zipInputStream = new ZipInputStream(File.OpenRead(ZipFile)))
            {
                zipInputStream.Password = Password;
                ZipEntry nextEntry;
                while ((nextEntry = zipInputStream.GetNextEntry()) != null)
                {
                    string str = "";
                    string name = nextEntry.Name;
                    if (name != "")
                    {
                        str = Path.GetDirectoryName(name) + "\\";
                    }

                    string fileName = Path.GetFileName(name);
                    Directory.CreateDirectory(TargetDirectory + str);
                    if (fileName != "" && ((File.Exists(TargetDirectory + str + fileName) && OverWrite) ||
                                           !File.Exists(TargetDirectory + str + fileName)))
                    {
                        using (FileStream fileStream = File.Create(TargetDirectory + str + fileName))
                        {
                            byte[] array = new byte[2048];
                            for (;;)
                            {
                                int num = zipInputStream.Read(array, 0, array.Length);
                                if (num <= 0)
                                {
                                    break;
                                }

                                fileStream.Write(array, 0, num);
                            }

                            fileStream.Close();
                        }
                    }
                }

                zipInputStream.Close();
            }
        }

        // Token: 0x06000427 RID: 1063 RVA: 0x0001F5A4 File Offset: 0x0001D7A4
        public static void UnZip(string FileToUpZip, string ZipedFolder)
        {
            if (File.Exists(FileToUpZip))
            {
                if (!Directory.Exists(ZipedFolder))
                {
                    Directory.CreateDirectory(ZipedFolder);
                }

                ZipEntry zipEntry = null;
                FileStream fileStream = null;
                try
                {
                    using (ZipInputStream zipInputStream = new ZipInputStream(File.OpenRead(FileToUpZip)))
                    {
                        while ((zipEntry = zipInputStream.GetNextEntry()) != null)
                        {
                            if (zipEntry.Name != string.Empty)
                            {
                                string name = zipEntry.Name;
                                string path = Path.Combine(ZipedFolder, zipEntry.Name);
                                string path2 = Path.GetDirectoryName(path) + "\\";
                                if (!Directory.Exists(path2))
                                {
                                    Directory.CreateDirectory(path2);
                                }

                                try
                                {
                                    FileStream fileStream2;
                                    fileStream = (fileStream2 = File.Create(path));
                                    try
                                    {
                                        byte[] array = new byte[2048];
                                        for (;;)
                                        {
                                            int num = zipInputStream.Read(array, 0, array.Length);
                                            if (num <= 0)
                                            {
                                                break;
                                            }

                                            fileStream.Write(array, 0, num);
                                        }
                                    }
                                    finally
                                    {
                                        if (fileStream2 != null)
                                        {
                                            ((IDisposable)fileStream2).Dispose();
                                        }
                                    }
                                }
                                catch
                                {
                                }
                            }
                        }
                    }
                }
                finally
                {
                    if (fileStream != null)
                    {
                        fileStream.Close();
                        fileStream = null;
                    }

                    if (zipEntry != null)
                    {
                        zipEntry = null;
                    }

                    GC.Collect();
                    GC.Collect(1);
                }
            }
        }

        // Token: 0x06000428 RID: 1064 RVA: 0x0001F70C File Offset: 0x0001D90C
        private static bool ZipFileDictory(string FolderToZip, ZipOutputStream s, string ParentFolderName)
        {
            bool result = true;
            ZipEntry zipEntry = null;
            FileStream fileStream = null;
            Crc32 crc = new Crc32();
            try
            {
                zipEntry = new ZipEntry(Path.Combine(ParentFolderName, Path.GetFileName(FolderToZip) + "/"));
                s.PutNextEntry(zipEntry);
                s.Flush();
                string[] files = Directory.GetFiles(FolderToZip);
                foreach (string path in files)
                {
                    fileStream = File.OpenRead(path);
                    byte[] array2 = new byte[fileStream.Length];
                    fileStream.Read(array2, 0, array2.Length);
                    zipEntry = new ZipEntry(Path.Combine(ParentFolderName,
                        Path.GetFileName(FolderToZip) + "/" + Path.GetFileName(path)));
                    zipEntry.DateTime = DateTime.Now;
                    zipEntry.Size = fileStream.Length;
                    fileStream.Close();
                    crc.Reset();
                    crc.Update(array2);
                    zipEntry.Crc = crc.Value;
                    s.PutNextEntry(zipEntry);
                    s.Write(array2, 0, array2.Length);
                }
            }
            catch
            {
                result = false;
            }
            finally
            {
                if (fileStream != null)
                {
                    fileStream.Close();
                    fileStream = null;
                }

                if (zipEntry != null)
                {
                    zipEntry = null;
                }

                GC.Collect();
                GC.Collect(1);
            }

            string[] directories = Directory.GetDirectories(FolderToZip);
            foreach (string folderToZip in directories)
            {
                if (!ZipHelper.ZipFileDictory(folderToZip, s,
                        Path.Combine(ParentFolderName, Path.GetFileName(FolderToZip))))
                {
                    return false;
                }
            }

            return result;
        }

        // Token: 0x06000429 RID: 1065 RVA: 0x0001F8A8 File Offset: 0x0001DAA8
        private static bool ZipFileDictory(string FolderToZip, string ZipedFile, int level)
        {
            bool result;
            if (!Directory.Exists(FolderToZip))
            {
                result = false;
            }
            else
            {
                ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(ZipedFile));
                zipOutputStream.SetLevel(level);
                bool flag = ZipHelper.ZipFileDictory(FolderToZip, zipOutputStream, "");
                zipOutputStream.Finish();
                zipOutputStream.Close();
                result = flag;
            }

            return result;
        }

        // Token: 0x0600042A RID: 1066 RVA: 0x0001F8F4 File Offset: 0x0001DAF4
        private static bool ZipFile(string FileToZip, string ZipedFile, int level)
        {
            if (!File.Exists(FileToZip))
            {
                throw new FileNotFoundException("指定要压缩的文件: " + FileToZip + " 不存在!");
            }

            FileStream fileStream = null;
            ZipOutputStream zipOutputStream = null;
            ZipEntry zipEntry = null;
            bool result = true;
            try
            {
                fileStream = File.OpenRead(FileToZip);
                byte[] array = new byte[fileStream.Length];
                fileStream.Read(array, 0, array.Length);
                fileStream.Close();
                fileStream = File.Create(ZipedFile);
                zipOutputStream = new ZipOutputStream(fileStream);
                zipEntry = new ZipEntry(Path.GetFileName(FileToZip));
                zipOutputStream.PutNextEntry(zipEntry);
                zipOutputStream.SetLevel(level);
                zipOutputStream.Write(array, 0, array.Length);
            }
            catch
            {
                result = false;
            }
            finally
            {
                if (zipEntry != null)
                {
                    zipEntry = null;
                }

                if (zipOutputStream != null)
                {
                    zipOutputStream.Finish();
                    zipOutputStream.Close();
                }

                if (fileStream != null)
                {
                    fileStream.Close();
                    fileStream = null;
                }

                GC.Collect();
                GC.Collect(1);
            }

            return result;
        }
    }

    public class lyyXmlHelp : IDisposable
    {
        // Token: 0x060009DA RID: 2522 RVA: 0x0003E720 File Offset: 0x0003C920
        public static void SetNamedItem(XmlNode FirstNode, XmlNode AppendNode, string AppendNodeValue)
        {
            if (FirstNode != null & AppendNode != null)
            {
                AppendNode.Value = (AppendNodeValue ?? "");
                FirstNode.Attributes.SetNamedItem(AppendNode);
            }
        }

        // Token: 0x060009DB RID: 2523 RVA: 0x00004E53 File Offset: 0x00003053
        public void loadxmldoc(string path)
        {
            this.xmlDoc = new XmlDocument();
            this.xmlDoc.Load(path);
        }

        // Token: 0x060009DC RID: 2524 RVA: 0x00004E6C File Offset: 0x0000306C
        public void Loadfromstream(Stream stream)
        {
            this.xmlDoc = new XmlDocument();
            this.xmlDoc.Load(stream);
        }

        // Token: 0x060009DD RID: 2525 RVA: 0x0003E790 File Offset: 0x0003C990
        public static DataSet XMLToDataSet(XmlDocument xd)
        {
            Stream stream = new MemoryStream();
            xd.Save(stream);
            stream.Position = 0L;
            DataSet dataSet = new DataSet();
            try
            {
                dataSet.ReadXml(stream);
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
            }
            finally
            {
            }

            return dataSet;
        }

        // Token: 0x060009DE RID: 2526 RVA: 0x00004E85 File Offset: 0x00003085
        public void loadxmlContent(string xmlcontent)
        {
            this.xmlDoc = new XmlDocument();
            this.xmlDoc.LoadXml(xmlcontent);
        }

        // Token: 0x060009DF RID: 2527 RVA: 0x00004E9E File Offset: 0x0000309E
        public void savexmldoc(string path)
        {
            this.xmlDoc.Save(path);
        }

        // Token: 0x060009E0 RID: 2528 RVA: 0x00004EAC File Offset: 0x000030AC
        public static void savexmldoc(DataTable table1, string xmlfilepath)
        {
            table1.WriteXml(xmlfilepath);
        }

        // Token: 0x060009E1 RID: 2529 RVA: 0x0003E80C File Offset: 0x0003CA0C
        public static bool ISDataTable(string strXMLPath)
        {
            new DataTable();
            try
            {
                StreamReader streamReader = new StreamReader(strXMLPath, Encoding.GetEncoding("GB2312"));
                string s = streamReader.ReadToEnd();
                StringReader input = new StringReader(s);
                XmlTextReader reader = new XmlTextReader(input);
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(reader);
                DataTable dataTable = dataSet.Tables[0];
                streamReader.Dispose();
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        // Token: 0x060009E2 RID: 2530 RVA: 0x0003E898 File Offset: 0x0003CA98
        public static DataTable XMLFileToDataTable(string filepath)
        {
            DataTable result = new DataTable();
            using (FileStream fileStream = new FileStream(filepath, FileMode.Open))
            {
                result = lyyXmlHelp.XMLToDataTable(fileStream);
            }

            return result;
        }

        // Token: 0x060009E3 RID: 2531 RVA: 0x0003E8E0 File Offset: 0x0003CAE0
        public static DataTable XMLToDataTable(Stream stream)
        {
            XmlTextReader xmlTextReader = null;
            DataTable dataTable = new DataTable();
            DataTable result;
            if (stream == null)
            {
                result = dataTable;
            }
            else
            {
                try
                {
                    xmlTextReader = new XmlTextReader(stream);
                    DataSet dataSet = new DataSet();
                    dataSet.ReadXml(xmlTextReader);
                    dataTable = dataSet.Tables[0];
                }
                catch (Exception ex)
                {
                    Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
                }
                finally
                {
                    if (xmlTextReader != null)
                    {
                        xmlTextReader.Close();
                    }

                    stream = null;
                }

                result = dataTable;
            }

            return result;
        }

        // Token: 0x060009E4 RID: 2532 RVA: 0x0003E978 File Offset: 0x0003CB78
        public static DataTable XMLToDataTable(string strXMLPath)
        {
            XmlTextReader xmlTextReader = null;
            StreamReader streamReader = null;
            DataTable dataTable = new DataTable();
            DataTable result;
            if (strXMLPath.Length <= 0)
            {
                result = dataTable;
            }
            else
            {
                try
                {
                    streamReader = new StreamReader(strXMLPath, Encoding.GetEncoding("GB2312"));
                    string s = streamReader.ReadToEnd();
                    StringReader input = new StringReader(s);
                    xmlTextReader = new XmlTextReader(input);
                    DataSet dataSet = new DataSet();
                    dataSet.ReadXml(xmlTextReader);
                    dataTable = dataSet.Tables[0];
                    streamReader.Dispose();
                }
                catch (Exception ex)
                {
                    Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
                }
                finally
                {
                    if (streamReader != null)
                    {
                        streamReader.Close();
                    }

                    if (xmlTextReader != null)
                    {
                        xmlTextReader.Close();
                    }
                }

                result = dataTable;
            }

            return result;
        }

        // Token: 0x060009E5 RID: 2533 RVA: 0x0003EA54 File Offset: 0x0003CC54
        protected virtual void Dispose(bool disposing)
        {
            if (this.disposedValue || !disposing)
            {
            }

            this.disposedValue = true;
        }

        // Token: 0x060009E6 RID: 2534 RVA: 0x00004EB5 File Offset: 0x000030B5
        public void Dispose()
        {
            this.Dispose(true);
        }

        // Token: 0x040003FA RID: 1018
        public XmlDocument xmlDoc;

        // Token: 0x040003FB RID: 1019
        private bool disposedValue;
    }

    public class LyyCryption
    {
        // Token: 0x06000974 RID: 2420 RVA: 0x0003C1C0 File Offset: 0x0003A3C0
        public static bool DecryptFile(string sInputFilename, string sKey)
        {
            try
            {
                DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
                descryptoServiceProvider.Key = Encoding.ASCII.GetBytes(sKey);
                descryptoServiceProvider.IV = Encoding.ASCII.GetBytes(sKey);
                FileStream fileStream = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
                ICryptoTransform transform = descryptoServiceProvider.CreateDecryptor();
                byte[] array = new byte[checked((int)(fileStream.Length - 1L) + 1)];
                fileStream.Read(array, 0, array.Length);
                fileStream.Close();
                fileStream.Dispose();
                GC.Collect();
                FileStream stream = new FileStream(sInputFilename, FileMode.Create, FileAccess.Write);
                CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Write);
                cryptoStream.Write(array, 0, array.Length);
                cryptoStream.Close();
                return true;
            }
            catch (Exception ex)
            {
                Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
            }

            return false;
        }

        // Token: 0x06000975 RID: 2421 RVA: 0x0003C2A0 File Offset: 0x0003A4A0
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
                CryptoStream cryptoStream = new CryptoStream(memoryStream,
                    descryptoServiceProvider.CreateEncryptor(descryptoServiceProvider.Key, rgbIV),
                    CryptoStreamMode.Write);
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

        // Token: 0x06000976 RID: 2422 RVA: 0x0003C350 File Offset: 0x0003A550
        public static string DecryptTextFromtext(string text, string sKey)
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
                byte[] array = Convert.FromBase64String(text);
                MemoryStream memoryStream = new MemoryStream();
                CryptoStream cryptoStream = new CryptoStream(memoryStream,
                    descryptoServiceProvider.CreateDecryptor(descryptoServiceProvider.Key, rgbIV),
                    CryptoStreamMode.Write);
                cryptoStream.Write(array, 0, array.Length);
                cryptoStream.FlushFinalBlock();
                result = Encoding.UTF8.GetString(memoryStream.ToArray());
            }
            catch (Exception ex)
            {
                result = "-1";
            }

            return result;
        }

        // Token: 0x06000977 RID: 2423 RVA: 0x0003C400 File Offset: 0x0003A600
        public static string tobase64Utf8string(string s_string)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(Strings.Trim(s_string));
            return Convert.ToBase64String(bytes);
        }

        // Token: 0x06000978 RID: 2424 RVA: 0x0003C428 File Offset: 0x0003A628
        public static string tobase64string(string s_string)
        {
            byte[] bytes = Encoding.Default.GetBytes(Strings.Trim(s_string));
            return Convert.ToBase64String(bytes);
        }

        // Token: 0x06000979 RID: 2425 RVA: 0x0003C450 File Offset: 0x0003A650
        public static string frombase64string(string s_string)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(Strings.Trim(s_string));
                return Encoding.Default.GetString(bytes);
            }
            catch (Exception ex)
            {
            }

            return "";
        }

        // Token: 0x0600097A RID: 2426 RVA: 0x0003C4A0 File Offset: 0x0003A6A0
        public static string frombase64Utf8string(string s_string)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(Strings.Trim(s_string));
                return Encoding.UTF8.GetString(bytes);
            }
            catch (Exception ex)
            {
            }

            return "";
        }

        // Token: 0x0600097B RID: 2427 RVA: 0x0003C4F0 File Offset: 0x0003A6F0
        public static string frombase64Utf8stringfile(string s_file)
        {
            string s_string = File.ReadAllText(s_file);
            return LyyCryption.frombase64Utf8string(s_string);
        }

        // Token: 0x0600097C RID: 2428 RVA: 0x0003C50C File Offset: 0x0003A70C
        public static string frombase64stringfile(string s_file)
        {
            string s_string = File.ReadAllText(s_file);
            return LyyCryption.frombase64string(s_string);
        }

        // Token: 0x0600097D RID: 2429 RVA: 0x0003C528 File Offset: 0x0003A728
        public static void EncryptTextToFile(string Data, string FileName, string keyname1)
        {
            try
            {
                DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
                descryptoServiceProvider.Key = Encoding.ASCII.GetBytes(keyname1);
                descryptoServiceProvider.IV = Encoding.ASCII.GetBytes(keyname1);
                byte[] bytes = Encoding.Unicode.GetBytes(Data);
                MemoryStream memoryStream = new MemoryStream();
                ICryptoTransform transform = descryptoServiceProvider.CreateEncryptor();
                CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
                cryptoStream.Write(bytes, 0, bytes.Length);
                cryptoStream.FlushFinalBlock();
                string value = Convert.ToBase64String(memoryStream.ToArray());
                FileStream fileStream = File.Open(FileName, FileMode.OpenOrCreate);
                StreamWriter streamWriter = new StreamWriter(fileStream);
                try
                {
                    streamWriter.Write(value);
                }
                catch (Exception ex)
                {
                }
                finally
                {
                    streamWriter.Close();
                    fileStream.Close();
                }
            }
            catch (CryptographicException ex2)
            {
            }
            catch (UnauthorizedAccessException ex3)
            {
            }
        }

        // Token: 0x0600097E RID: 2430 RVA: 0x0003C630 File Offset: 0x0003A830
        public static void DecryptText(string filename, ref string Final)
        {
            try
            {
                Final = LyyCryption.DecryptTextFromFile(filename, "");
            }
            catch (Exception ex)
            {
            }
        }

        // Token: 0x0600097F RID: 2431 RVA: 0x0003C66C File Offset: 0x0003A86C
        public static string DesEncrypt128(string toEncrypt, string key)
        {
            byte[] bytes = Encoding.Default.GetBytes(key);
            byte[] bytes2 = Encoding.Default.GetBytes(toEncrypt);
            RijndaelManaged rijndaelManaged = new RijndaelManaged
            {
                Key = bytes,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };
            ICryptoTransform cryptoTransform = rijndaelManaged.CreateEncryptor();
            byte[] array = cryptoTransform.TransformFinalBlock(bytes2, 0, bytes2.Length);
            return Convert.ToBase64String(array, 0, array.Length);
        }

        // Token: 0x06000980 RID: 2432 RVA: 0x0003C6D0 File Offset: 0x0003A8D0
        public static bool encrypt(string filepath)
        {
            FileInfo fileInfo = new FileInfo(filepath);
            checked
            {
                byte[] array = new byte[(int)(fileInfo.Length - 1L) + 1];
                FileStream fileStream = new FileStream(filepath, FileMode.Open, FileAccess.ReadWrite);
                fileStream.Read(array, 0, array.Length);
                fileStream.Position = 0L;
                fileStream.Write(array, 10, array.Length - 10);
                fileStream.Write(array, 0, 10);
                fileStream.Close();
                return false;
            }
        }

        // Token: 0x06000981 RID: 2433 RVA: 0x0003C744 File Offset: 0x0003A944
        public static void EncryptText(string filename, string keystring, string sdata)
        {
            try
            {
                LyyCryption.EncryptTextToFile(sdata, filename, keystring);
            }
            catch (Exception ex)
            {
            }
        }

        // Token: 0x06000982 RID: 2434 RVA: 0x0003C77C File Offset: 0x0003A97C
        public static void DecryptText(string filename, string keystring, ref string Final)
        {
            try
            {
                Final = LyyCryption.DecryptTextFromFile(filename, keystring);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        // Token: 0x06000983 RID: 2435 RVA: 0x0003C7C0 File Offset: 0x0003A9C0
        public static string GetDataFromFile(string FileName)
        {
            string result = "";
            FileStream fileStream = File.Open(FileName, FileMode.Open);
            StreamReader streamReader = new StreamReader(fileStream);
            try
            {
                result = streamReader.ReadToEnd();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                streamReader.Close();
                fileStream.Close();
            }

            return result;
        }

        // Token: 0x06000984 RID: 2436 RVA: 0x0003C828 File Offset: 0x0003AA28
        public static string DecryptTextFromData(string data, string keystring)
        {
            Thread.Sleep(300);
            string result;

            DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
            descryptoServiceProvider.Key = Encoding.ASCII.GetBytes(keystring);
            descryptoServiceProvider.IV = Encoding.ASCII.GetBytes(keystring);
            byte[] array = Convert.FromBase64String(data);
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateDecryptor(),
                CryptoStreamMode.Write);
            cryptoStream.Write(array, 0, array.Length);
            cryptoStream.FlushFinalBlock();
            data = Encoding.Unicode.GetString(memoryStream.ToArray());
            string text = data;
            result = text;


            return result;
        }

        // Token: 0x06000985 RID: 2437 RVA: 0x0003C934 File Offset: 0x0003AB34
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

            Thread.Sleep(10);
            string result;

            DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
            descryptoServiceProvider.Key = Encoding.ASCII.GetBytes(keystring);
            descryptoServiceProvider.IV = Encoding.ASCII.GetBytes(keystring);
            byte[] array = Convert.FromBase64String(text);
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, descryptoServiceProvider.CreateDecryptor(),
                CryptoStreamMode.Write);
            cryptoStream.Write(array, 0, array.Length);
            cryptoStream.FlushFinalBlock();
            text = Encoding.Unicode.GetString(memoryStream.ToArray());
            string text2 = text;
            result = text2;


            return result;
        }

        // Token: 0x06000986 RID: 2438 RVA: 0x0003CA9C File Offset: 0x0003AC9C
        public static void tobase64Utf8stringfile(string s_file)
        {
            string str = File.ReadAllText(s_file);
            byte[] bytes = Encoding.UTF8.GetBytes(Strings.Trim(str));
            File.WriteAllText(s_file, Convert.ToBase64String(bytes));
        }

        // Token: 0x06000987 RID: 2439 RVA: 0x0003CAD0 File Offset: 0x0003ACD0
        public static void tobase64stringfile(string s_file)
        {
            string str = File.ReadAllText(s_file);
            byte[] bytes = Encoding.Default.GetBytes(Strings.Trim(str));
            File.WriteAllText(s_file, Convert.ToBase64String(bytes));
        }

        // Token: 0x06000988 RID: 2440 RVA: 0x0003CB04 File Offset: 0x0003AD04
        public static bool unencrypt(string filepath)
        {
            checked
            {
                bool result;
                try
                {
                    FileInfo fileInfo = new FileInfo(filepath);
                    byte[] array = new byte[(int)(fileInfo.Length - 1L) + 1];
                    FileStream fileStream = new FileStream(filepath, FileMode.Open, FileAccess.ReadWrite);
                    fileStream.Read(array, 0, array.Length);
                    fileStream.Position = 0L;
                    fileStream.Write(array, array.Length - 10, 10);
                    fileStream.Write(array, 0, array.Length - 10);
                    fileStream.Close();
                    result = true;
                }
                catch (Exception ex)
                {
                    result = false;
                }

                return result;
            }
        }

        // Token: 0x06000989 RID: 2441 RVA: 0x0003C058 File Offset: 0x0003A258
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
                CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read);
                result = cryptoStream;
            }
            catch (Exception ex)
            {
                result = null;
            }

            return result;
        }

        // Token: 0x0600098A RID: 2442 RVA: 0x0003CBA0 File Offset: 0x0003ADA0
        public static Stream Decryptxml(string sInputFilename, string sKey)
        {
            Stream result;
            try
            {
                DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
                descryptoServiceProvider.Key = Encoding.ASCII.GetBytes(sKey);
                descryptoServiceProvider.IV = Encoding.ASCII.GetBytes(sKey);
                FileStream stream = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
                ICryptoTransform transform = descryptoServiceProvider.CreateDecryptor();
                CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read);
                result = cryptoStream;
            }
            catch (Exception ex)
            {
                result = null;
            }

            return result;
        }

        // Token: 0x0600098B RID: 2443 RVA: 0x0003CC18 File Offset: 0x0003AE18
        public static void EncryptFile(string sInputFilename, string sKey)
        {
            FileStream fileStream = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
            ICryptoTransform transform = new DESCryptoServiceProvider
            {
                Key = Encoding.ASCII.GetBytes(sKey),
                IV = Encoding.ASCII.GetBytes(sKey)
            }.CreateEncryptor();
            byte[] array = new byte[checked((int)(fileStream.Length - 1L) + 1)];
            fileStream.Read(array, 0, array.Length);
            fileStream.Close();
            fileStream.Dispose();
            GC.Collect();
            FileStream stream = new FileStream(sInputFilename, FileMode.Create, FileAccess.Write);
            CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Write);
            cryptoStream.Write(array, 0, array.Length);
            cryptoStream.Close();
        }

        // Token: 0x0600098C RID: 2444 RVA: 0x0003CCBC File Offset: 0x0003AEBC
        public static Stream DecryptFile(string sInputFilename, string sKey, string ks_id, string tempspecialdir)
        {
            Stream result;
            try
            {
                DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
                descryptoServiceProvider.Key = Encoding.ASCII.GetBytes(sKey);
                descryptoServiceProvider.IV = Encoding.ASCII.GetBytes(sKey);
                FileStream fileStream = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
                ICryptoTransform transform = descryptoServiceProvider.CreateDecryptor();
                CryptoStream stream = new CryptoStream(fileStream, transform, CryptoStreamMode.Read);
                MemoryStream memoryStream = new MemoryStream();
                StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.Default);
                StreamReader streamReader = new StreamReader(stream, Encoding.Default);
                string text = streamReader.ReadToEnd();
                text = text.Replace("pictureurl", tempspecialdir.Replace("\\", "\\\\") + "\\\\picture\\\\");
                text = text.Replace("c:\\winks\\picture", tempspecialdir + "\\" + ks_id + "\\picture")
                    .Replace("c:\\winks\\", "c:\\kaoshi\\");
                streamWriter.Write(text);
                streamWriter.Flush();
                streamReader.Close();
                memoryStream.Position = 0L;
                fileStream.Close();
                result = memoryStream;
            }
            catch (Exception ex)
            {
                result = null;
            }

            return result;
        }

        // Token: 0x0600098D RID: 2445 RVA: 0x0003CDE4 File Offset: 0x0003AFE4
        public static bool unencrypt(string sourcefilepath, string targetfile)
        {
            checked
            {
                bool result;
                try
                {
                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourcefilepath);
                    int num = (int)Math.Round(Conversion.Val(fileNameWithoutExtension) % 30.0);
                    if (num <= 10)
                    {
                        num = 30;
                    }

                    FileInfo fileInfo = new FileInfo(sourcefilepath);
                    byte[] array = new byte[(int)(fileInfo.Length - 1L) + 1];
                    FileStream fileStream = new FileStream(sourcefilepath, FileMode.Open, FileAccess.Read);
                    FileStream fileStream2 = new FileStream(targetfile, FileMode.Create, FileAccess.Write);
                    fileStream.Read(array, 0, array.Length);
                    fileStream2.Position = 0L;
                    fileStream2.Write(array, array.Length - num, num);
                    fileStream2.Write(array, 0, array.Length - num);
                    fileStream2.Close();
                    fileStream.Close();
                    fileStream.Dispose();
                    fileStream2.Dispose();
                    int generation = GC.GetGeneration(fileStream2);
                    GC.Collect(generation);
                    result = true;
                }
                catch (Exception ex)
                {
                    Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
                    GC.Collect();
                    result = false;
                }

                return result;
            }
        }

        // Token: 0x0600098E RID: 2446 RVA: 0x0003CEFC File Offset: 0x0003B0FC
        public static bool unencrypt30(string sourcefilepath, string targetfile)
        {
            checked
            {
                bool result;
                try
                {
                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourcefilepath);
                    int num = (int)Math.Round(Conversion.Val(fileNameWithoutExtension) % 30.0);
                    if (num <= 10)
                    {
                        num = 30;
                    }

                    FileInfo fileInfo = new FileInfo(sourcefilepath);
                    byte[] array = new byte[(int)(fileInfo.Length - 1L) + 1];
                    FileStream fileStream = new FileStream(sourcefilepath, FileMode.Open, FileAccess.Read);
                    FileStream fileStream2 = new FileStream(targetfile, FileMode.Create, FileAccess.Write);
                    fileStream.Read(array, 0, array.Length);
                    fileStream2.Position = 0L;
                    fileStream2.Write(array, array.Length - num, num);
                    fileStream2.Write(array, 0, array.Length - num);
                    fileStream2.Close();
                    fileStream.Close();
                    fileStream.Dispose();
                    fileStream2.Dispose();
                    int generation = GC.GetGeneration(fileStream2);
                    GC.Collect(generation);
                    result = true;
                }
                catch (Exception ex)
                {
                    GC.Collect();
                    Interaction.MsgBox("请重按查看视频或关闭视频窗体后按查看视频", MsgBoxStyle.OkOnly, null);
                    result = false;
                }

                return result;
            }
        }
    }
}