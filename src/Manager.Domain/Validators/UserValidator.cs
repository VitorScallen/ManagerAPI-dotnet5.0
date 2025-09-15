using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Manager.Domain.Validators
{
    public class UserValidator : AbstractValidator<Entities.User>
    {
        public UserValidator()
        {
            RuleFor(x => x)
                .NotEmpty()
                .WithMessage("Entidade não pode ser vazia.")
                .NotNull()
                .WithMessage("Entidade não pode ser nula.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Nome não pode ser vazio.")
                .NotNull()
                .WithMessage("Nome não pode ser nulo.")
                .MinimumLength(3)
                .WithMessage("Nome deve ter pelo menos 3 caracteres.")
                .MaximumLength(80)
                .WithMessage("Nome deve ter no máximo 80 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email não pode ser vazio.")
                .NotNull()
                .WithMessage("Email não pode ser nulo.")
                .MinimumLength(6)
                .WithMessage("Email deve ter pelo menos 6 caracteres.")
                .MaximumLength(180)
                .WithMessage("Email deve ter no máximo 180 caracteres.")
                .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
                .WithMessage("Email em formato inválido.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Senha não pode ser vazia.")
                .NotNull()
                .WithMessage("Senha não pode ser nula.")
                .MinimumLength(6)
                .WithMessage("Senha deve ter pelo menos 6 caracteres.")
                .MaximumLength(30)
                .WithMessage("Senha deve ter no máximo 30 caracteres.");
        }
    }
}