using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    public class AdvisorySession
    {
        private int sesId;
        private string email;
        private string degree;
        private string preferredFaculty;
        private string advisoryOutcome;
        private bool showFunding;
        private string eligibility;
        private string preferredProgramme;
        private DateTime sessionDate;
        private Learner _learner;
        private string _fundingInfo;

        #region Data Members
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public string Degree
        {
            get { return degree; }
            set { degree = value; }
        }
        public string AdvisoryOutcome
        {
            get { return advisoryOutcome; }
            set { advisoryOutcome = value; }
        }
        public bool ShowFunding
        {
            get { return showFunding; }
            set { showFunding = value; }
        }
        public string Eligibility
        {
            get { return eligibility; }
            set { eligibility = value; }
        }
        public string PreferredProgramme
        {
            get { return preferredProgramme; }
            set { preferredProgramme = value; }
        }

        public string PreferredFaculty
        {
            get { return preferredFaculty; }
            set { preferredFaculty = value; }   
        }

        public DateTime SessionDate
        {
            get { return sessionDate; }
            set { sessionDate = value; }
        }

        public Learner GetLearner
        {
            get { return _learner; }
        }

        public string FundingInfo
        {
            get { return _fundingInfo; }
            set { _fundingInfo = value; }
        }
        #endregion

        #region Methods
        public AdvisorySession(int sesId, string email, string preferredProgramme, string faculty, string advisoryOutcome, bool showFunding, DateTime sessionDate, Learner learner)
        {
            this.sesId = sesId;
            this.email = email;
            this.advisoryOutcome = advisoryOutcome;
            this.preferredProgramme = preferredProgramme;
            this.faculty = faculty;
            this.showFunding = showFunding;
            this.sessionDate = sessionDate;
            _learner = learner; 
        }     
        #endregion
    }
}
