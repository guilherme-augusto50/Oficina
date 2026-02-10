using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Oficina
{
    public class database
    {
        //banco de dados
        private static string CaminhoDB = "Oficina.sqlite";

        public static void CriarBanco()
        {
            if (!File.Exists(CaminhoDB))
            {
                SQLiteConnection.CreateFile(CaminhoDB);    
            }

            using (var conn = new SQLiteConnection($"Data Source={CaminhoDB};Version=3;"))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(conn))
                {
                    cmd.CommandText = "PRAGMA foreign_keys = ON;";
                    cmd.ExecuteNonQuery();
                }

                string Mecanico = @"CREATE TABLE IF NOT EXISTS Mecanico (
                        id INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
                        name TEXT NOT NULL,
                        email TEXT NOT NULL UNIQUE,
                        senha TEXT NOT NULL
                    );";
                using (var cmd = new SQLiteCommand(Mecanico, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string Carros = @"CREATE TABLE IF NOT EXISTS Carros (
                        id INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
                        carro TEXT NOT NULL,
                        placa TEXT NOT NULL,
                        modelo TEXT DEFAULT 'Não informado',
                        ano TEXT NOT NULL,
                        cor TEXT DEFAULT 'Não informado',
                        servico TEXT NOT NULL,
                        mecanico_id INTEGER NOT NULL,
                        FOREIGN KEY (mecanico_id) REFERENCES Mecanico(id) ON DELETE CASCADE
                    );";
                using (var cmd = new SQLiteCommand(Carros, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }


        //Função para criptogrfar a senha no banco de dados
        public static string CriptografarSenha(string Senha)
        {
            try
            {
                using (SHA256 sha256Hash = SHA256.Create())
                {
                    byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(Senha));
                    StringBuilder builder = new StringBuilder();
                    for (int i = 0; i < bytes.Length; i++)
                    {
                        builder.Append(bytes[i].ToString("x2"));
                    }

                    return builder.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível criptografar a senha: " + ex.Message, "Erro - Método Criptografar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
        }
        //Função para verificar se o email é válido
        public static bool verificarEmail(string email)
        {
            string emailValido = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            Regex regex = new Regex(emailValido);
            return regex.IsMatch(email);
        }

        //Função para verificar se o email já existe no banco de dados
        public static bool verificarEmailExistente(string email)
        {
            try
            {
                using (var conn = new SQLiteConnection($"Data Source={CaminhoDB};Version=3;"))
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM Mecanico WHERE email = @email";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        long count = (long)cmd.ExecuteScalar();
                        if (count > 0)
                        {
                            //MessageBox.Show("Email já cadastrado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao verificar email no banco de dados. " + ex.Message, "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        //Função para inserir um mecanico no banco de dados
        public void InserirMecanico(Mecanicos mecanicos)
        {
            try
            {
                using (var conn = new SQLiteConnection($"Data Source={CaminhoDB};Version=3;"))
                {
                    conn.Open();
                    if (!verificarEmail(mecanicos.Email))
                    {
                        MessageBox.Show("Email inválido.", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string sql = "INSERT INTO Mecanico (name, email, senha) VALUES (@name, @email, @senha)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        string senhaCriptografada = CriptografarSenha(mecanicos.Senha);
                        cmd.Parameters.AddWithValue("@name", mecanicos.Name);
                        cmd.Parameters.AddWithValue("@email", mecanicos.Email);
                        cmd.Parameters.AddWithValue("@senha", senhaCriptografada);
                        int resutado = cmd.ExecuteNonQuery();
                        if (resutado > 0)
                        {
                            MessageBox.Show("Mecanico inserido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            Console.WriteLine("Erro ao inserir mecanico no banco.", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao inserir mecanico no banco. " + ex.Message, "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Função para fazer login do mecanico
        public bool LoginMecanico(Mecanicos mecanicos)
        {
            try {
                using (var conn = new SQLiteConnection($"Data Source={CaminhoDB};Version=3;"))
                {
                    conn.Open();
                    string sql = "SELECT id, name FROM Mecanico WHERE email = @email AND senha = @senha";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        string senhaCriptografada = CriptografarSenha(mecanicos.Senha);
                        cmd.Parameters.AddWithValue("@email", mecanicos.Email);
                        cmd.Parameters.AddWithValue("@senha", senhaCriptografada);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                mecanicos.ID = reader.GetInt32("id");
                                mecanicos.Name= reader.GetString("name");
                                //MessageBox.Show("Login realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return true;
                            }
                            else
                            {
                                MessageBox.Show("Email ou senha incorretos.", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        return false;
                    }
                }
            }catch (Exception ex)
            {
                MessageBox.Show("Erro ao fazer login no banco de dados. " + ex.Message, "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        //Função para redefinir a senha do mecanico
        public bool RedefinirSenha(string email, string senha) {
            try{
                if(!verificarEmail(email)) 
                { 
                    MessageBox.Show("Email inválido.", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                    return false;
                }
                Mecanicos mecanicos = new Mecanicos();
                using (var conn = new SQLiteConnection($"Data Source={CaminhoDB};Version=3;"))
                {
                    conn.Open();

                    string verificarSql = "SELECT COUNT(*) FROM Mecanico WHERE email= @email";
                    using (var verificarCmd = new SQLiteCommand(verificarSql, conn))
                    {
                        verificarCmd.Parameters.AddWithValue("@email", email);
                        long count = (long)verificarCmd.ExecuteScalar();
                        if (count == 0)
                        {
                            MessageBox.Show("Email não encontrado.", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                    string sql = "UPDATE Mecanico SET senha = @senha WHERE email = @email";
                    using (var cmd = new SQLiteCommand(sql, conn)) {                         
                        string senhaCriptografada = CriptografarSenha(senha);

                        cmd.Parameters.AddWithValue("@senha", senhaCriptografada);
                        cmd.Parameters.AddWithValue("@email", email);
                        int resultado = cmd.ExecuteNonQuery();
                        if (resultado > 0)
                        {
                            MessageBox.Show("Senha redefinida com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Erro ao redefinir senha.", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex) 
            { 
                MessageBox.Show("Erro ao redefinir senha. " + ex.Message, "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                return false;
            }
        }
    }
}
