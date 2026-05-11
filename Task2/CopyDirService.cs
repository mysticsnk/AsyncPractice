using System.IO;

namespace Task2;

public static class CopyDirService
{
    public static async Task CopyDir(string source, string dest)
    {
        await Task.Run(async () =>
        {
            foreach (var file in Directory.GetFiles(source))
            {
                string fileName = new FileInfo(file).Name;
                await Task.Delay(1000);
                if (!File.Exists(Path.Join(dest, fileName)))
                {
                    File.Copy(Path.Join(source, fileName), Path.Join(dest, fileName));
                    File.Delete(Path.Join(source, fileName));
                }
            }
        });
    }
    
    public static async Task<string> CopyDirWithReport(string source, string dest)
    {
        return await Task.Run(async () =>
        {
            int transferCounter = 0;
            int copyCounter = 0;
            foreach (var file in Directory.GetFiles(source))
            {
                string fileName = new FileInfo(file).Name;
                await Task.Delay(1000);
                if (!File.Exists(Path.Join(dest, fileName)))
                {
                    File.Copy(Path.Join(source, fileName), Path.Join(dest, fileName));
                    File.Delete(Path.Join(source, fileName));
                    transferCounter++;
                }
                else
                {
                    copyCounter++;
                }
            }

            return $"Files transferred: {transferCounter}\n" +
                   $"Files that had copies: {copyCounter}";
        });
    }
}