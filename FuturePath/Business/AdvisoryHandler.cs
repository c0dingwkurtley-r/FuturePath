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
            int subjectScore = calcSubjectScore();
            int markScore = calcMarkScore();
            int interestScore = calcInterestScore();
            int overall = subjectScore + markScore + interestScore;
            return overall;
        }

        private int calcSubjectScore()
        {
            List<string> gaps = calcSubjectGap();
            return 10 - gaps.Count;
        }

        private int calcMarkScore()
        {
            List<string> gaps = calcMarkGap();
            return 10 - gaps.Count;
        }

        private int calcInterestScore()
        {

            return 0;
        }

        private List<string> calcSubjectGap()
        {
            List<string> gaps = new List<string>();

            //get all learner subjects
            List<string> learnerSubjects = new List<string>();

            //get all required subjects for preferred degree
            List<string> requiredSubjects = new List<string>();

            foreach (string subject in requiredSubjects)
            {
                if (!learnerSubjects.Contains(subject))
                {
                    gaps.Add(subject);
                }
            }

            return gaps;
        }

        private List<string> calcMarkGap()
        {
            List<string> gaps = new List<string>();

            
            //get all learner marks
            List<LearnerResult> learnerMarks = new List<LearnerResult>();

            //get all required marks for preferred degree
            List<ProgrammeReq> requiredMarks = new List<ProgrammeReq>();

            //logic for finding mark gaps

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
