using FuturePath.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FuturePath.Business
{
    public class InformationHandler
    {

        #region variables
        private UserAccountDA userAccDA;
        private LearnerInterestResponseDA learnerInterestResponseDA;
        private LearnerResultDA learnerResultDA;
        private SubjectDA subjectDA;

        private AdvisorySession session;
        private Learner learner;

        private AdvisorySessionDA advisoryDA;

        private FacultyDA facultyDA;

        private DegreeDA degreeDA;

        private InterestDA interestDA;

        #endregion

        #region properties
        public AdvisorySession Session
        {
            get { return session; }
        }

        public Learner Learner
        {
            get { return learner; }
        }

        #endregion

        #region constructor
        public InformationHandler()
        {
            userAccDA = new UserAccountDA();
            learnerInterestResponseDA = new LearnerInterestResponseDA();
            learnerResultDA = new LearnerResultDA();
            subjectDA = new SubjectDA();
            facultyDA = new FacultyDA();
            degreeDA = new DegreeDA();
            advisoryDA = new AdvisorySessionDA();
            interestDA = new InterestDA();
        }

        #endregion

        #region populate form methods
        public List<string> GetSubjects()
        {
            return subjectDA.ReadSubjects();

        }

        public List<string> GetQuestions()
        {
            return interestDA.ReadInterestQuestions();
        }

        public List<string> GetFaculties()
        {
            return facultyDA.readFaculties();
        }

        public List<string> GetDegrees(string faculty)
        {

            return degreeDA.GetDegrees(faculty);

        }

        #endregion



        #region info capture methods

        public Dictionary<string, string> CapturePersonalDetails(string name, string surname, string email, int grade, string password, string passwordConfirm, string school, string province)
        {
            // to return error strings for labels
            Dictionary<string, string> errors = new Dictionary<string, string>();

            //Input validation

            //First Name
            if (string.IsNullOrWhiteSpace(name))
            {
                errors["FirstName"] = "First name is required.";
            }
            else if (name.Length < 2)
            {
                errors["FirstName"] = "First name must be at least 2 characters long.";

            }
            else if (!Regex.IsMatch(name, @"^[A-Za-z]+(-[A-Za-z]+)*$"))
            {
                errors["FirstName"] = "First name can only contain letters or hyphens.";
            }

            //Surname
            if (string.IsNullOrWhiteSpace(surname))
            {
                errors["Surname"] = "Surname is required.";
            }
            else if (surname.Length < 2)
            {
                errors["Surname"] = "Surname must be at least 2 characters long.";
            }
            else if (!Regex.IsMatch(surname, @"^[A-Za-z]+(-[A-Za-z]+)*$"))
            {
                errors["Surname"] = "Surname can only contain letters or hyphens.";
            }

            //Email
            string[] validEmails = { "@gmail.com", "@icloud.com", "@outlook.com", "@yahoo.com", "@hotmail.com" };

            if (string.IsNullOrWhiteSpace(email))
            {
                errors["Email"] = "Email is required.";
            }

            else if (!validEmails.Any(email.EndsWith))
            {
                errors["Email"] = "Invalid email format.";
            }
            else if (userAccDA.findLearner(email))
            {
                errors["Email"] = "An account with this email already exists.";
            }

            //Grade
            if (grade != 11 && grade != 12)
            {
                errors["Grade"] = "Grade must be selected";
            }

            //Password
            if (string.IsNullOrWhiteSpace(password))
            {
                errors["Password"] = "Password is required.";
            }
            else if (password.Length < 8)
            {
                errors["Password"] = "Password must be at least 8 characters long.";
            }
            else if (!password.Any(char.IsUpper))
            {
                errors["Password"] = "Password must contain at least one uppercase letter.";
            }
            else if (!password.Any(char.IsDigit))
            {
                errors["Password"] = "Password must contain at least one number.";
            }
            else if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                errors["Password"] = "Password must contain at least one special character.";
            }

            //password confirmation
            if (string.IsNullOrWhiteSpace(passwordConfirm))
            {
                errors["PasswordConfirmation"] = "Please confirm your password.";
            }
            else if (!password.Equals(passwordConfirm))
            {
                errors["PasswordConfirmation"] = "Passwords do not match.";
            }

            //school- optional
            if (!string.IsNullOrWhiteSpace(school))
            {
                if (school.Length < 3)
                {
                    errors["School"] = "School name must be at least 3 characters long.";
                }
                else if (!Regex.IsMatch(school, @"^[A-Za-z' -]+$"))
                {
                    errors["School"] = "School name can only contain letters, apostrophes, and hyphens.";
                }
            }
            //invalid input - return errors and dont create learner
            if (errors.Count > 0)
            {
                return errors;
            }
            //optional - set to null for db
            school = string.IsNullOrWhiteSpace(school) ? null : school;
            province = string.IsNullOrWhiteSpace(province) ? null : province;

            //else input is valid - create learner and add to database
            learner = new Learner(name, surname, email, password, school, province, grade);
            bool success = userAccDA.addLearner(learner);

            if (!success)
            {
                errors["Database"] = "An error occurred while creating the account. Please try again.";
            }

            return errors;
        }


        public Dictionary<string, string> CaptureAcademicDetails(string[] subjects, int[] marks)
        {
            Dictionary<string, string> errors = new Dictionary<string, string>();

            for (int i = 0; i < subjects.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(subjects[i]))
                {

                    errors[$"Subject {i + 1}"] = "Subject must be selected";

                }
            }

            if (errors.Count > 0)
            {
                return errors;
            }
            List<LearnerResult> learnerRes = new List<LearnerResult>();

            for (int i = 0; i < subjects.Length; i++)
            {
                learnerRes.Add(new LearnerResult(subjects[i], marks[i]));
            }

            bool success = learnerResultDA.SubmitLearnerResult(learner.Email, learnerRes);

            if (!success)
            {
                errors["Database"] = "An error occurred while saving marks to the database.Please try again.";
            }
            else
            {
                foreach (LearnerResult lr in learnerRes)
                {
                    learner.AddResult(lr);
                }
            }

                    return errors;
                }
        

        public Dictionary<string, string> CaptureInterestResponses(List<string> questions, int[] responses)
        {

            Dictionary<string, string> errors = new Dictionary<string, string>();

            for (int i = 0; i < responses.Length; i++)
            {
                if (responses[i] != 0 && responses[i] != 1 && responses[i] != -1)
                {
                    errors[$"Q{i + 1}"] = "An answer must be selected";
                }
            }

            if (errors.Count > 0)
            {
                return errors;
            }
            List<LearnerInterestResponse> learnerInterests = new List<LearnerInterestResponse>();

            for (int i = 0; i < responses.Length; i++)
            {
                learnerInterests.Add(new LearnerInterestResponse(interestDA.GetQuestionNumber(questions[i]), responses[i]));
            }

            bool success = learnerInterestResponseDA.SubmitInterestResponse(learner.Email, learnerInterests);

            if (!success)
            {
                errors["Database"] = "An error occurred while saving your responses. Please try again.";
            }
            else
            {
                foreach (LearnerInterestResponse lr in learnerInterests)
                {
                    learner.AddInterestResponse(lr);
                }

            }
            return errors;
        }


        public Dictionary<string, string> CapturePreferredProgramme(string preferedFaculty, string preferedDegree)
        {
            Dictionary<string, string> errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(preferedFaculty) || preferedFaculty.Equals("Select faculty..."))
            {
                errors["Faculty"] = "Faculty choice is required.";

            }

            if (string.IsNullOrWhiteSpace(preferedDegree) || preferedDegree.Equals("Select degree..."))
            {
                errors["Degree"] = "Degree choice is required.";

            }


            if (errors.Count > 0)
            {

                return errors;
            }

            if (preferedFaculty.Equals("All"))
            {
                preferedFaculty = null;
            }
            session = new AdvisorySession();
            session.Email = learner.Email;
            session.PreferredProgramme = preferedDegree;
            session.PreferredFaculty = preferedFaculty;

            advisoryDA.SaveSession(learner.Email, preferedDegree, preferedFaculty);
            return errors;

        }

        #endregion



    }
}
