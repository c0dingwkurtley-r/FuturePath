using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    public class ProgrammeReq
    {
        private int degreeId;
        private string subjectName;
        private int mark;               // minimum mark needed

        public ProgrammeReq(int degreeId, string subjectName, int mark)
        {
            this.degreeId = degreeId;
            this.subjectName = subjectName;
            this.mark = mark;
        }

        public int DegreeId
        {
            get { return degreeId; }
            set { degreeId = value; }
        }

        public string SubjectName
        {
            get { return subjectName; }
            set { subjectName = value; }
        }

        public int Mark
        {
            get { return mark; }
            set
            {
                // marks must be between 0 and 100
                if (value >= 0 && value <= 100)
                {
                    mark = value;
                }
            }
        }

    }
    }
