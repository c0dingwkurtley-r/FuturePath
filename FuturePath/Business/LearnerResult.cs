using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuturePath.Business
{
    internal class LearnerResult
    {
        private string _subject;
        private int _mark;

        #region Properties
        
        public string Subject
        {
            get { return _subject; }
            set { _subject = value; }
        }

        public int Mark
        {
            get { return _mark; }
            set { _mark = value; }
        }

        #endregion

        public LearnerResult(string subject, int mark)
        {
            _subject = subject;
            _mark = mark;
        }

        public override string ToString()
        {
            return $"Subject: {_subject}, Mark: { _mark}";
        }
    }
}
