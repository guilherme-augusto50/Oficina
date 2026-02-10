using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;

namespace Oficina
{
    public class Mecanicos
    {
        private int id;
        private string name;
        private string email;
        private string senha;
        private string carro_id;
        private string cliente_id;
        public int ID
        {
            get { return id; }
            set { id = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public string Senha
        {
            get { return senha; }
            set { senha = value; }
        }
        public string Carro_id
        {
            get { return carro_id; }
            set { carro_id = value; }
        }
        public string Cliente_id
        {
            get { return cliente_id; }
            set { cliente_id = value; }
        }
    }
}
