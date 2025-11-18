using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ErrorModels
{
    public class ValidationErrors
    {
        public string Filed {  get; set; }
        public IEnumerable<string> Errors { get; set; } = [];
    }
}
