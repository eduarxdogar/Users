using System;
using System.Collections.Generic;
using System.Text;

namespace Microservicio.Back.Domain.Entities
{
    public class User
    {

        public Guid id { get; private set; }
        public string Name { get; private set; }

        public string Email { get; private set; }

        public Boolean Active { get; private set; }

        //patron value object 
        public sealed record ParameterCreate(Guid Id, string Name, string Email);

        //Patron factory method
        public static User Create(ParameterCreate parameter)
        {
            return new User
            {
                id = parameter.Id,
                Name = parameter.Name,
                Email = parameter.Email,
                Active = true
            };
        }

        // Reglas de negocio encapsuladas
        public void Desactive() => Active = false;
        public void ActiveUser() => Active = true;



    }

}
