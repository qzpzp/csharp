using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;


namespace MenMenDaTi
{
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
			xmlNamespaceManager.AddNamespace("cp", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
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
					DictionaryEntry dictionaryEntry = (obj != null) ? ((DictionaryEntry)obj) : default(DictionaryEntry);
					try
					{
						XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("//" + Convert.ToString(dictionaryEntry.Key), nsmgr);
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
					XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("//" + Prefix + ":" + nodename, xmlNamespaceManager);
					if (xmlElement != null)
					{
						xmlElement.InnerText = NodeValue;
					}
					else
					{
						XmlElement xmlElement2 = (XmlElement)xmlDocument.SelectSingleNode("//cp:coreProperties", xmlNamespaceManager);
						if (xmlElement2 != null)
						{
							XmlElement xmlElement3 = xmlDocument.CreateElement(Prefix, nodename, xmlNamespaceManager.LookupNamespace(Prefix));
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
					DictionaryEntry dictionaryEntry = (obj != null) ? ((DictionaryEntry)obj) : default(DictionaryEntry);
					XmlAttribute xmlAttribute = (XmlAttribute)xmlDocument.SelectSingleNode(dictionaryEntry.Key.ToString(), nsmgr);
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
					DictionaryEntry dictionaryEntry = (obj != null) ? ((DictionaryEntry)obj) : default(DictionaryEntry);
					((XmlAttribute)xmlDocument.SelectSingleNode(dictionaryEntry.Key.ToString(), nsmgr)).Value = dictionaryEntry.Value.ToString();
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
}