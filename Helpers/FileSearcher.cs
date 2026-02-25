using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qack2.Helpers
{
    public enum SearchType
    {
        File,
        Directory
    }

    internal class FileSearcher
    {
        public static List<string> FindInSubDirectories(string rootPath, string searchPattern, SearchType searchType, int maxDepth = 3, bool returnWithFirstDepthFound = false)
        {
            var results = new ConcurrentBag<string>();

            ParallelSearch(rootPath, searchPattern, searchType, 0, maxDepth, returnWithFirstDepthFound, results);

            return new List<string>(results);
        }

        private static void ParallelSearch(string directory, string searchPattern,
            SearchType searchType, int currentDepth, int maxDepth, bool returnWhenFound, ConcurrentBag<string> results)
        {
            if (currentDepth > maxDepth)
                return;

            try
            {
                string[] paths = null;

                if (searchType == SearchType.File)
                    paths = Directory.GetFiles(directory, searchPattern);
                else if (searchType == SearchType.Directory)
                    paths = Directory.GetDirectories(directory, searchPattern);

                if (paths != null && paths.Any())
                    foreach (string file in paths)
                        results.Add(file);

                if (returnWhenFound && results.Any())
                    return;

                if (currentDepth < maxDepth)
                {
                    string[] subDirectories = Directory.GetDirectories(directory);

                    Parallel.ForEach(subDirectories, subDir =>
                    {
                        ParallelSearch(subDir, searchPattern, searchType, currentDepth + 1, maxDepth, returnWhenFound, results);
                    });
                }
            }
            catch
            {
            }
        }
    }
}
