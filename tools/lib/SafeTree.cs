using System;
using System.IO;
using System.Collections.Generic;

public static class AcSafeTree
{
    private static string Long(string p)
    {
        if (p.Length >= 240 && !p.StartsWith(@"\\?\")) return @"\\?\" + p;
        return p;
    }

    private static bool IsReparse(FileAttributes a)
    {
        return (a & FileAttributes.ReparsePoint) != 0;
    }

    // Deletes a file/directory tree; reparse points are unlinked, never followed.
    public static void Delete(string path)
    {
        string p = Long(path);
        FileAttributes attr = File.GetAttributes(p);
        if (IsReparse(attr))
        {
            if ((attr & FileAttributes.Directory) != 0) Directory.Delete(p, false);
            else File.Delete(p);
            return;
        }
        if ((attr & FileAttributes.Directory) != 0)
        {
            foreach (string child in Directory.EnumerateFileSystemEntries(p)) Delete(child);
            Directory.Delete(p, false);
        }
        else
        {
            File.SetAttributes(p, FileAttributes.Normal);
            File.Delete(p);
        }
    }

    // Returns { files, dirs, bytes }; does not follow reparse points.
    public static long[] Stats(string path)
    {
        long files = 0, dirs = 0, bytes = 0;
        var stack = new Stack<string>();
        stack.Push(path);
        while (stack.Count > 0)
        {
            string p = Long(stack.Pop());
            FileAttributes attr = File.GetAttributes(p);
            bool isDir = (attr & FileAttributes.Directory) != 0;
            if (IsReparse(attr))
            {
                if (isDir) dirs++; else files++;
                continue;
            }
            if (isDir)
            {
                dirs++;
                foreach (string child in Directory.EnumerateFileSystemEntries(p)) stack.Push(child);
            }
            else
            {
                files++;
                try { bytes += new FileInfo(p).Length; } catch { }
            }
        }
        return new long[] { files, dirs, bytes };
    }
}
