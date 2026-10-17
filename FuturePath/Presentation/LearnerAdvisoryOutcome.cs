using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FuturePath.Presentation
{
    public partial class LearnerAdvisoryOutcome : Form
    {

        private AdvisoryHandler _handler;

        public LearnerAdvisoryOutcome()
        {
            InitializeComponent();
        }

        public LearnerAdvisoryOutcome(AdvisorySession session)
        {
            InitializeComponent();
            _handler = new AdvisoryHandler(session);
        }

        private void LearnerAdvisoryOutcome_Load(object sender, EventArgs e)
        {

        }
    }
}
