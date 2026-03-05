using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorPortal.Application.Models
{
    public class LoginResult
    {
        public bool Succeeded { get; set; }
        public string? Error { get; set; }
    }
}
