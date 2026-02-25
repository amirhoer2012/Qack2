using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static Qack2.CompositeRegistries.BaseCompositeRegistryNode;

namespace Qack2.CompositeRegistries
{
    internal interface ICompositeRegistryNodeBuilder
    {
        ICompositeRegistryNodeBuilder ChangeDisplayName(string displayName);
        ICompositeRegistryNodeBuilder ChangeCommand(string command);
        ICompositeRegistryNodeBuilder ChangeKey(string prefixKey);
        ICompositeRegistryNodeBuilder InitialSubItems(IEnumerable<ICompositeRegistryNode> subItems);
        ICompositeRegistryNode Build(bool checkIfExist = false);

    }
}
