using OpenAuth.Repository.Core;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.Repository.Domain
{
    /// <summary>
    /// 
    /// </summary>

    [Table("team_user_relation")]
    [SugarTable("team_user_relation")]
    [Tenant("PLM")]
    public class TeamUserRelation : StringEntity
    {

        public string team_id { get; set; }

        public string user_id { get; set; }


        public string role { get; set; } =string.Empty;

        public DateTime create_time { get; set; }

        /// <summary>
        /// 
        /// </summary>

        public string create_id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool is_deleted { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    [Table("team_maintenance")]
    [SugarTable("team_maintenance")]
    [Tenant("PLM")]
    public class TeamMaintenacne : StringEntity
    {

        public string team_name { get; set; }


        public string remark { get; set; }


        public string status { get; set; }

        //public string role { get; set; } = string.Empty;

        public DateTime create_time { get; set; }

        public DateTime update_time { get; set; }

        /// <summary>
        /// 
        /// </summary>

        public string create_id { get; set; }

        public string update_id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool is_deleted { get; set; } = false;

        public string OrgId { get; set; }
    }


    [Table("task_team_relation")]
    [SugarTable("task_team_relation")]
    [Tenant("PLM")]
    public class TaskTeamRelation : StringEntity
    {
        public string task_id { get; set; }

        public string team_id { get; set; }

        public DateTime create_time { get; set; }

        public bool is_deleted { get; set; }

        public DateTime delete_time { get; set; }
    }
}
