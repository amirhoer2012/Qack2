using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qack2.CompositeRegistries
{
    public interface ICompositeRegistryNode
    {
        string KeyPrefix { get; set; }

        string KeyName { get; }

        string Name { get; }

        string DisplayName { get; }

        string ExecutionPath { get; }

        string Command { get; }

        string IconPath { get; }

        bool IsLeafNode { get; }

        IEnumerable<ICompositeRegistryNode> SubItems { get; }

        void TryAddSubItem(ICompositeRegistryNode subItem);

        void TryAddSubItems(IEnumerable<ICompositeRegistryNode> subItems);

    }
}
