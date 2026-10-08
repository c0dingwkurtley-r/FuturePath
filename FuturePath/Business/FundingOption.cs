using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    public class FundingOption
    {
        private int fundingId;
        private string fundingName;
        private string fundingType;
        private string eligibility;
        private string requiredDocuments;
        private DateTime closingDate;
        private string contactInfo;
        private bool activeStatus;
        private List<DegreeProgramme> linkedProgrammes;
        private List<string> linkedFaculties;

        public FundingOption(int fundingId, string fundingName, string fundingType,
                             string eligibility, string requiredDocuments,
                             DateTime closingDate, string contactInfo)
        {
            this.fundingId = fundingId;
            this.fundingName = fundingName;
            this.fundingType = fundingType;
            this.eligibility = eligibility;
            this.requiredDocuments = requiredDocuments;
            this.closingDate = closingDate;
            this.contactInfo = contactInfo;
            this.activeStatus = true;
            linkedProgrammes = new List<DegreeProgramme>();
            linkedFaculties = new List<string>();
        }

        public int FundingId
        {
            get { return fundingId; }
            set { fundingId = value; }
        }

        public string FundingName
        {
            get { return fundingName; }
            set { fundingName = value; }
        }

        public string FundingType
        {
            get { return fundingType; }
            set { fundingType = value; }
        }

        public string Eligibility
        {
            get { return eligibility; }
            set { eligibility = value; }
        }

        public string RequiredDocuments
        {
            get { return requiredDocuments; }
            set { requiredDocuments = value; }
        }

        public DateTime ClosingDate
        {
            get { return closingDate; }
            set { closingDate = value; }
        }

        public string ContactInfo
        {
            get { return contactInfo; }
            set { contactInfo = value; }
        }

        public bool ActiveStatus
        {
            get { return activeStatus; }
            set { activeStatus = value; }
        }

        public List<DegreeProgramme> LinkedProgrammes
        {
            get { return linkedProgrammes; }
            set { linkedProgrammes = value; }
        }

        public List<string> LinkedFaculties
        {
            get { return linkedFaculties; }
            set { linkedFaculties = value; }
        }

        public void AddLinkedFaculty(string faculty)
        {
            linkedFaculties.Add(faculty);
        }

        public void AddLinkedProgramme(DegreeProgramme degree)
        {
            linkedProgrammes.Add(degree);
        }
        //funding type
        public static bool IsValidType(string type)
        {
            return type == "Scholarship" || type == "Bursary" ;
        }

        public string GetClosingDateText()
        {
            return closingDate.ToString("dd/MM/yyyy");
        }

        // only show funding that is active and not closed yet
        public bool IsAvailable()
        {
            if (activeStatus == true && closingDate >= DateTime.Today)
            {
                return true;
            }
            return false;
        }

        // is this funding linked to the learner's faculty or degree?
        public bool IsLinkedTo(string faculty, string degreeName)
        {
            foreach (string f in linkedFaculties)
            {
                if (f.ToLower() == faculty.ToLower())
                {
                    return true;
                }
            }

            foreach (DegreeProgramme d in linkedProgrammes)
            {
                if (d.DegreeName.ToLower() == degreeName.ToLower())
                {
                    return true;
                }
            }
            return false;
        }

        // returns a string with ALL the details of the funding option
        public string GetDetails()
        {
            string details = "";

            details += "Funding name: " + fundingName + "\n";
            details += "Funding type: " + fundingType + "\n";

            details += "Linked faculties: ";
            if (linkedFaculties.Count == 0)
            {
                details += "None";
            }
            else
            {
                details += string.Join(", ", linkedFaculties);
            }
            details += "\n";

            details += "Linked degrees: ";
            if (linkedProgrammes.Count == 0)
            {
                details += "None";
            }
            else
            {
                for (int i = 0; i < linkedProgrammes.Count; i++)
                {
                    details += linkedProgrammes[i].DegreeName;
                    if (i < linkedProgrammes.Count - 1)
                    {
                        details += ", ";
                    }
                }
            }
            details += "\n";

            details += "Eligibility: " + eligibility + "\n";
            details += "Required documents: " + requiredDocuments + "\n";
            details += "Closing date: " + GetClosingDateText() + "\n";
            details += "Contact/Application info: " + contactInfo + "\n";

            if (activeStatus)
            {
                details += "Status: Active\n";
            }
            else
            {
                details += "Status: Inactive\n";
            }

            details += "Note: This is sample information and must be verified.";

            return details;
        }

        public override string ToString()
        {
            return GetDetails();
        }
    }
}
