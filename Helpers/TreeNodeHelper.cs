using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Qack2.Components;
using Qack2.CompositeRegistries;
using Qack2.Managers;

namespace Qack2.Helpers
{
    internal class TreeNodeHelper
    {
        //public IEnumerable<TreeNode> ReloadTreeNodes()
        //{
        //    var registries = CacheManager.LoadCompositeRegistries();
        //    InitialIconDict();
        //    this.treeNodes.Clear();
        //    var nodes = MakeTreeNode(registries)?.Where(c => c != null).ToArray();
        //    if (nodes != null && nodes.Any())
        //    {
        //        this.treeNodes.AddRange(nodes);
        //    }

        //}

        public static IEnumerable<TreeNode> MakeTreeNodes()
        {
            return MakeTreeNode();
        }
        private static IEnumerable<TreeNode> MakeTreeNode(IEnumerable<ICompositeRegistryNode> registries = null)
        {
            if (registries == null)
                registries = RegistriesManager.Instance.TryLoadCachedDirectories();

            var result = new List<TreeNode>();
            if (registries.Count() == 0 || registries.Any(c => c.GetType() == typeof(CompositeFileRegistry)))
                return null;

            foreach (var registry in registries)
            {
                var root = CreateTreeNode(registry);
                var children = MakeTreeNode(registry.SubItems);
                if (children != null)
                {
                    root.Nodes.AddRange(children.ToArray());
                }
                result.Add(root);
            }
            return result;
        }

        private static TreeNode CreateTreeNode(ICompositeRegistryNode registry)
        {
            var node = new TreeNode(registry.DisplayName);
            node.Tag = registry;
            return node;
        }

        private void lstDirectory_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var node = (TreeNode)sender;
            var registry = (ICompositeRegistryNode)node.Tag;
            if (registry != null)
            {
                var children = registry.SubItems;
            }
        }
    }
}

