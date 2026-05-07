using Ecclesia.Models.Entities;

namespace Ecclesia.Models
{
    public class Doacoes : Entity
    {
        public string Nome { get; set; }
        public decimal Valor { get; set; }
        public string Tipo { get; set; }    
        public DateTime Data { get; set; }  

        public Doacoes(string nome, decimal valor, string tipo, DateTime data)
        {
            Id = Guid.NewGuid();
            SetNome(nome);
            SetValor(valor);
            SetTipo(tipo);
            SetData(data);
        }

        public bool SetNome(string nome)
        {
            if(string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("Nome cannot be null or whitespace.", nameof(nome));
            }
            if(string.Equals(Nome, nome, StringComparison.OrdinalIgnoreCase))
            {
                return false; // No change needed
            }
            Nome = nome;
            return true;
        }

        public bool SetValor(decimal valor)
        {
            if(valor <= 0)
            {
                throw new ArgumentException("Valor must be greater than zero.", nameof(valor));
            }
            if(Valor == valor)
            {
                return false; // No change needed
            }
            Valor = valor;
            return true;
        }

        public bool SetTipo(string tipo)
        {
            if(string.IsNullOrWhiteSpace(tipo))
            {
                throw new ArgumentException("Tipo cannot be null or whitespace.", nameof(tipo));
            }
            if(string.Equals(Tipo, tipo, StringComparison.OrdinalIgnoreCase))
            {
                return false; // No change needed
            }
            Tipo = tipo;
            return true;
        }

        public bool SetData(DateTime data)
        {
            if(data > DateTime.Now)
            {
                throw new ArgumentException("Data cannot be in the future.", nameof(data));
            }
            if(Data == data)
            {
                return false; // No change needed
            }
            Data = data;
            return true;
        }
        
    }
}