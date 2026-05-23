using Ecclesia.Models.Entities;

namespace Ecclesia.Models
{
    public class Evento : Entity
    {
        public string Titulo { get; private set; }
    
        public string Descricao { get; private set; }
    
        public DateTime Data { get; private set; }

        public Evento(string titulo, string descricao, DateTime data)
        {
            Id = Guid.NewGuid();
            SetTitulo(titulo);
            SetDescricao(descricao);
            SetData(data);
        }

        public bool SetTitulo(string titulo)
        {
            if(string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException("Titulo cannot be null or whitespace.", nameof(titulo));
            }
            if(string.Equals(Titulo, titulo, StringComparison.OrdinalIgnoreCase))
            {
                return false; 
            }
            Titulo = titulo;
            return true;
        }

        public bool SetDescricao(string descricao)
        {
            if(string.IsNullOrWhiteSpace(descricao))
            {
                throw new ArgumentException("Descricao cannot be null or whitespace.", nameof(descricao));
            }
            if(string.Equals(Descricao, descricao, StringComparison.OrdinalIgnoreCase))
            {
                return false; 
            }
            Descricao = descricao;
            return true;
        }

        public bool SetData(DateTime data)
        {
            if(data < DateTime.Now)
            {
                throw new ArgumentException("Data cannot be in the past.", nameof(data));
            }
            if(Data == data)
            {
                return false; 
            }
            Data = data;
            return true;
        }   
    }
}