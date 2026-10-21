using FuturePath.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FuturePath.Business
{
    public class AdvisoryHandler
    {
        #region Variables
        private AdvisorySessionDA advisorySessionDA;
        private ProgrammeReqDA programmeReqDA;
        private LearnerResultDA learnerResultDA;
        private LearnerInterestResponseDA learnerInterestResponseDA;
        private DegreeDA degreeDA;
        private FundingDA fundingDA;
        public AdvisorySession _advisorySession;
        private string _email;
        private Learner _learner;
        private List<LearnerResult> _learnerResults;
        private List<InterestMapping> _interestMappings;
        private List<LearnerInterestResponse> _learnerInterestResponses;
        private List<InterestQuestion> _interestQuestions;
        private List<ProgrammeReq> _programmeReqs;
        #endregion

        #region Constructor
        public AdvisoryHandler(AdvisorySession advisorySession)
        {
            _advisorySession = advisorySession;
            advisorySessionDA = new AdvisorySessionDA();
            programmeReqDA = new ProgrammeReqDA();
            learnerResultDA = new LearnerResultDA();
            learnerInterestResponseDA = new LearnerInterestResponseDA();
            degreeDA = new DegreeDA();
            fundingDA = new FundingDA();
            _email = advisorySession.Email;
            _learner = _advisorySession.GetLearner;

            _learnerResults = learnerResultDA.GetAllResults(_email);
            _learnerInterestResponses = learnerInterestResponseDA.GetLearnerInterestResponse(_email);
            _interestQuestions = learnerInterestResponseDA.GetInterestQuestions();
            _interestMappings = degreeDA.GetInterestMaps(advisorySession.PreferredProgramme); 
            _programmeReqs = degreeDA.GetProgrammeReqs(advisorySession.PreferredProgramme);         
        }
        #endregion

        #region Output Methods
        public string generateAdvisoryOutcome()
        {
            StringBuilder outcome = new StringBuilder();
            outcome.AppendLine(_learner.Name + " | Grade: " + _learner.Grade);
            outcome.AppendLine("Selected faculty: " + _advisorySession.PreferredFaculty);
            outcome.AppendLine("Selected degree: " + _advisorySession.PreferredProgramme);

            if (!determineEligibilty()) //not eligible, missing subjects
            {
                outcome.AppendLine("You are not currently eligible");
                outcome.AppendLine();
                outcome.AppendLine("Explanation");
                outcome.AppendLine("===================================");
                outcome.AppendLine("Missing subject(s): ");

                List<string> missingSubs = calcSubjectGap();
                foreach (string missing in missingSubs)
                {
                    outcome.AppendLine(missing);
                }
                outcome.AppendLine("===================================");

                outcome.AppendLine();
                outcome.AppendLine("You should seriously consider one of the alternative degrees.");
                return outcome.ToString();
            }

            //if they are eigible
            List<string> markGaps = calcMarkGap();

            if (markGaps.Count > 0)
            {
                outcome.AppendLine("You are a possible match for this degree");
                outcome.AppendLine();
                outcome.AppendLine("Explanation below");
                outcome.AppendLine("===================================");
                outcome.AppendLine("You should improve your marks in the following subject(s):");

                foreach (string mark in markGaps)
                {
                    outcome.AppendLine(" +   " + mark);
                }
                outcome.AppendLine("===================================");

                outcome.AppendLine();
                outcome.AppendLine("You could also consider one of the alternative degrees.");
                return outcome.ToString();
            }

            //if all criteria are met
            outcome.AppendLine("You are a strong match for this degree!");
            outcome.AppendLine("You are a " + (calcOverallScore() * 100) + "% match with this degree.");
            outcome.AppendLine("===================================");
            outcome.AppendLine();
            outcome.AppendLine("Additionally, some alternative degrees that you may be interested in are given.");

            DateTime generatedDate = DateTime.Now;

            _advisorySession.SessionDate = generatedDate;
            _advisorySession.AdvisoryOutcome = outcome.ToString();

            _advisorySession.AdvisoryOutcome = outcome.ToString();
            return _advisorySession.AdvisoryOutcome;
        }

        public string generateAdvisorySummary()
        {
            StringBuilder summary = new StringBuilder();
            summary.Append(_advisorySession.AdvisoryOutcome);
            summary.AppendLine("----------------------------------------------------------------------");
            summary.Append(generateAlternatives());

            if (_advisorySession.ShowFunding)
            {
                summary.AppendLine("----------------------------------------------------------------------");
                summary.AppendLine(_advisorySession.FundingInfo);
            }

            return summary.ToString();
        }

        public string generateAlternatives()
        {
            List<string> alternatives = new List<string>();

            List<string> learnerInterests = getLearnerInterestCats();

            foreach (string interest in learnerInterests)
            {
                List<int> degreeIDS = degreeDA.GetInterestDegrees(interest);
                List<int> uniqueDegreeIDS = degreeIDS.Distinct().ToList();

                foreach (int ID in uniqueDegreeIDS)
                {
                    alternatives.Add(degreeDA.GetDegreeName(ID));
                }
            }

            List<string> uniqueAlts = alternatives.Distinct().ToList();

            StringBuilder output = new StringBuilder();
            output.AppendLine("Alternative Degrees: ");
            output.AppendLine();

            foreach (string alt in uniqueAlts)
            {
                output.AppendLine(alt);
            }

            return output.ToString();
        }

        #endregion

        #region Calculation Methods

        private double calcOverallScore()
        {
            double subjectScore = calcSubjectScore();
            double markScore = calcMarkScore();
            double interestScore = calcInterestScore();

            //use weighted average for overall matching score

            //get original counts of each component
            double overall = subjectScore * _programmeReqs.Count
                + markScore * _programmeReqs.Count 
                + interestScore * _interestMappings.Count;

            //total required subjects, mark reqs and interest mappings
            int normConstant = _programmeReqs.Count * 2 + _interestMappings.Count;

            if (normConstant == 0) { return 0; }

            overall = overall / normConstant;

            return overall;
        }

        private double calcSubjectScore()
        {
            List<string> gaps = calcSubjectGap();

            int accepted = _programmeReqs.Count - gaps.Count;
            double score = accepted / (_programmeReqs.Count * 1.0);

            return score;
        }

        private double calcMarkScore()
        {
            List<string> gaps = calcMarkGap();

            //matching / required total
            int accepted = _programmeReqs.Count - gaps.Count;
            double score = accepted / (_programmeReqs.Count * 1.0);

            return score;
        }

        private double calcInterestScore()
        {
            if (_interestMappings.Count == 0) { return 0; }

            List<string> gaps = calcInterestGap();

            //matching / required total
            int accepted = _interestMappings.Count - gaps.Count;
            double score = accepted / (_interestMappings.Count * 1.0);

            return score;
        }
        #endregion

        #region Helper Methods
        private List<string> calcSubjectGap()
        {
            List<string> gaps = new List<string>();

            foreach (ProgrammeReq p in _programmeReqs)
            {
                bool match = false;
                int i = 0;
                while ((!match) && i < _learnerResults.Count)
                {
                    if (_learnerResults[i].Subject == p.SubjectName)
                    {
                        match = true;
                    }
                    i++;
                }

                if (!match)
                {
                    gaps.Add(p.SubjectName);
                }
            }

            return gaps;
        }

        private List<string> calcMarkGap()
        {
            List<string> gaps = new List<string>();

            foreach (ProgrammeReq p in _programmeReqs)
            {
                bool accept = false;
                bool found = false;
                int i = 0;
                while ((!found) && i < _learnerResults.Count)
                {
                    if (_learnerResults[i].Subject == p.SubjectName)
                    {
                        accept = _learnerResults[i].Mark >= p.Mark;
                        found = true;
                    }
                    i++;
                }

                if ((!found) || (!accept))
                {
                    gaps.Add(p.SubjectName);
                }
            }

            return gaps;
        }

        private List<string> getLearnerInterestCats()
        {
            List<string> interests = new List<string>();

            foreach (InterestQuestion q in _interestQuestions)
            {
                int i = 0;
                bool found = false;
                bool add = false;

                while ((!found) && i < _learnerInterestResponses.Count)
                {
                    if (_learnerInterestResponses[i].QuestionNum == q.QuestionNum)
                    {
                        found = true;
                        add = (_learnerInterestResponses[i].Response == 1);

                        //if learner said true to this question, they have this interest so add to interests
                        if (add)
                        {
                            interests.Add(q.Interest);
                        }
                    }
                    i++;
                }
            }

            return interests;
        }

        private List<string> calcInterestGap()
        {
            List<string> gaps = new List<string>();

            List<string> learnerInterests = getLearnerInterestCats();

            foreach (InterestMapping m in _interestMappings)
            {
                bool match = false;
                int i = 0;
                while ((!match) && i < learnerInterests.Count)
                {
                    if (learnerInterests[i] == m.InterestCatName)
                    {
                        match = true;
                    }
                    i++;
                }

                if (!match)
                {
                    gaps.Add(m.InterestCatName);
                }
            }

            return gaps;
        }

        #endregion

        #region Additional Methods

        public bool determineEligibilty()
        {
            //if any gaps, not eligible, else is eligible
            List<string> missingSubjects = calcSubjectGap();

            return (missingSubjects.Count == 0);
        }

        public List<string> getFundingOptions()
        {
            List<string> options = new List<string>();

            List<FundingOption> fundingOps = fundingDA.ReadFundingOption(_advisorySession.PreferredFaculty, degreeDA.GetDegreeID(_advisorySession.PreferredProgramme));

            foreach (FundingOption f in fundingOps)
            {
                options.Add(f.ToString());
            }
            return options;
        }

        public void SaveRecResult()
        {
            advisorySessionDA.SaveRecResult(_email, generateAlternatives());
        }

        public void SaveSession()
        {
            advisorySessionDA.SaveSession(_advisorySession);
        }

        #endregion
    }
}
