using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FileHelperGUI
{
    public class FileManager
    {
        public async Task<List<string>> SearchByNameAsync(string root, string pattern, bool includeSubdirs = true, CancellationToken ct = default)
        {
            var result = new List<string>();
            await Task.Run(() =>
            {
                var opt = new EnumerationOptions { RecurseSubdirectories = includeSubdirs, IgnoreInaccessible = true };
                foreach (var file in Directory.EnumerateFiles(root, pattern, opt))
                    result.Add(file);
            });
            return result;
        }

        public async Task<List<string>> SearchByContentAsync(string root, string searchText, bool includeSubdirs = true, CancellationToken ct = default)
        {
            var found = new List<string>();
            await Task.Run(() =>
            {
                var opt = new EnumerationOptions { RecurseSubdirectories = includeSubdirs, IgnoreInaccessible = true };
                foreach (var file in Directory.EnumerateFiles(root, "*.*", opt))
                {
                    try
                    {
                        if (new FileInfo(file).Length < 5_000_000)
                        {
                            string text = File.ReadAllText(file);
                            if (text.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                                found.Add(file);
                        }
                    }
                    catch { }
                }
            });
            return found;
        }

        public async Task CopyAsync(string src, string dst)
        {
            await Task.Run(() =>
            {
                if (File.Exists(src))
                {
                    File.Copy(src, Path.Combine(dst, Path.GetFileName(src)), true);
                }
            });
        }

        public async Task MoveAsync(string src, string dst)
        {
            await Task.Run(() =>
            {
                if (File.Exists(src))
                {
                    File.Move(src, Path.Combine(dst, Path.GetFileName(src)), true);
                }
            });
        }

        public async Task DeleteAsync(string path, bool recursive)
        {
            await Task.Run(() =>
            {
                if (File.Exists(path)) File.Delete(path);
                else if (Directory.Exists(path)) Directory.Delete(path, recursive);
            });
        }

        public async Task ExportMetadataAsync(string root, string outJson)
        {
            var list = new List<object>();
            await Task.Run(() =>
            {
                foreach (var f in Directory.GetFiles(root, "*.*", SearchOption.AllDirectories))
                {
                    var fi = new FileInfo(f);
                    list.Add(new { fi.FullName, fi.Length, fi.CreationTime });
                }
            });
            var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(outJson, json);
        }

        public async Task CompressAsync(string source, string zip)
        {
            await Task.Run(() =>
            {
                using var z = ZipFile.Open(zip, ZipArchiveMode.Create);
                z.CreateEntryFromFile(source, Path.GetFileName(source));
            });
        }

        public async Task DecompressAsync(string zip, string dst)
        {
            await Task.Run(() => ZipFile.ExtractToDirectory(zip, dst, true));
        }
    }
}
