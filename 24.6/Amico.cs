using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24._6
{
    internal class Amico
    {
      
            public string Nome { get; set; }
            public string Cognome { get; set; }
            public string Indirizzo { get; set; }
            public string Email { get; set; }
            public string Telefono { get; set; }
            public Amico() { }
            public Amico(string nome, string cognome, string indirizzo, string email, string telefono)
            {
                Nome = nome;
                Cognome = cognome;
                Indirizzo = indirizzo;
                Email = email;
                Telefono = telefono;
            }
            public override string ToString()
            {
                return $"Ciao, mi chiamo {Nome} {Cognome} ,indrizzo {Indirizzo} , email {Email},numero tel{Telefono}.\n";
            }

        }
    }

