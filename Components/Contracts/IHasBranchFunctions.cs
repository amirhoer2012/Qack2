using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Qack2.Components.Delegates;
using Qack2.CompositeRegistries;

namespace Qack2.Components.Contracts
{
    internal interface IHasBranchFunctions
    {
        void SetActiveBranch(ICompositeRegistryNode compositeRegistryNode);
    }
}
