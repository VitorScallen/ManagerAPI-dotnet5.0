using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Manager.Domain.Validators;

namespace Manager.Domain.Entities
{
    public class User : Base
    {
        //Properties
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }

        protected User() { }

        public User(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
            _errors = new List<string>();
        }

        //Update method Name - comportamental
        public void ChangeName(string name)
        {
            Name = name;
            Validate();
        }

        //Update method Email - comportamental
        public void ChangeEmail(string email)
        {
            Email = email;
            Validate();
        }

        //Update method Password - comportamental
        public void ChangePassword(string password)
        {
            Password = password;
            Validate();
        }

        //Validação
        public override bool Validate()
        {
            var validator = new UserValidator();
            var validation = validator.Validate(this);

            if (!validation.IsValid)
            {
                foreach (var error in validation.Errors)
                {
                    _errors.Add(error.ErrorMessage);
                }

                throw new Exception("Alguns campos estão inválidos, por favor corrija-os!" + _errors[0]);
            }
            
            return true;
        }
    }
}