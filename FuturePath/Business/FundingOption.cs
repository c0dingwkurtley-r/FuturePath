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

        public void AddLinkedProgramme(DegreeProgramme degree)
        {
            linkedProgrammes.Add(degree);
        }

        public string GetClosingDateText()
        {
            return closingDate.ToString("dd/MM/yyyy");
        }

       
        public bool IsAvailable()
        {
            if (activeStatus == true && closingDate >= DateTime.Today)
            {
                return true;
            }
            return false;
        }

        public string GetDetails()
        {
            string sLine;
            sLine = "Funding name: " + fundingName + "\n" +
                    "Funding type: " + fundingType + "\n" +
                    "Eligibility: " + eligibility + "\n" +
                    "Required documents: " + requiredDocuments + "\n" +
                    "Closing date: " + GetClosingDateText() + "\n" +
                    "Contact: " + contactInfo + "\n" +
                    "Note: This is sample information and must be verified.";

            return sLine;
        }


        public override string ToString()
        {
            return GetDetails();
        }
    }
}
