using System.Collections.Generic;

public interface IPessoaDAO
{
    List<Pessoa> GetAll();
    Pessoa GetById(int id);
    void Insert(Pessoa pessoa);
    void Update(Pessoa pessoa);
    void Delete(int id);
}
