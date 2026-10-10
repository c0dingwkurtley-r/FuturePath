using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal class Learner : User
    {
        private string _schoolName, _province;
        private int _grade;

        private List<LearnerResult> _results = new List<LearnerResult>();

        private List<LearnerInterestResponse> _interestResponses = new List<LearnerInterestResponse>();

        #region Properties

        public string SchoolName
        {
            get { return _schoolName; }
            set { _schoolName = value; }
        }

        public string Province
        {
            get { return _province; }
            set { _province = value; }
        }

        public int Grade
        {
            get { return _grade; }
            set { _grade = value; }
        }

        #endregion

        public Learner(string name, string surname, string email, string password, string schoolName, string province, int grade) : base(name, surname, email, password)
        {
            _schoolName = schoolName;
            _province = province;
            _grade = grade;
        }

        #region Methods

        public void AddResult(LearnerResult result)
        {
            _results.Add(result);
        }

        public List<LearnerResult> GetResults()
        {
            return new List<LearnerResult>(_results);
        }

        public void AddInterestResponse(LearnerInterestResponse response)
        {
            _interestResponses.Add(response);
        }

        public List<LearnerInterestResponse> GetInterestResponses()
        {
            return new List<LearnerInterestResponse>(_interestResponses);
        }
        #endregion

        public override string ToString()
        {
            return base.ToString() + $", SchoolName: {_schoolName}, Province: {_province}, Grade: {_grade}";
        }
    }
}
