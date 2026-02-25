using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Qack2.Managers;

namespace Qack2.CompositeRegistries
{
    internal class CompositeFileRegistry : BaseCompositeRegistryNode
    {
        public override bool IsLeafNode => true;

        internal class Builder : Builder<CompositeFileRegistry>
        {
            protected Builder(string path) : base(path)
            {
                registryNode.IconPath = IconManager.Instance.GetIconPath(registryNode.Name);
            }

            public static Builder Instance(string path)
            {
                return new Builder(path);
            }

            public override void InitBuild()
            {
            }
        }
    }
}
