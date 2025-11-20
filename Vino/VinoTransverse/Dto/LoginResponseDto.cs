using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinoTransverse.Dto
{
    public class LoginResponseDto
    {
        public int Id { get; set; }

        public string Nom { get; set; } = string.Empty;

        public string Prenom { get; set; } = string.Empty; // Affichage "Bonjour Prénom"

        public bool EstAdmin { get; set; } // Gérer les droits dans le WPF

        public string Token { get; set; } = string.Empty; // Le JWT (token)
    }
}