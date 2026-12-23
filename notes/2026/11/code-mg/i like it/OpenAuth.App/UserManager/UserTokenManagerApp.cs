using OpenAuth.App.Interface;
using OpenAuth.Repository;
using OpenAuth.Repository.Domain;
using OpenAuth.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.UserManager
{
    public class UserTokenManagerApp : BaseStringApp<UserTokens, OpenAuthDBContextOA>
    {
        public UserTokenManagerApp(
            IUnitWork<OpenAuthDBContextOA> unitWork,
            IRepository<UserTokens, OpenAuthDBContextOA> repository, IAuth auth) : base(unitWork, repository, auth)
        {
        }

        public async Task<int> InsertAsync(UserTokens userTokens)
        {
            return await Repository.AddAsync(userTokens);
        }
    }
}
