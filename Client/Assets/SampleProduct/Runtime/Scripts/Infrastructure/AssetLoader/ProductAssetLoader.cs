using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using LighthouseExtends.Font;
using LighthouseExtends.TextTable;
using UnityEngine;
using UnityEngine.Networking;
using VContainer;

namespace SampleProduct.Infrastructure.AssetLoader
{
    public sealed class ProductAssetLoader : ITextTableLoader
    {
        const string TsvSubFolder = "TextTables";

        // The names of all tables: a folder in StreamingAssets cannot be listed on Android and WebGL. Add the name of every new table to it.
        const string DomainListFileName = "TextTableDomains.txt";

        readonly IFontService fontService;

        [Inject]
        public ProductAssetLoader(IFontService fontService)
        {
            this.fontService = fontService;
        }

        async UniTask<IReadOnlyDictionary<string, string>> ITextTableLoader.LoadAsync(string languageCode, CancellationToken cancellationToken)
        {
            var result = new Dictionary<string, string>();
            var domainList = await ReadFile(DomainListFileName, cancellationToken);
            var fileNames = (domainList ?? string.Empty)
                .Split('\n')
                .Select(line => line.Trim())
                .Where(domain => domain.Length != 0)
                .Select(domain => $"{domain}.{languageCode}.tsv")
                .ToArray();
            var contents = await UniTask.WhenAll(fileNames.Select(fileName => ReadFile(fileName, cancellationToken)));

            for (var i = 0; i < fileNames.Length; i++)
            {
                if (contents[i] == null)
                {
                    continue;
                }

                try
                {
                    ParseTsv(contents[i], fileNames[i], languageCode, result);
                }
                catch (Exception e)
                {
                    Debug.LogError($"[TextTable] Failed to parse TSV file: '{fileNames[i]}'\n{e}");
                }
            }

            if (result.Count == 0)
            {
                Debug.LogWarning($"[TextTable] No entries loaded for language '{languageCode}'.");
            }

            PrewarmFontAtlas(languageCode, result);
            return result;
        }

        void PrewarmFontAtlas(string languageCode, IReadOnlyDictionary<string, string> table)
        {
            var fontAsset = fontService.GetFont(languageCode);
            if (fontAsset == null)
            {
                return;
            }

            var uniqueChars = new System.Text.StringBuilder();
            var seen = new HashSet<char>();
            foreach (var value in table.Values)
            {
                foreach (var c in value)
                {
                    if (seen.Add(c))
                    {
                        uniqueChars.Append(c);
                    }
                }
            }

            fontAsset.TryAddCharacters(uniqueChars.ToString());
        }

        // Logs an error and returns null when the file cannot be read.
        static async UniTask<string> ReadFile(string fileName, CancellationToken cancellationToken)
        {
            var path = $"{Application.streamingAssetsPath}/{TsvSubFolder}/{fileName}";
            try
            {
                // On Android and WebGL the path is a URL, which only UnityWebRequest can read.
                if (!path.Contains("://"))
                {
                    return File.ReadAllText(path);
                }

                using var request = UnityWebRequest.Get(path);
                await request.SendWebRequest().ToUniTask(cancellationToken: cancellationToken);
                return request.downloadHandler.text;
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                Debug.LogError($"[TextTable] Failed to load '{path}'\n{e}");
                return null;
            }
        }

        static void ParseTsv(string content, string assetName, string languageCode, Dictionary<string, string> table)
        {
            var lines = content.Split('\n');
            var isHeader = true;

            foreach (var line in lines)
            {
                if (isHeader)
                {
                    isHeader = false;
                    continue;
                }

                var trimmed = line.TrimEnd('\r');
                if (string.IsNullOrEmpty(trimmed))
                {
                    continue;
                }

                var tabIndex = trimmed.IndexOf('\t');
                if (tabIndex < 0)
                {
                    continue;
                }

                var key = trimmed.Substring(0, tabIndex).Trim('\0', '\uFEFF');
                var text = trimmed.Substring(tabIndex + 1).Trim('\0', '\uFEFF');

                if (table.ContainsKey(key))
                {
#if DEBUG
                    throw new InvalidOperationException(
                        $"[TextTable] Duplicate key '{key}' found in '{assetName}' (language: {languageCode}).");
#else
                    table[key] = text;
#endif
                }
                else
                {
                    table[key] = text;
                }
            }
        }
    }
}
