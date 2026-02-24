using Microsoft.Data.SqlClient;
using HelpDeskApp.Models;
namespace HelpDeskApp.Repositorio
{
    public class ListaServicos
    {
        private readonly string _connectionString;

        public ListaServicos(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Chamado> ListarTodos()
        {
            var lista = new List<Chamado>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT Id, Titulo, Solicitante, Prioridade, Resolvido, SetorId  FROM Chamados";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Chamado
                        {
                            Id = (int)reader["Id"],
                            SetorId = (int)reader["SetorId"],
                            Titulo = reader["Titulo"].ToString(),
                            Solicitante = reader["Solicitante"].ToString(),
                            Prioridade = reader["Prioridade"].ToString(),
                            Resolvido = (bool)reader["Resolvido"]
                        });
                    }
                }
                conn.Close();
            }
            return lista;
        }
        public List<Setor> ListarTodosSetores()
        {
            var lista = new List<Setor>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT Id, Nome, Localizacao  FROM Setor";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Setor
                        {
                            Id = (int)reader["Id"],
                            Nome = reader["Nome"].ToString(),
                            Localizacao = reader["Localizacao"].ToString(),
                        });
                    }
                }
                conn.Close();
            }
            return lista;
        }

        public void AdicionarSetor(Setor bagulho)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO Setor (Nome, Localizacao) VALUES (@setor, @localizacao)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@setor", bagulho.Nome);
                cmd.Parameters.AddWithValue("@localizacao", bagulho.Localizacao);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Adicionar(Chamado bagulho)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO Chamados (Titulo, Solicitante, SetorId, Prioridade, Resolvido) VALUES (@titulo, @solicitante,@setorid, @prioridade, @resolvido )";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@titulo", bagulho.Titulo);
                cmd.Parameters.AddWithValue("@solicitante", bagulho.Solicitante);
                cmd.Parameters.AddWithValue("@prioridade", bagulho.Prioridade);
                cmd.Parameters.AddWithValue("@resolvido", bagulho.Resolvido);
                cmd.Parameters.AddWithValue("@setorid", bagulho.SetorId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Chamados WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void ExcluirSetor(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Setor WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Concluir(bool resolvido, int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {

                string sql = @"UPDATE Chamados
                       SET Resolvido = @resolvido
                       WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@resolvido", resolvido);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void EditarSetor(string localizacao, string nome, int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {

                string sql = @"UPDATE Setor
                       SET localizacao = @localizacao,
                           nome = @nome
                       WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nome", nome);
                cmd.Parameters.AddWithValue("@localizacao", localizacao);

                Console.WriteLine("ID: " + id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Setor BuscarPorId(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT Id, Nome, Localizacao FROM Setor WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Setor
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Nome = reader.GetString(reader.GetOrdinal("Nome")),
                            Localizacao = reader.GetString(reader.GetOrdinal("Localizacao"))
                        };
                    }
                    else
                    {
                        return null; // Se não encontrou
                    }
                }
            }
        }

    }
}
