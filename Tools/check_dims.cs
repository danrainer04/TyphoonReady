using System;
using System.IO;
using System.Text;

public static class CheckDims
{
    public static string Execute()
    {
        string root = Path.Combine(Directory.GetCurrentDirectory(),
            "LEBII_Dan_Rainer_23-10260_TyphoonReady");
        var sb = new StringBuilder();
        string[] weeks = { "Week_13", "Week_14", "Week_15" };
        foreach (var w in weeks)
        {
            string dir = Path.Combine(root, w, "Evidence");
            if (!Directory.Exists(dir)) { sb.AppendLine(w + ": missing"); continue; }
            var files = Directory.GetFiles(dir, "*.png");
            Array.Sort(files);
            foreach (var f in files)
            {
                var b = File.ReadAllBytes(f);
                int wd = 0, ht = 0;
                if (b.Length > 24 && b[12] == 'I' && b[13] == 'H' && b[14] == 'D' && b[15] == 'R')
                {
                    wd = (b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19];
                    ht = (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23];
                }
                sb.AppendLine(w + "/" + Path.GetFileName(f) + " = " + wd + "x" + ht + "  (" + b.Length + " bytes)");
            }
        }
        return sb.ToString();
    }
}
