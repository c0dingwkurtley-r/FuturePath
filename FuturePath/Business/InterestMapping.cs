using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    public class InterestMapping
    {
        private int degreeId;
        private string interestCatName;

        public InterestMapping(int degreeId, string interestCatName)
        {
            this.degreeId = degreeId;
            this.interestCatName = interestCatName;
        }

        public int DegreeId
        {
            get { return degreeId; }
            set { degreeId = value; }
        }

        public string InterestCatName
        {
            get { return interestCatName; }
            set { interestCatName = value; }
        }

        // checks if this mapping is for a certain category
        public bool IsForCategory(string category)
        {
            if (interestCatName == null || category == null)
            {
                return false;
            }
            return interestCatName.ToLower() == category.ToLower();
        }

        public override string ToString()
        {
            return "Degree " + degreeId + " - " + interestCatName;
        }
    }

}
