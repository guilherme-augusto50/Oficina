using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace Oficina
{
    public class Carros
    {
        private int id;
        private string carro;
        private string placa;
        private string modelo;
        private string ano;
        private string cor;
        private string servico;
        private int mecanico_id;

        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        public string Carro
        {
            get { return carro; }
            set { carro = value; }
        }
        public string Placa
        {
            get { return placa; }
            set { placa = value; }
        }
        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }
        public string Ano
        {
            get { return ano; }
            set { ano = value; }
        }
        public string Cor
        {
            get { return cor; }
            set { cor = value; }
        }
        public string Servico
        {
            get { return servico; }
            set { servico = value; }
        }
        public int Mecanico_id
        {
            get { return mecanico_id; }
            set { mecanico_id = value; }
        }

        public void inserirCarros()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=Oficina.sqlite;Version=3;"))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Carros 
                           (carro, placa, modelo, ano, cor, servico, mecanico_id) 
                           VALUES (@carro, @placa, @modelo, @ano, @cor, @servico, @mecanico_id)";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@carro", carro);
                        cmd.Parameters.AddWithValue("@placa", placa);
                        cmd.Parameters.AddWithValue("@modelo", modelo);
                        cmd.Parameters.AddWithValue("@ano", ano);
                        cmd.Parameters.AddWithValue("@cor", cor);
                        cmd.Parameters.AddWithValue("@servico", servico);
                        cmd.Parameters.AddWithValue("@mecanico_id", mecanico_id);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao inserir carro: " + ex.Message);
            }
        }
        // fazer mostrar carros no datagridview
        public DataTable visualizarcarros(int Mecanico_id)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=Oficina.sqlite;Version=3;"))
                {
                    conn.Open();
                    string sql = "SELECT * FROM Carros WHERE mecanico_id = @mecanico_id";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mecanico_id", Mecanico_id);

                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao visualizar carros: " + ex.Message);
                return null;
            }
        }

        public void editarcarros()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=Oficina.sqlite;Version=3;"))
                {
                    conn.Open();
                    string sql = "UPDATE Carros SET carro = @carro, placa = @placa, modelo = @modelo, ano = @ano, cor = @cor, servico = @servico WHERE id = @id";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@carro", carro);
                        cmd.Parameters.AddWithValue("@placa", placa);
                        cmd.Parameters.AddWithValue("@modelo", modelo);
                        cmd.Parameters.AddWithValue("@ano", ano);
                        cmd.Parameters.AddWithValue("@cor", cor);
                        cmd.Parameters.AddWithValue("@servico", servico);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao editar carros: " + ex.Message);
            }
        }
        public void excluircarros(int id)
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=Oficina.sqlite;Version=3;"))
                {
                    conn.Open();
                    string sql = "DELETE FROM Carros WHERE id = @id";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao excluir carros: " + ex.Message);
            }
        }
    
        public DataTable listarpornome(int IdUsuario, string busca)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=Oficina.sqlite;Version=3;"))
                {
                    conn.Open();
                    string sql = "SELECT * FROM Carros WHERE mecanico_id = @mecanico_id AND (carro LIKE @busca OR placa LIKE @busca OR modelo LIKE @busca OR ano LIKE @busca OR cor LIKE @busca OR servico LIKE @busca)";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mecanico_id", IdUsuario);
                        cmd.Parameters.AddWithValue("@busca", "%" + busca.Trim() + "%");
                        SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao listar carros por nome: " + ex.Message);
                return null;
            }
            return dt;
        }
    } 
}
