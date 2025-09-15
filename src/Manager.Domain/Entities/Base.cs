using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Manager.Domain.Entities
{
    public abstract class Base
    {
        public long Id { get; set; }
        // Propriedade pública que identifica a entidade de forma única (chave primária, geralmente no banco de dados).

        internal List<string> _errors;
        // Lista interna (só visível dentro do mesmo assembly/projeto) usada para armazenar erros de validação.

        public IReadOnlyCollection<string> Errors => _errors;
        // Exposição pública da lista de erros, mas apenas para leitura.
        // Assim, quem consome a classe pode ver os erros, mas não pode alterar a lista diretamente.

        public abstract bool Validate();
        // Método abstrato (não tem implementação aqui).
        // As classes que herdarem desta deverão obrigatoriamente implementar a lógica de validação
        // e retornar true (válido) ou false (inválido).
    }
}