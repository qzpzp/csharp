using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Usv
    {
        /// <summary>
        /// 
        /// </summary>
        public string videolabel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double videorate { get; set; }
    }

    public class Video
    {
        /// <summary>
        /// 
        /// </summary>
        public string username { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int lmid { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string lmguid { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double submitshu { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double testscore { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double examfs { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double studfs { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double videorate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string testdate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Usv> usvlst { get; set; }
    }

    public class ShiPin
    {
        /// <summary>
        /// 
        /// </summary>
        public List<Video> uslist { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string success { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string bkpa { get; set; }
        /// <summary>
        /// 读取成功。
        /// </summary>
        public string msg { get; set; }
    }

}
