using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using Qack2.Managers;

namespace Qack2.CompositeRegistries
{
    [Serializable]
    internal abstract class BaseCompositeRegistryNode : ICompositeRegistryNode
    {
        protected BaseCompositeRegistryNode()
        {
            subItems = new List<ICompositeRegistryNode>();
        }

        public string KeyPrefix { get; set; }

        public string KeyName => (string.IsNullOrWhiteSpace(KeyPrefix) ? "" : KeyPrefix + "_") + Name;

        public string Name { get; private set; }

        public string DisplayName { get; private set; }

        public string ExecutionPath { get; private set; }

        public string Command { get; private set; }

        public string IconPath { get; set; }

        public abstract bool IsLeafNode { get; }

        private List<ICompositeRegistryNode> subItems;

        public IEnumerable<ICompositeRegistryNode> SubItems => subItems;

        public void TryAddSubItem(ICompositeRegistryNode subItem)
        {
            if (!IsLeafNode && subItem != null)
            {
                var subItemNames = subItems.Select(c => c.Name);
                if (!subItemNames.Contains(subItem.Name))
                {
                    subItem.KeyPrefix = this.Name;
                    this.subItems.Add(subItem);
                }
            }
            else
            {
                MessageBox.Show("Can not add sub item.");
            }
        }

        public void TryAddSubItems(IEnumerable<ICompositeRegistryNode> subItems)
        {
            if (!IsLeafNode)
            {
                var addedSubItems = subItems.ToDictionary(c => c.Name, c => c);

                var existSubItemNames = this.subItems.Select(c => c.Name);
                var addedSubItemNames = addedSubItems.Keys.Except(existSubItemNames);

                var newSubItemsToAdd = addedSubItemNames.Select(c => addedSubItems[c]);

                if (newSubItemsToAdd.Any())
                {
                    foreach (var subItem in newSubItemsToAdd)
                    {
                        subItem.KeyPrefix = this.Name;
                        this.subItems.Add(subItem);
                    }
                }
            }
            else
            {
                MessageBox.Show("Can not add sub item.");
            }
        }

        //-----------

        internal abstract class Builder<TRegistryNode>: ICompositeRegistryNodeBuilder
            where TRegistryNode : BaseCompositeRegistryNode, new()
        {
            protected BaseCompositeRegistryNode registryNode;
            protected string RegistryPath => registryNode.ExecutionPath;
            protected Builder(string path)
            {
                var fileName = System.IO.Path.GetFileName(path);
                var directoryName = System.IO.Path.GetDirectoryName(path);

                this.registryNode = new TRegistryNode();
                registryNode.ExecutionPath = path;
                registryNode.Command = path;
                registryNode.KeyPrefix = directoryName;
                registryNode.Name = fileName;
                registryNode.DisplayName = fileName;
            }

            public ICompositeRegistryNodeBuilder ChangeDisplayName(string displayName)
            {
                registryNode.DisplayName = displayName;
                return this;
            }

            public ICompositeRegistryNodeBuilder ChangeCommand(string command)
            {
                registryNode.Command = command;
                return this;
            }

            public ICompositeRegistryNodeBuilder ChangeKey(string prefixKey)
            {
                registryNode.KeyPrefix = prefixKey;
                return this;
            }

            protected ICompositeRegistryNodeBuilder ChangeKeyName(string keyName)
            {
                registryNode.Name = keyName;
                return this;
            }

            public ICompositeRegistryNodeBuilder ChangeExecutionPath(string executionPath)
            {
                if (string.IsNullOrWhiteSpace(executionPath))
                    throw new Exception("Can not set empty execution path");

                registryNode.ExecutionPath = executionPath;
                return this;
            }

            public ICompositeRegistryNodeBuilder InitialSubItems(IEnumerable<ICompositeRegistryNode> subItems)
            {
                registryNode.subItems = new List<ICompositeRegistryNode>();
                registryNode.TryAddSubItems(subItems);
                return this;
            }

            public abstract void InitBuild();

            public ICompositeRegistryNode Build(bool checkIfExist = false)
            {
                InitBuild();
                bool isValid = ValidateRegistryNode(checkIfExist);

                if (!isValid)
                {
                    MessageBox.Show($"Invalid path [{RegistryPath}]");
                    return null;
                }
                return registryNode;
            }

            private bool ValidateRegistryNode(bool checkIfExist)
            {
                return !checkIfExist || (File.Exists(RegistryPath) || Directory.Exists(RegistryPath));
            }
        }
    }
}
