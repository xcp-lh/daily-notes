using OpenAuth.App.Request;
using OpenAuth.Repository.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Response
{
    public class ProjectSatisticsResp
    {

        /// <summary>
        /// 进行中
        /// </summary>
        public int InProgress { get; set; }

        /// <summary>
        /// 已完成
        /// </summary>
        public int Completed { get; set; }


        /// <summary>
        /// 超期项目
        /// </summary>
        public int OverDue { get; set; }


        public List<GetTaskEditorListResp> OverDueList { get; set; }
        public List<GetTaskEditorListResp> InProgressList { get; set; }


        public List<GetTaskEditorListResp> CompletedList { get; set; }

        /// <summary>
        /// 已关闭项目
        /// </summary>
        public List<GetTaskEditorListResp> DeletedList { get; set; }
        ///// <summary>
        ///// 已关闭项目
        ///// </summary>
        //public int addonsNumberOutput { get; set; }
    }
}
