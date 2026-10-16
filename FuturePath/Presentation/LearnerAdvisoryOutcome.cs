using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FuturePath.Presentation
{
    public partial class LearnerAdvisoryOutcome : Form
    {
        public LearnerAdvisoryOutcome()
        {
            InitializeComponent();
        }

        public LearnerAdvisoryOutcome(AdvisorySession session)
        {
            InitializeComponent();
        }
    }
}
