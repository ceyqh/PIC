using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PIC.Model
{
    internal class Dispositiu
    {
        public string Id { get; set; }
        public string Nom { get; set; }
        public long IdCategoria { get; set; }
        public string Categoria { get; set; }
        public string Ubicacio { get; set; }
        public string SistemaOperatiu { get; set; }
        public string RAM { get; set; }
        public string CPU { get; set; }
        public string GPU { get; set; }
        public string Credencials { get; set; }
        public string Detalls { get; set; }
        public string Estat { get; set; }

        public string CategoriaFormatat => $"[{IdCategoria}] {Categoria}";
    }
}
