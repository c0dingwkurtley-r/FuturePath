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
    }

}
