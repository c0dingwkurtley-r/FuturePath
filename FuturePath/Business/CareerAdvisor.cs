using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal class CareerAdvisor : User
    {
        private string _advisorID;

        #region Properties

        public string AdvisorID
        {
            get { return _advisorID; }
            set { _advisorID = value; }
        }

        #endregion
        public CareerAdvisor(string name, string surname, string email, string password, string advisorID) : base(name, surname, email, password)
        {
            _advisorID = advisorID;
        }

        public override string ToString()
        {
            return base.ToString() + $", AdvisorID: {_advisorID}";
        }
    }
}
