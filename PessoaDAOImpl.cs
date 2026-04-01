using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;

public class PessoaDAOImpl : IPessoaDAO
{
    private readonly string connectionString = "Server=localhost;Database=Crud;User ID=usuario;Password=12345678;";

    // Create
    public void Insert(Pessoa pessoa)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            // Comando SQL
            string query = "INSERT INTO Pessoa (nome, cpf) VALUES (@nome, @cpf)";
            // Cria objeto de conexão/execução...?
            MySqlCommand command = new MySqlCommand(query, connection);
            // Linka atributos com a tabela
            command.Parameters.AddWithValue("@nome", pessoa.nome);
            command.Parameters.AddWithValue("@cpf", pessoa.cpf);
            // Abre conexão
            connection.Open();
            command.ExecuteNonQuery(); // Executa o INSERT
        }
    }

    // Read
    public List<Pessoa> GetAll()
    {
        // Cria um array pra listar Pessoa
        List<Pessoa> pessoas = new List<Pessoa>();

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            // Comando SQL
            string query = "SELECT * FROM Pessoa";

            MySqlCommand command = new MySqlCommand(query, connection);
            connection.Open();

            // Leitor de dados SQL
            MySqlDataReader reader = command.ExecuteReader();

            // Vai ler enquanto tiver coisa pra ler?
            while (reader.Read())
            {
                pessoas.Add(new Pessoa
                {
                    // Pega o id e converte pra int?
                    id = Convert.ToInt32(reader["id"]),
                    nome = reader["nome"].ToString(), // Pega o nome como string?
                    cpf = reader["cpf"].ToString() // Pega o cpf como string?
                });
            }

            // Para a leitura
            reader.Close();
        }

        // Retornar a lista de pessoas
        return pessoas;
    }

    // Read com especificação
    public Pessoa GetById(int id)
    {
        throw new NotImplementedException();
    }

    // Update
    public void Update(Pessoa pessoa)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            string query = "UPDATE Pessoa SET nome = @nome, cpf = @cpf WHERE id = @id";

            MySqlCommand command = new MySqlCommand(query, connection);

            // Linka atributos com a tabela
            command.Parameters.AddWithValue("@nome", pessoa.nome);
            command.Parameters.AddWithValue("@cpf", pessoa.cpf);
            // Abre conexão
            connection.Open();
            command.ExecuteNonQuery(); // Executa o INSERT
        }
    }

    // Delete
    public void Delete(int id)
    {
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            string query = "DELETE Pessoa WHERE id = @id";

            MySqlCommand command = new MySqlCommand(query, connection);

            // Linka atributos com a tabela
            command.Parameters.AddWithValue("@id", id);
            // Abre conexão
            connection.Open();
            command.ExecuteNonQuery(); // Executa o INSERT
        }
    }

}
