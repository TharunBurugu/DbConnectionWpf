using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Configuration;
using DbConnectionViaWpf.StdModels;

namespace DbConnectionViaWpf.Db
{
    public class StdDb : DbContext
    {
        public StdDb() : base(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString)
        {

        }

        public DbSet<StdModel> entities { get; set; }
    }
}
