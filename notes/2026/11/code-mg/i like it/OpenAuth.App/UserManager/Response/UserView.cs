using System;
using Infrastructure;
using OpenAuth.Repository.Domain;

namespace OpenAuth.App.Response
{
    public class UserView
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        /// <returns></returns>
        public string Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// </summary>
        /// <returns></returns>
        public string Account { get; set; }


        /// <summary>
        /// 组织名称
        /// </summary>
        /// <returns></returns>
        public string Name { get; set; }


        /// <summary>
        /// </summary>
        /// <returns></returns>
        public int Sex { get; set; }


        /// <summary>
        /// 当前状态
        /// </summary>
        /// <returns></returns>
        public int Status { get; set; }


        /// <summary>
        /// 组织类型
        /// </summary>
        /// <returns></returns>
        public int Type { get; set; }

        /// <summary>
        /// 直接上级
        /// </summary>
        public string ParentId { get; set; }

        /// <summary>
        /// 直接上级
        /// </summary>
        public string ParentName { get; set; }

        /// <summary>
        /// 工号
        /// </summary>
        public string JobNo { get; set; }

        /// <summary>
        /// 工作时长
        /// </summary>
        /// </summary>
        public int? WorkTime { get; set; }

        /// <summary>
        /// 考勤系统唯一编码
        /// </summary>
        public string Pin { get; set; }


        /// <summary>
        /// 入职时间
        /// </summary>
        public DateTime? InDate { get; set; }

        /// <summary>
        /// 岗位
        /// </summary>
        public string TitleName { get; set; }

        /// <summary>
        /// 职务
        /// </summary>
        public string PositionName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        public DateTime CreateTime { get; set; }



        /// <summary>
        /// 创建人名字
        /// </summary>
        /// <value>The create user.</value>
        public string CreateUser { get; set; }

        /// <summary>
        /// 所属组织名称，多个可用，分隔
        /// </summary>
        /// <value>The organizations.</value>
        public string Organizations { get; set; }

        public string OrganizationIds { get; set; }

        public string OrganizationNames { get; set; }

        //用户的角色
        public string RoleNames { get; set; }
        public string RoleIds { get; set; } = string.Empty;

        public static implicit operator UserView(User user)
        {
            return user.MapTo<UserView>();
        }

        public static implicit operator User(UserView view)
        {
            return view.MapTo<User>();
        }

        public UserView()
        {
            Organizations = string.Empty;
            OrganizationIds = string.Empty;
            CreateUser = string.Empty;
        }
    }

    public class UserViewTemp
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        /// <returns></returns>
        public string Id { get; set; }


        /// <summary>
        /// </summary>
        /// <returns></returns>
        public string Account { get; set; }


        /// <summary>
        /// 组织名称
        /// </summary>
        /// <returns></returns>
        public string Name { get; set; }


        /// <summary>
        /// </summary>
        /// <returns></returns>
        public int Sex { get; set; }


        /// <summary>
        /// 当前状态
        /// </summary>
        /// <returns></returns>
        public int Status { get; set; }


        /// <summary>
        /// 组织类型
        /// </summary>
        /// <returns></returns>
        public int Type { get; set; }

        /// <summary>
        /// 直接上级
        /// </summary>
        public string ParentId { get; set; }

        /// <summary>
        /// 直接上级
        /// </summary>
        public string ParentName { get; set; }

        /// <summary>
        /// 工号
        /// </summary>
        public string JobNo { get; set; }

        /// <summary>
        /// Password
        /// </summary>
        public string Password { get; set; }

        
        /// <summary>
        /// 工作时长
        /// </summary>
        /// </summary>
        public int? WorkTime { get; set; }

        /// <summary>
        /// 考勤系统唯一编码
        /// </summary>
        public string Pin { get; set; }


        /// <summary>
        /// 入职时间
        /// </summary>
        public DateTime? InDate { get; set; }

        /// <summary>
        /// 岗位
        /// </summary>
        public string TitleName { get; set; }

        /// <summary>
        /// 职务
        /// </summary>
        public string PositionName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        public DateTime CreateTime { get; set; }



        /// <summary>
        /// 创建人名字
        /// </summary>
        /// <value>The create user.</value>
        public string CreateUser { get; set; }

        /// <summary>
        /// 所属组织名称，多个可用，分隔
        /// </summary>
        /// <value>The organizations.</value>
        public string Organizations { get; set; }

        public string OrganizationIds { get; set; }

        public string OrganizationNames { get; set; }

        //用户的角色
        public string RoleNames { get; set; }
        public string RoleIds { get; set; } = string.Empty;


    }
}
