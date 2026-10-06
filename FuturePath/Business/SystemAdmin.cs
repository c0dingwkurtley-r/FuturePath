using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal class SystemAdmin : User
    {
        private string _adminID;

        #region Properties
        
        public string AdminID
        {
            get { return _adminID; }
            set { _adminID = value; }
        }

        #endregion

        public SystemAdmin(string name, string surname, string email, string password, string adminID) : base(name, surname, email, password)
        {
            _adminID = adminID;
        }

        public override string ToString()
        {
            return base.ToString() + $", AdminID: {_adminID}";
        }
    }
}
