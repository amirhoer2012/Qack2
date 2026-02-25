using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Qack2.Helpers
{
    internal class CommandProcessorHelper
    {
        public static void OpenDirectoryOrFile(IEnumerable<string> requestedPaths)
        {
            foreach (var path in requestedPaths)
            {
                if (path != null)
                {
                    if (Directory.Exists(path) || File.Exists(path))
                    {
                        Process.Start(path);
                        continue;
                    }
                }
                MessageBox.Show($"Path not exists [{path}]");
            }
        }
    }
}
