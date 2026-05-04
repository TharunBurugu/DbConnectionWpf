using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbConnectionViaWpf.StdModels
{
    public class StdModel
    {
        [Key]
        public string Name { get; set; }
        public int Section { get; set; }
        public string Address { get; set; }
        public string Type { get; set; }
    }
}
