using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal abstract class User
    {
        private String _name, _surname, _email, _password;

        #region Properties
        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public String Surname
        {
            get { return _surname; }
            set { _surname = value; }
        }   

        public String Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public String Password
        {
            get { return _password; }
            set { _password = value; }
        }
        #endregion

        protected User(String name, String surname, String email, String password)
        {
            _name = name;
            _surname = surname;
            _email = email;
            _password = password;
        }

        public override String ToString()
        {
            return $"Name: {_name}, Surname: {_surname}, Email: {_email}";
        }
    }
}
