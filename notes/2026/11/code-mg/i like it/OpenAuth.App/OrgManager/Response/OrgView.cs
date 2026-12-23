using System.Collections.Generic;
using System.ComponentModel;
using OpenAuth.Repository.Domain;

namespace OpenAuth.App.Response;

public class OrgView: SysOrg
{
    /// <summary>
    /// 负责人
    /// </summary>
    [Description("负责人")]
    public string ChairmanName { get; set; }

    /// <summary>
    /// 是否是 OA管理员角色
    /// </summary>

    public bool IsAdministrators { get; set; } = false;

    /// <summary>
    /// 是否是 OA部门领导角色
    /// </summary>
    public bool IsDepartmentLeader { get; set; } = false;


    /// <summary>
    /// LYTK,XRX  英文逗号分割！
    /// </summary>
    public List<string> UserOrgIds { get; set; }
}