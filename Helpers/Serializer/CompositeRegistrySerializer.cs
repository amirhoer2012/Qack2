using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

using Qack2.CompositeRegistries;
using Qack2.Managers.Serializer;

namespace Qack2.Managers
{
    internal class CompositeRegistrySerializer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="depthLevelType">it will serialize only until these type of children</param>
        /// <returns></returns>
        public static string Serialize(ICompositeRegistryNode node)
        {
            var sb = new StringBuilder();
            WriteNode(node, sb);
            return sb.ToString();
        }

        public static ICompositeRegistryNode Deserialize(string text)
        {
            var tree = SimpleJson.Parse(text);
            return ReadNode((Dictionary<string, object>)tree);
        }

        private static void WriteNode(ICompositeRegistryNode node, StringBuilder sb)
        {
            sb.Append('{');

            sb.Append("\"$type\":\"")
              .Append(node.GetType().FullName)
              .Append("\",");

            WriteProp(sb, nameof(node.KeyPrefix), node.KeyPrefix);
            WriteProp(sb, nameof(node.DisplayName), node.DisplayName);
            WriteProp(sb, nameof(node.ExecutionPath), node.ExecutionPath);
            WriteProp(sb, nameof(node.Command), node.Command);
            WriteProp(sb, nameof(node.IsLeafNode), node.IsLeafNode.ToString());

            sb.Append($"\"{nameof(node.SubItems)}\":[");

            bool first = true;

            foreach (var child in node.SubItems)
            {
                if (child.IsLeafNode)
                    break;
                if (!first) sb.Append(',');
                WriteNode(child, sb);
                first = false;
            }


            sb.Append("]}");
        }

        private static void WriteProp(StringBuilder sb, string name, string value)
        {
            sb.Append('"').Append(name).Append("\":");
            sb.Append(value == null
                ? "null"
                : $"\"{value.Replace("\"", "\\\"")}\"");
            sb.Append(',');
        }

        private static ICompositeRegistryNode ReadNode(Dictionary<string, object> data)
        {
            var typeName = (string)data["$type"];
            var type = Type.GetType(typeName, throwOnError: true);

            var subItems = new List<ICompositeRegistryNode>();

            ICompositeRegistryNode root;

            var keyPrefix = data[nameof(ICompositeRegistryNode.KeyPrefix)].ToString();
            var displayName = data[nameof(ICompositeRegistryNode.DisplayName)].ToString();
            var path = data[nameof(ICompositeRegistryNode.ExecutionPath)].ToString();
            var command = data[nameof(ICompositeRegistryNode.Command)].ToString();
            var isLeafNode = bool.Parse(data[nameof(ICompositeRegistryNode.IsLeafNode)].ToString());

            ICompositeRegistryNodeBuilder builder;
            if (isLeafNode)
                builder = CompositeFileRegistry.Builder.Instance(path);
            else
                builder = CompositeDirectoryRegistry.Builder.Instance(path);

            builder.ChangeDisplayName(displayName);
            builder.ChangeCommand(command);
            builder.ChangeKey(keyPrefix);
            root = builder.Build();

            foreach (var item in (List<object>)data["SubItems"])
                subItems.Add(ReadNode((Dictionary<string, object>)item));

            root.TryAddSubItems(subItems);

            return root;
        }
    }
}
