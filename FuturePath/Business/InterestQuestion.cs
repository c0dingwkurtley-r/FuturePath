using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    public class InterestQuestion
    {
        #region Variables
        private string _question, _interest;
        private int _questionNum;
        #endregion

        #region Properties
        public string Question
        {
            get { return _question; }
            set { _question = value; }
        }

        public string Interest
        {
            get { return _interest; }
            set { _interest = value; }
        }

        public int QuestionNum
        {
            get { return _questionNum; }
        }
        #endregion

        #region Constructor
        public InterestQuestion(int questionNum, string question, string interest)
        {
            _questionNum = questionNum;
            _question = question;
            _interest = interest;
        }
        #endregion
    }
}
