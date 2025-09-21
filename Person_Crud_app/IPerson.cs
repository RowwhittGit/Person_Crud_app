using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace Person_Crud_app
{
    public interface IPerson
    {
        void Add(Person_Crud_app.Person person);
        void Update(Person_Crud_app.Person person);
        void Delete(int id);
        List<Person_Crud_app.Person> GetAll();
    }
}

