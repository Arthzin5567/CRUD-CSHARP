using MySql.Data.MySqlClient;

class Program
{
    static void Main(string[] args)
    {
        // String de conexão com o banco
        string connStr = "Server=localhost;Database=Crud;User ID=usuario;Password=12345678;";

        // Fazer conexão e testá-la

        using (var conn = new MySqlConnection(connStr))
        {
            try
            {
                // Conexão bem sucedida
                conn.Open();
                Console.WriteLine("Connected to MySQL!");
            }
            catch (Exception ex)
            {
                // Retorna mensagem de erro
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // Objeto com os métodos crud...?
        IPessoaDAO pessoaDAO = new PessoaDAOImpl();

        // Create
        var novaPessoa = new Pessoa {nome = "Jorge", cpf = "12345678910"};
        pessoaDAO.Insert(novaPessoa);

        // Read
        var pessoas = pessoaDAO.GetAll();
        foreach (var p in pessoas)
        {
            Console.WriteLine($"{p.id} - {p.nome} - {p.cpf}");
        }

    }
}