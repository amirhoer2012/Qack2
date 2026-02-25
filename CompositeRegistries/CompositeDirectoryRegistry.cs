using System.IO;

namespace Qack2.CompositeRegistries
{
    internal class CompositeDirectoryRegistry : BaseCompositeRegistryNode
    {
        public override bool IsLeafNode => false;

        internal class Builder : Builder<CompositeDirectoryRegistry>
        {
            private string registryKey => this.registryNode.KeyName;

            protected Builder(string path) : base(path)
            {
            }

            public static Builder Instance(string path)
            {
                return new Builder(path);
            }

            public override void InitBuild()
            {
                var directoryInfo = new DirectoryInfo(RegistryPath);
                var keyName = ExtractBranchName(directoryInfo);
                ChangeKeyName(keyName);
                ChangeDisplayName(keyName);
                ChangeExecutionPath(GetExecutionPath(directoryInfo));
            }

            public Builder AddSubItem(Builder subItemBuilder)
            {
                var builder = subItemBuilder.ChangeKey(registryKey);
                this.registryNode.TryAddSubItem(builder.Build());
                return this;
            }

            private string ExtractBranchName(DirectoryInfo directoryInfo)
            {
                var branchName = directoryInfo.Name;
                if (directoryInfo.Name.ToLower() == "bin" ||
                    directoryInfo.Name.ToLower() == "output" ||
                    File.Exists(directoryInfo.FullName))
                {
                    branchName = ExtractBranchName(directoryInfo.Parent);
                }

                return branchName.Replace("\\","");
            }

            private string GetExecutionPath(DirectoryInfo directoryInfo)
            {
                var executionPath = directoryInfo.FullName;

                var binPath = System.IO.Path.Combine(executionPath, "bin");
                if (Directory.Exists(binPath))
                    return binPath;

                var outputPath = System.IO.Path.Combine(executionPath, "output");
                if (Directory.Exists(outputPath))
                    return outputPath;
                return executionPath;
            }
        }
    }
}
