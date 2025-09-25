using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Item.Core.ModelDto
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public DateTime ExpireAt { get; set; }
        public string Username { get; set; }
    }

}
