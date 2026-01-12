using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Otel.Models.Messages
{
    public class ErrorMessageObj
    {
        public ErrorMessageCode Code { get; set; }
        public string? Message { get; set; }
    }
}
