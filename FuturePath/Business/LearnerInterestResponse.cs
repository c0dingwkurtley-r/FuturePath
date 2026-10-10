using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal class LearnerInterestResponse
    {
        private string _question;

        /* The learner's response to the question is mapped as follows:
         * -1 = Neither
         * 0 = False
         * 1 = True
         */ 
        private int _response; 

        #region Properties

        public string Question
        {
            get { return _question; }
            set { _question = value; }
        }

        public int Response
        {
            get { return _response; }
            set { _response = value; }
        }

        #endregion

        public LearnerInterestResponse(string question, int response)
        {
            _question = question;
            _response = response;
        }

        public override string ToString()
        {
            return $"Question: {_question}, Response: {_response}";
        }
    }
}
