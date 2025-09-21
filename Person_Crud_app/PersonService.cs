using Person_Crud_app;
using Person_Crud_app.Person_Crud_app;
using Person_Crud_app;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Person_Crud_app.Services
{
    public class PersonService
    {
        private readonly IPerson _repo;

        public PersonService()
        {
            _repo = new SqlPersonRepo();
        }

        public void AddPerson(Person person)
        {
            Validate(person);
            _repo.Add(person);
        }

        public void UpdatePerson(Person person)
        {
            Validate(person);
            _repo.Update(person);
        }

        public void DeletePerson(int id)
        {
            _repo.Delete(id);
        }

        public List<Person> GetAllPersons()
        {
            return _repo.GetAll();
        }

        private void Validate(Person person)
        {
            if (string.IsNullOrWhiteSpace(person.FullName))
                throw new System.Exception("Full Name is required.");
            if (string.IsNullOrWhiteSpace(person.Email))
                throw new System.Exception("Email is required.");
        }
    }
}
