# Coisas que aprendi

## Repositório Genérico

Os métodos do repositório para crud, não tevem conter:

- Update
  > Pq é muito genérico, cada classe que deve saber o como fazer suas atualizações, o update vai para a camada da aplicação

Métodos que não devem ser assíncronos:

- Add
- Delete
  > Pois eles não acessam o banco, só trocam o estado da entidade, a operação só ocorre no Save Changes (_que deve ser assíncrono_)

---

# Dúvidas

## Repositório

- Como Evitar select no Remove
