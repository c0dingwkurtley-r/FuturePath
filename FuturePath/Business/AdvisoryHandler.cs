using FuturePath.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal class AdvisoryHandler
    {
        #region Variables
        private AdvisorySessionDA advisorySessionDA;
        private ProgrammeReqDA programmeReqDA;
        private InterestMapping _interestMapping;
        private LearnerResultDA learnerResultDA;
        private LearnerInterestResponseDA learnerInterestResponseDA;
        private string _email;
        #endregion

        #region Constructor
        public AdvisoryHandler(InterestMapping interestMapping, string email)
        {
            advisorySessionDA = new AdvisorySessionDA();
            programmeReqDA = new ProgrammeReqDA();
            learnerResultDA = new LearnerResultDA();
            learnerInterestResponseDA = new LearnerInterestResponseDA();
            _interestMapping = interestMapping;
            _email = email;
        }
        #endregion

        #region Output Methods
        public string generateAdvisoryOutcome()
        {
            string outcome = "";

            return outcome;
        }

        public string generateAdvisorySummary()
        {
            string summary = "";

            return summary;
        }

        #endregion

        #region Calculation Methods

        private int calcOverallScore()
        {
            return 0;
        }

        private int calcSubjectScore()
        {
            return 0;
        }

        private int calcMarkScore()
        {
            return 0;
        }

        private int calcInterestScore()
        {
            return 0;
        }

        private int calcFacultyScore()
        {
            return 0;
        }

        private List<string> calcSubjectGap()
        {
            List<string> gaps = new List<string>();

            return gaps;
        }

        private List<string> calcMarkGap()
        {
            List<string> gaps = new List<string>();

            return gaps;
        }

        #endregion

        #region Additional Methods

        public string determineEligibilty()
        {
            string eligibility = "";

            return eligibility;
        }

        public List<string> getFundingOptions()
        {
            List<string> options = new List<string>();

            return options;
        }

        #endregion
    }
}
