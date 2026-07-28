using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AragonStudioAI.Providers.DeepSeek
{
    public partial class DeepSeekProvider : Component
    {
        public DeepSeekProvider()
        {
            InitializeComponent();
        }

        public DeepSeekProvider(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
    }
}
