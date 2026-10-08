using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{

        public class DegreeProgramme
        {
            private int degreeId;
            private string degreeName;
            private string faculty;
            private bool isActive;
            private List<ProgrammeReq> programmeReqs;
            private List<InterestMapping> interestMappings;

            public DegreeProgramme(int degreeId, string degreeName, string faculty)
            {
                this.degreeId = degreeId;
                this.degreeName = degreeName;
                this.faculty = faculty;
                this.isActive = true;
                programmeReqs = new List<ProgrammeReq>();
                interestMappings = new List<InterestMapping>();
            }

            public int DegreeId
            {
                get { return degreeId; }
                set { degreeId = value; }
            }

            public string DegreeName
            {
                get { return degreeName; }
                set { degreeName = value; }
            }

            public string Faculty
            {
                get { return faculty; }
                set { faculty = value; }
            }

            public bool IsActive
            {
                get { return isActive; }
                set { isActive = value; }
            }

        public List<ProgrammeReq> ProgrammeReqs
        {
            get { return programmeReqs; }
        }

        public List<InterestMapping> InterestMappings
        {
            get { return interestMappings; }
        }

        public void AddRequirement(ProgrammeReq req)
        {
            programmeReqs.Add(req);
        }

        public List<ProgrammeReq> GetRequirement()
        {
            return new List<ProgrammeReq>(programmeReqs);
        }

        public void AddInterestMapping(InterestMapping mapping)
        {
            interestMappings.Add(mapping);
        }

        public List<InterestMapping> GetInterestMapping()
        {
            return new List<InterestMapping>(interestMappings);
        }

       
    }
}