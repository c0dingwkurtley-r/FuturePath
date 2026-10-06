using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal class DegreeProgramme
    {
        public class DegreeProgramme
        {
            private int degreeId;
            private string degreeName;
            private string faculty;
            private bool isActive;
            private List<ProgrammeReq> programmeReq;
            private List<InterestMapping> interestMappings;

            public DegreeProgramme(int degreeId, string degreeName, string faculty)
            {
                this.degreeId = degreeId;
                this.degreeName = degreeName;
                this.faculty = faculty;
                this.isActive = true;
                programmeReq = new List<ProgrammeReq>();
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

            public List<ProgrammeReq> ProgrammeReq
            {
                get { return programmeReq; }
            }

            public List<InterestMapping> InterestMappings
            {
                get { return interestMappings; }
            }

            public void AddRequirement(ProgrammeReq req)
            {
                programmeReq.Add(req);
            }

            public void AddInterestMapping(InterestMapping mapping)
            {
                interestMappings.Add(mapping);
            }
         
        }
    }
}
