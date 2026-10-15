using FuturePath.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace FuturePath.Business
{
    public class InformationHandler
    {

        #region variables
        private UserAccountDA userAccDA;
        private LearnerInterestResponseDA learnerInterestResponseDA;
        private LearnerResultDA learnerResultDA;
        private SubjectDA subjectDA;
        

        private Learner learner;

        //reference to current learner object


        #endregion

        #region constructor
        public InformationHandler()
        {
            userAccDA = new UserAccountDA();
            learnerInterestResponseDA = new LearnerInterestResponseDA();
            learnerResultDA = new LearnerResultDA();
            subjectDA = new SubjectDA();
        }

        #endregion


        #region methods

        public Dictionary<string, string> CapturePersonalDetails(string name, string surname, string email, int grade, string password,string passwordConfirm, string school, string province)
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

            } else if(!Regex.IsMatch(name, @"^[A-Za-z]+(-[A-Za-z]+)*$"))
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
                if(school.Length < 3)
                {
                    errors["School"] = "School name must be at least 3 characters long.";
                }
                else if (!Regex.IsMatch(school, @"^[A-Za-z' -]+$"))
                {
                    errors["School"] = "School name can only contain letters, apostrophes, and hyphens.";
                }
            }
            //invalid input - return errors and dont create learner
            if (errors.Count> 0)
            {
                return errors;
            }
            //optional - set to null for db
            school = string.IsNullOrWhiteSpace(school) ? null : school;
            province = string.IsNullOrWhiteSpace(province) ? null : province;

            //else input is valid - create learner and add to database
             learner = new Learner(name, surname, email, password, school, province, grade);
           bool success= userAccDA.addLearner(learner);

            if(!success)
            {
                errors["Database"] = "An error occurred while creating the account. Please try again.";
            }
            
            return errors;
        }

        public List <string> getSubjects()
        {
            return subjectDA.readSubjects(); //list not linkedlist
            
        }

        public List <string> getQuestions()
        {
            return learnerInterestResponseDA.getInterestQuestions();
        }


   
        public Dictionary<string, string> CaptureAcademicDetails(string[] subjects, int[] marks)
        {
            Dictionary<string, string> errors = new Dictionary<string, string>();

            for(int i=0; i<subjects.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(subjects[i])) {

                    errors["Subject" + i] = "Subject msut be selected";
                }
            }

            if (errors.Count > 0)
            {
                return errors;
            }

            bool success = learnerResultDA.SubmitAllLearnerResults(learner.Email, subjects, marks);

            if (!success)
            {
                errors["Database"] = "An error occurred while saving marks to the database.Please try again.";
            }
            else
            {
                //record in learner entity in memory
                for (int i = 0; i < subjects.Length; i++)
                {
                    learner.AddResult(new LearnerResult(subjects[i], marks[i]));
                }
            }
            return errors;
        }

        public Dictionary<string, string>


        //capture interest responses
        //capture preferred faculty and programme

        #endregion



    }
}
