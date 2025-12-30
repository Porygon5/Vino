using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoTransverse.Dto
{
    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;

        public string MotDePasse { get; set; } = string.Empty;
    }
}