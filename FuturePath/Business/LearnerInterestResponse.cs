using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    public class LearnerInterestResponse
    {
        private int _questionNum;

        /* The learner's response to the question is mapped as follows:
         * -1 = Neither
         * 0 = False
         * 1 = True
         */ 
        private int _response; 

        #region Properties

        public int QuestionNum
        {
            get { return _questionNum; }
            set { _questionNum = value; }
        }

        public int Response
        {
            get { return _response; }
            set { _response = value; }
        }

        #endregion

        public LearnerInterestResponse(int questionNum, int response)
        {
            _questionNum = questionNum;
            _response = response;
        }

        public override string ToString()
        {
<<<<<<< HEAD
            return $"Question Number: {_questionNum}, Response: {_response}";
=======
            return $"Question: {_questionNum}, Response: {_response}";
>>>>>>> origin/main
        }
    }
}
