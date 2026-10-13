using FuturePath.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal class InformationHandler
    {

        #region variables
        private UserAccountDA userAccDA;
        private LearnerInterestResponseDA learnerInterestResponseDA;
        private LearnerResultDA learnerResultDA;

        #endregion

        #region constructor
        public InformationHandler()
        {
            userAccDA = new UserAccountDA();
            learnerInterestResponseDA = new LearnerInterestResponseDA();
            learnerResultDA = new LearnerResultDA();
        }

        #endregion

        #region methods
        public void capturePersonalDetails(string name, string surname, string email, int grade, string password)
        {
            capturePersonalDetails(name, surname, email, grade, password, null, null);
        }

        public void capturePersonalDetails(string name, string surname, string email, int grade, string password, string school, string province)
        {
           
        }

        //capture academic results
        //capture interest responses
        //capture preferred faculty and programme


        #endregion


    }
}
