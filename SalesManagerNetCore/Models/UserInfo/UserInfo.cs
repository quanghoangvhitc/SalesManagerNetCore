using SalesManagerNetCore.ViewModels.UserInfo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace SalesManagerNetCore.Models.UserInfo
{
    public class UserInfo
    {
        public VUserInfo Login(string userName, string pwd)
        {
            var info = new VUserInfo();

            string q = string.Format("SELECT * FROM userinfo WHERE username = '{0}' and password = '{1}'", userName.RemoveCharInjection(), Crypto.ToMD5(pwd.RemoveCharInjection()));
            SqlCommand cmd = new SqlCommand(q);
            ActionValue actValue;
            using (DbConnection ctx = new DbConnection())
            {
                try
                {
                    actValue = new ActionValue() { Status = true, Data = ctx.GetTable(cmd) };
                }
                catch (Exception ex)
                {
                    actValue = new ActionValue() { Status = false, Message = ex.Message };
                }
            };
            if (actValue.Status)
            {
                return (from r in (actValue.Data as DataTable).AsEnumerable()
                        select new VUserInfo
                        {
                            Id = r.Field<int>("id"),
                            Username = r["username"].ToString(),
                            FullName = r["fullname"].ToString(),
                            Email = r["email"].ToString(),
                            Cmnd = r["cmnd"].ToString(),
                            Phone = r["phone"].ToString(),
                            Dob = r.ToDateTime("dob"),
                            Address = r["address"].ToString(),
                            IsAdmin = r.ToBoolean("isadmin"),
                            IsManager = r.ToBoolean("ismanager")
                        }).FirstOrDefault();
            }
            return null;
        }
    }
}
