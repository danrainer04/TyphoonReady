using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

// Minimal markdown-to-PDF writer for the Typhoon Ready submissions.
// Usage: PdfGen.exe <input.md> <output.pdf> "<header label>"
static class PdfGen
{
    const double PageW = 595;
    const double PageH = 842;
    const double Margin = 50;
    const double BodySize = 10.5;
    const double Leading = 14.0;
    const double FooterRuleY = 46;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly int[] Helv = BuildHelveticaWidths();

    // ------------------------------------------------------------------
    // Font metrics
    // ------------------------------------------------------------------

    static int[] BuildHelveticaWidths()
    {
        int[] w = new int[128];
        for (int i = 0; i < 128; i++) w[i] = 556;
        w[' '] = 278; w['!'] = 278; w['"'] = 355; w['#'] = 556; w['$'] = 556; w['%'] = 889;
        w['&'] = 667; w['\''] = 191; w['('] = 333; w[')'] = 333; w['*'] = 389; w['+'] = 584;
        w[','] = 278; w['-'] = 333; w['.'] = 278; w['/'] = 278;
        for (char c = '0'; c <= '9'; c++) w[c] = 556;
        w[':'] = 278; w[';'] = 278; w['<'] = 584; w['='] = 584; w['>'] = 584; w['?'] = 556;
        w['@'] = 1015; w['A'] = 667; w['B'] = 667; w['C'] = 722; w['D'] = 722; w['E'] = 667;
        w['F'] = 611; w['G'] = 778; w['H'] = 722; w['I'] = 278; w['J'] = 500; w['K'] = 667;
        w['L'] = 556; w['M'] = 833; w['N'] = 722; w['O'] = 778; w['P'] = 667; w['Q'] = 778;
        w['R'] = 722; w['S'] = 667; w['T'] = 611; w['U'] = 722; w['V'] = 667; w['W'] = 944;
        w['X'] = 667; w['Y'] = 667; w['Z'] = 611;
        w['['] = 278; w['\\'] = 278; w[']'] = 278; w['^'] = 469; w['_'] = 556; w['`'] = 333;
        w['a'] = 556; w['b'] = 556; w['c'] = 500; w['d'] = 556; w['e'] = 556; w['f'] = 278;
        w['g'] = 556; w['h'] = 556; w['i'] = 222; w['j'] = 222; w['k'] = 500; w['l'] = 222;
        w['m'] = 833; w['n'] = 556; w['o'] = 556; w['p'] = 556; w['q'] = 556; w['r'] = 333;
        w['s'] = 500; w['t'] = 278; w['u'] = 556; w['v'] = 500; w['w'] = 722; w['x'] = 500;
        w['y'] = 500; w['z'] = 500; w['{'] = 334; w['|'] = 260; w['}'] = 334; w['~'] = 584;
        return w;
    }

    static double TextWidth(string s, double size, bool bold)
    {
        double total = 0;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            int v = c < 128 ? Helv[c] : 556;
            total += v;
        }
        double w = total / 1000.0 * size;
        return bold ? w * 1.06 : w;
    }

    static double CourierWidth(string s, double size)
    {
        return s.Length * 0.6 * size;
    }

    // ------------------------------------------------------------------
    // Blocks
    // ------------------------------------------------------------------

    abstract class Block { }
    class Heading : Block { public string Text; }
    class Sub : Block { public string Text; }
    class Para : Block { public string Text; }
    class Item : Block { public string Text; public int Indent; public string Marker; }
    class Quote : Block { public string Text; }
    class Table : Block { public List<string[]> Rows = new List<string[]>(); }
    class Code : Block { public List<string> Lines = new List<string>(); }
    class Figure : Block { public string Path; public string Caption; }
    class Break : Block { }
    class ContentsMarker : Block { }

    class Img
    {
        public int W;
        public int H;
        public byte[] Data;
        public string Path;
        public bool Jpeg;
    }

    class Page
    {
        public StringBuilder Ops = new StringBuilder();
    }

    // ------------------------------------------------------------------
    // Markdown parse
    // ------------------------------------------------------------------

    static string StripInline(string s)
    {
        s = s.Replace("**", "");
        s = s.Replace("`", "");
        s = s.Replace("__", "");
        return s;
    }

    static List<Block> Parse(string[] lines, out string title, out List<string[]> coverMeta)
    {
        var blocks = new List<Block>();
        title = "";
        coverMeta = new List<string[]>();

        bool inCode = false;
        Code code = null;
        StringBuilder para = null;
        Table table = null;
        bool bodyStarted = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string raw = lines[i];
            string line = raw.TrimEnd();

            if (inCode)
            {
                if (line.StartsWith("```"))
                {
                    if (code != null) blocks.Add(code);
                    code = null;
                    inCode = false;
                }
                else if (code != null) code.Lines.Add(raw);
                continue;
            }

            if (line.StartsWith("```"))
            {
                FlushPara(blocks, ref para);
                code = new Code();
                inCode = true;
                continue;
            }

            if (line.Trim().Length == 0)
            {
                FlushPara(blocks, ref para);
                if (table != null) { blocks.Add(table); table = null; }
                continue;
            }

            if (line.StartsWith("|"))
            {
                FlushPara(blocks, ref para);
                string[] cells = SplitRow(line);
                for (int ci = 0; ci < cells.Length; ci++) cells[ci] = StripInline(cells[ci]);
                bool separator = true;
                foreach (string c in cells)
                {
                    string t = c.Trim();
                    if (t.Length == 0) continue;
                    if (!Regex.IsMatch(t, @"^:?-{2,}:?$")) { separator = false; break; }
                }
                if (separator) continue;
                if (!bodyStarted)
                {
                    if (cells.Length >= 2 && (cells[0].Length > 0 || cells[1].Length > 0))
                        coverMeta.Add(new string[] { cells[0], cells[1] });
                    continue;
                }
                if (table == null) table = new Table();
                table.Rows.Add(cells);
                continue;
            }
            if (table != null) { blocks.Add(table); table = null; }

            if (line.StartsWith("# ") && title.Length == 0)
            {
                title = StripInline(line.Substring(2).Trim());
                continue;
            }

            if (!bodyStarted)
            {
                // Everything before the first ## is cover material: the title line
                // and the metadata table are picked up above, the rest is ignored.
                // A horizontal rule also ends the cover, so a document with no
                // sections at all still gets its body rendered.
                if (line.StartsWith("---") && line.Trim().Length <= 3) { bodyStarted = true; continue; }
                if (!line.StartsWith("## ")) continue;
                bodyStarted = true;
            }

            bodyStarted = true;

            if (line.StartsWith("######")) continue;

            if (line.StartsWith("### "))
            {
                FlushPara(blocks, ref para);
                blocks.Add(new Sub { Text = StripInline(line.Substring(4).Trim()) });
                continue;
            }
            if (line.StartsWith("## "))
            {
                FlushPara(blocks, ref para);
                blocks.Add(new Heading { Text = StripInline(line.Substring(3).Trim()) });
                continue;
            }
            if (line.StartsWith("---") && line.Trim().Length <= 3)
            {
                FlushPara(blocks, ref para);
                continue;
            }
            if (line.Trim() == "<!-- pagebreak -->")
            {
                FlushPara(blocks, ref para);
                blocks.Add(new Break());
                continue;
            }
            if (line.StartsWith("- "))
            {
                FlushPara(blocks, ref para);
                blocks.Add(new Item { Text = StripInline(line.Substring(2).Trim()), Indent = 0, Marker = "-" });
                continue;
            }
            Match num = Regex.Match(line, @"^(\d+)\.\s+(.*)$");
            if (num.Success)
            {
                FlushPara(blocks, ref para);
                blocks.Add(new Item { Text = StripInline(num.Groups[2].Value.Trim()), Indent = 0, Marker = num.Groups[1].Value + "." });
                continue;
            }
            if (line.StartsWith(">"))
            {
                FlushPara(blocks, ref para);
                string t = line.Substring(1).Trim();
                Quote q = blocks.Count > 0 ? blocks[blocks.Count - 1] as Quote : null;
                if (q != null) q.Text = q.Text + " " + StripInline(t);
                else blocks.Add(new Quote { Text = StripInline(t) });
                continue;
            }
            if (line.StartsWith("!["))
            {
                FlushPara(blocks, ref para);
                Match fig = Regex.Match(line, @"^!\[(.*?)\]\((.*?)\)");
                if (fig.Success)
                    blocks.Add(new Figure { Caption = StripInline(fig.Groups[1].Value.Trim()), Path = fig.Groups[2].Value.Trim() });
                continue;
            }

            if (para == null) para = new StringBuilder();
            if (para.Length > 0) para.Append(' ');
            para.Append(StripInline(line.Trim()));
        }

        if (code != null) blocks.Add(code);
        FlushPara(blocks, ref para);
        if (table != null) blocks.Add(table);
        return blocks;
    }

    static void FlushPara(List<Block> blocks, ref StringBuilder para)
    {
        if (para != null && para.Length > 0) blocks.Add(new Para { Text = para.ToString() });
        para = null;
    }

    static string[] SplitRow(string line)
    {
        string t = line.Trim();
        if (t.StartsWith("|")) t = t.Substring(1);
        if (t.EndsWith("|")) t = t.Substring(0, t.Length - 1);
        string[] parts = t.Split('|');
        for (int i = 0; i < parts.Length; i++) parts[i] = parts[i].Trim();
        return parts;
    }

    // ------------------------------------------------------------------
    // Document writer
    // ------------------------------------------------------------------

    class Doc
    {
        public List<Page> Pages = new List<Page>();
        public List<Img> Images = new List<Img>();
        public double Y;
        public string BaseDir;

        public Page Cur { get { return Pages[Pages.Count - 1]; } }

        public void NewPage()
        {
            Pages.Add(new Page());
            Y = Pages.Count == 1 ? Margin : Margin + 24;
        }

        public void Ensure(double h)
        {
            if (Y + h > PageH - FooterRuleY - 14) NewPage();
        }

        public void Op(string s)
        {
            Cur.Ops.Append(s);
            Cur.Ops.Append('\n');
        }
    }

    static string Esc(string s)
    {
        var sb = new StringBuilder();
        foreach (char c in s)
        {
            if (c == '(' || c == ')' || c == '\\') { sb.Append('\\'); sb.Append(c); }
            else if (c < 32) sb.Append(' ');
            else if (c > 126) sb.Append('?');
            else sb.Append(c);
        }
        return sb.ToString();
    }

    static string F(double v)
    {
        return v.ToString("0.###", Inv);
    }

    static double[] TableWidths(Table t, double avail, int cols)
    {
        double gap = 6;
        double cellSize = 9.2;
        double[] want = new double[cols];
        for (int c = 0; c < cols; c++)
        {
            double m = 0;
            for (int r = 0; r < t.Rows.Count; r++)
            {
                if (c >= t.Rows[r].Length) continue;
                m = Math.Max(m, TextWidth(t.Rows[r][c], cellSize, r == 0));
            }
            want[c] = m;
        }

        double usable = avail - gap * (cols - 1);
        double[] widths = new double[cols];
        if (cols == 2)
        {
            widths[0] = Math.Min(want[0] + 10, usable * 0.4);
            widths[1] = usable - widths[0];
        }
        else
        {
            double cap = usable * 0.5;
            double totalWant = 0;
            for (int c = 0; c < cols; c++)
            {
                want[c] = Math.Min(want[c], cap);
                totalWant += want[c];
            }
            if (totalWant <= usable)
            {
                double slack = (usable - totalWant) / cols;
                for (int c = 0; c < cols; c++) widths[c] = want[c] + slack;
            }
            else
            {
                for (int c = 0; c < cols; c++) widths[c] = want[c] / totalWant * usable;
            }
        }
        return widths;
    }

    // Height a table actually needs, measured exactly as LayoutBlock draws it, so a
    // heading above it is never left alone at the foot of a page.
    static double TableHeight(Table t, double avail)
    {
        int cols = 0;
        foreach (string[] r in t.Rows) cols = Math.Max(cols, r.Length);
        if (cols == 0) return 0;

        double[] widths = TableWidths(t, avail, cols);
        double cellSize = 9.2;
        double h = 26;
        for (int r = 0; r < t.Rows.Count; r++)
        {
            string[] row = t.Rows[r];
            int lines = 1;
            for (int c = 0; c < cols; c++)
            {
                string cell = c < row.Length ? row[c] : "";
                lines = Math.Max(lines, WrapCount(cell, cellSize, r == 0, widths[c]));
            }
            h += lines * cellSize * 1.3 + 4 + 2;
        }
        return h;
    }

    static void DrawText(Doc doc, string text, double size, bool bold, bool courier, double x, double width, string color)
    {
        if (text.Length == 0) return;
        string font = courier ? "/F3" : (bold ? "/F2" : "/F1");
        double y = PageH - doc.Y;

        if (courier)
        {
            doc.Op("BT " + font + " " + F(size) + " Tf " + color + " 1 0 0 1 " + F(x) + " " + F(y) + " Tm (" + Esc(text) + ") Tj ET");
            return;
        }

        // manual wrap
        List<string> words = ChunkWords(text, size, bold, width);
        var lineSb = new StringBuilder();
        double lineWidth = 0;

        foreach (string word in words)
        {
            double ww = TextWidth(word, size, bold) + (lineSb.Length > 0 ? TextWidth(" ", size, bold) : 0);
            if (lineWidth + ww > width && lineSb.Length > 0)
            {
                doc.Op("BT " + font + " " + F(size) + " Tf " + color + " 1 0 0 1 " + F(x) + " " + F(PageH - doc.Y) + " Tm (" + Esc(lineSb.ToString()) + ") Tj ET");
                doc.Y += size * 1.28;
                lineSb.Length = 0;
                lineWidth = 0;
                ww = TextWidth(word, size, bold);
            }
            if (lineSb.Length > 0) lineSb.Append(' ');
            lineSb.Append(word);
            lineWidth += ww;
        }

        if (lineSb.Length > 0)
        {
            doc.Op("BT " + font + " " + F(size) + " Tf " + color + " 1 0 0 1 " + F(x) + " " + F(PageH - doc.Y) + " Tm (" + Esc(lineSb.ToString()) + ") Tj ET");
            doc.Y += size * 1.28;
        }
    }

    static void Rule(Doc doc, double width, double gray, double thickness)
    {
        doc.Op(F(gray) + " G " + F(thickness) + " w " + F(Margin) + " " + F(PageH - doc.Y) + " m " + F(Margin + width) + " " + F(PageH - doc.Y) + " l S");
    }

    // ------------------------------------------------------------------
    // Layout
    // ------------------------------------------------------------------

    static int LayoutBlock(Doc doc, Block b, bool first, double keepNext = 0)
    {
        double avail = PageW - 2 * Margin;

        if (b is Break)
        {
            doc.NewPage();
            return -1;
        }

        if (b is Heading)
        {
            string text = ((Heading)b).Text;
            doc.Ensure(58 + keepNext);
            doc.Y += first ? 26 : 16;
            DrawText(doc, text, 15, true, false, Margin, avail, "0.09 g");
            doc.Y += 3;
            Rule(doc, avail, 0.72, 0.8);
            doc.Y += 12;
            return doc.Pages.Count - 1;
        }

        if (b is Sub)
        {
            string text = ((Sub)b).Text;
            doc.Ensure(34);
            doc.Y += 6;
            DrawText(doc, text, 11.5, true, false, Margin, avail, "0.15 g");
            doc.Y += 4;
            return -1;
        }

        if (b is Para)
        {
            string text = ((Para)b).Text;
            double h = Math.Ceiling(TextWidth(text, BodySize, false) / avail + 0.999) * BodySize * 1.28;
            doc.Ensure(Math.Min(h, 120));
            DrawText(doc, text, BodySize, false, false, Margin, avail, "0.12 g");
            doc.Y += 6;
            return -1;
        }

        if (b is Item)
        {
            Item it = (Item)b;
            doc.Ensure(30);
            double indent = 14;
            DrawText(doc, it.Marker, BodySize, false, false, Margin, 30, "0.25 g");
            DrawText(doc, it.Text, BodySize, false, false, Margin + indent, avail - indent, "0.12 g");
            doc.Y += 4;
            return -1;
        }

        if (b is Quote)
        {
            Quote q = (Quote)b;
            doc.Ensure(30);
            string saved = "0.45";
            doc.Op(saved + " G 2 w " + F(Margin + 2) + " " + F(PageH - doc.Y) + " m " + F(Margin + 2) + " " + F(PageH - doc.Y - 12) + " l S");
            DrawText(doc, q.Text, BodySize, false, false, Margin + 12, avail - 12, "0.4 g");
            doc.Y += 6;
            return -1;
        }

        if (b is Code)
        {
            Code c = (Code)b;
            double lineH = 11.5;
            doc.Ensure(c.Lines.Count * lineH + 16);
            doc.Y += 2;
            foreach (string l in c.Lines)
            {
                doc.Ensure(lineH + 4);
                DrawText(doc, l, 9, false, true, Margin + 8, avail - 8, "0.22 g");
                doc.Y += lineH - 3;
            }
            doc.Y += 10;
            return -1;
        }

        if (b is Figure)
        {
            Figure f = (Figure)b;
            string full = Path.IsPathRooted(f.Path) ? f.Path : Path.Combine(doc.BaseDir, f.Path.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(full)) return -1;

            Img img = LoadImage(full);
            int index = doc.Images.Count;
            doc.Images.Add(img);

            double maxW = avail;
            double maxH = 400;
            double scale = Math.Min(maxW / img.W, maxH / img.H);
            double w = img.W * scale;
            double h = img.H * scale;

            doc.Ensure(h + 40);
            double x = Margin + (avail - w) / 2;
            double yBottom = PageH - doc.Y - h;
            doc.Op("q " + F(w) + " 0 0 " + F(h) + " " + F(x) + " " + F(yBottom) + " cm /Im" + (index + 1) + " Do Q");
            doc.Y += h + 4;
            if (!string.IsNullOrEmpty(f.Caption))
            {
                DrawText(doc, f.Caption, 8.5, false, false, Margin, avail, "0.35 g");
                doc.Y += 2;
            }
            doc.Y += 10;
            return -1;
        }

        if (b is Table)
        {
            Table t = (Table)b;
            if (t.Rows.Count == 0) return -1;

            int cols = 0;
            foreach (string[] r in t.Rows) cols = Math.Max(cols, r.Length);

            double gap = 6;
            double cellSize = 9.2;
            double[] widths = TableWidths(t, avail, cols);

            // measure every row first, so a short table is never split across a page
            double[] rowHeights = new double[t.Rows.Count];
            double tableHeight = 26;
            for (int r = 0; r < t.Rows.Count; r++)
            {
                string[] row = t.Rows[r];
                int lines = 1;
                for (int c = 0; c < cols; c++)
                {
                    string cell = c < row.Length ? row[c] : "";
                    lines = Math.Max(lines, WrapCount(cell, cellSize, r == 0, widths[c]));
                }
                rowHeights[r] = lines * cellSize * 1.3 + 4;
                tableHeight += rowHeights[r] + 2;
            }
            if (tableHeight <= 330) doc.Ensure(tableHeight);

            doc.Y += 2;
            Rule(doc, avail, 0.55, 0.8);
            doc.Y += 6;

            for (int r = 0; r < t.Rows.Count; r++)
            {
                string[] row = t.Rows[r];
                double rowH = rowHeights[r];
                doc.Ensure(rowH + 8);

                double x = Margin;
                double topY = doc.Y;
                for (int c = 0; c < cols; c++)
                {
                    string cell = c < row.Length ? row[c] : "";
                    double savedY = doc.Y;
                    doc.Y = topY;
                    DrawText(doc, cell, cellSize, r == 0, false, x, widths[c], r == 0 ? "0.1 g" : "0.15 g");
                    doc.Y = savedY;
                    x += widths[c] + gap;
                }
                doc.Y = topY + rowH;

                Rule(doc, avail, r == 0 ? 0.55 : 0.85, r == 0 ? 0.8 : 0.4);
                doc.Y += 2;
            }
            doc.Y += 10;
            return -1;
        }

        return -1;
    }

    static List<string> ChunkWords(string text, double size, bool bold, double width)
    {
        var outp = new List<string>();
        foreach (string word in text.Split(' '))
        {
            if (word.Length == 0) continue;
            if (TextWidth(word, size, bold) <= width || width <= 0)
            {
                outp.Add(word);
                continue;
            }

            var sb = new StringBuilder();
            foreach (char c in word)
            {
                sb.Append(c);
                if (sb.Length > 1 && TextWidth(sb.ToString(), size, bold) > width)
                {
                    sb.Length--;
                    outp.Add(sb.ToString());
                    sb.Length = 0;
                    sb.Append(c);
                }
            }
            if (sb.Length > 0) outp.Add(sb.ToString());
        }
        return outp;
    }

    static int WrapCount(string text, double size, bool bold, double width)
    {
        if (text.Length == 0) return 1;
        List<string> words = ChunkWords(text, size, bold, width);
        int lines = 1;
        double lineWidth = 0;
        foreach (string word in words)
        {
            double ww = TextWidth(word, size, bold);
            double extra = lineWidth > 0 ? TextWidth(" ", size, bold) : 0;
            if (lineWidth + extra + ww > width && lineWidth > 0)
            {
                lines++;
                lineWidth = ww;
            }
            else lineWidth += extra + ww;
        }
        return lines;
    }

    // ------------------------------------------------------------------
    // Images
    // ------------------------------------------------------------------

    static Img LoadImage(string path)
    {
        using (Bitmap src = new Bitmap(path))
        {
            int w = src.Width;
            int h = src.Height;
            const int maxW = 760;
            if (w > maxW)
            {
                h = (int)Math.Round(h * (double)maxW / w);
                w = maxW;
            }

            using (Bitmap flat = new Bitmap(w, h, PixelFormat.Format24bppRgb))
            {
                using (Graphics g = Graphics.FromImage(flat))
                {
                    g.Clear(Color.White);
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(src, 0, 0, w, h);
                }

                var rgb = new byte[w * h * 3];
                BitmapData data = flat.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                try
                {
                    for (int y = 0; y < h; y++)
                    {
                        IntPtr row = new IntPtr(data.Scan0.ToInt64() + (long)y * data.Stride);
                        Marshal.Copy(row, rgb, y * w * 3, w * 3);
                    }
                }
                finally { flat.UnlockBits(data); }

                for (int i = 0; i < rgb.Length; i += 3)
                {
                    byte b = rgb[i];
                    rgb[i] = rgb[i + 2];
                    rgb[i + 2] = b;
                }

                var jpeg = CompressJpeg(flat, rgb);
                return new Img { W = w, H = h, Data = jpeg, Path = path, Jpeg = true };
            }
        }
    }

    static byte[] CompressJpeg(Bitmap bmp, byte[] rgb)
    {
        using (var ms = new MemoryStream())
        {
            ImageCodecInfo codec = null;
            foreach (ImageCodecInfo c in ImageCodecInfo.GetImageEncoders())
                if (c.FormatID == ImageFormat.Jpeg.Guid) codec = c;

            var parameters = new EncoderParameters(1);
            parameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 88L);

            if (codec != null) bmp.Save(ms, codec, parameters);
            else bmp.Save(ms, ImageFormat.Jpeg);

            return ms.ToArray();
        }
    }

    static byte[] Zlib(byte[] raw)
    {
        var ms = new MemoryStream();
        ms.WriteByte(0x78);
        ms.WriteByte(0x9C);
        using (var ds = new DeflateStream(ms, CompressionMode.Compress, true))
        {
            ds.Write(raw, 0, raw.Length);
        }
        uint a = 1, b = 0;
        foreach (byte x in raw)
        {
            a = (a + x) % 65521;
            b = (b + a) % 65521;
        }
        uint adler = (b << 16) | a;
        ms.WriteByte((byte)(adler >> 24));
        ms.WriteByte((byte)(adler >> 16));
        ms.WriteByte((byte)(adler >> 8));
        ms.WriteByte((byte)adler);
        return ms.ToArray();
    }

    // ------------------------------------------------------------------
    // Contents page
    // ------------------------------------------------------------------

    static void RenderContents(Page page, List<string[]> entries, string label)
    {
        var doc = new Doc();
        doc.Pages.Add(page);
        doc.Y = Margin + 24;

        DrawText(doc, "Contents", 15, true, false, Margin, PageW - 2 * Margin, "0.09 g");
        doc.Y += 3;
        Rule(doc, PageW - 2 * Margin, 0.72, 0.8);
        doc.Y += 18;

        foreach (string[] e in entries)
        {
            string title = e[0];
            string num = e[1];
            double numW = TextWidth(num, BodySize, false);
            double titleW = TextWidth(title, BodySize, false);
            double dotStart = Margin + titleW + 6;
            double dotEnd = PageW - Margin - numW - 6;
            var dots = new StringBuilder();
            double dotW = TextWidth(".", BodySize, false);
            int count = (int)Math.Max(0, Math.Floor((dotEnd - dotStart) / dotW));
            for (int i = 0; i < count; i++) dots.Append('.');

            DrawText(doc, title, BodySize, false, false, Margin, 400, "0.15 g");
            double savedY = doc.Y;
            doc.Y = savedY - BodySize * 1.28;
            DrawText(doc, dots.ToString(), BodySize, false, false, dotStart, 500, "0.6 g");
            DrawText(doc, num, BodySize, false, false, PageW - Margin - numW, 60, "0.15 g");
            doc.Y = savedY + 4;
        }
    }

    // ------------------------------------------------------------------
    // PDF assembly
    // ------------------------------------------------------------------

    static byte[] Ascii(string s)
    {
        var bytes = new byte[s.Length];
        for (int i = 0; i < s.Length; i++) bytes[i] = (byte)(s[i] < 128 ? (int)s[i] : 63);
        return bytes;
    }

    static void WritePdf(string path, List<Page> pages, List<Img> images, string label)
    {
        var objs = new List<byte[]>();
        int imageBase = 6;

        objs.Add(Ascii("<< /Type /Catalog /Pages 2 0 R >>"));

        var kids = new StringBuilder();
        int contentBase = imageBase + images.Count;
        int pageBase = contentBase + pages.Count;
        for (int i = 0; i < pages.Count; i++) kids.Append((pageBase + i) + " 0 R ");
        objs.Add(Ascii("<< /Type /Pages /Kids [" + kids.ToString().Trim() + "] /Count " + pages.Count + " >>"));

        objs.Add(Ascii("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>"));
        objs.Add(Ascii("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>"));
        objs.Add(Ascii("<< /Type /Font /Subtype /Type1 /BaseFont /Courier /Encoding /WinAnsiEncoding >>"));

        foreach (Img im in images)
        {
            var ms = new MemoryStream();
            byte[] head = Ascii("<< /Type /XObject /Subtype /Image /Width " + im.W + " /Height " + im.H +
                                " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter " + (im.Jpeg ? "/DCTDecode" : "/FlateDecode") +
                                " /Length " + im.Data.Length + " >>\nstream\n");
            ms.Write(head, 0, head.Length);
            ms.Write(im.Data, 0, im.Data.Length);
            byte[] tail = Ascii("\nendstream");
            ms.Write(tail, 0, tail.Length);
            objs.Add(ms.ToArray());
        }

        for (int i = 0; i < pages.Count; i++)
        {
            byte[] body = Ascii(pages[i].Ops.ToString());
            var ms = new MemoryStream();
            byte[] head = Ascii("<< /Length " + body.Length + " >>\nstream\n");
            ms.Write(head, 0, head.Length);
            ms.Write(body, 0, body.Length);
            byte[] tail = Ascii("\nendstream");
            ms.Write(tail, 0, tail.Length);
            objs.Add(ms.ToArray());
        }

        var xobjects = new StringBuilder();
        for (int i = 0; i < images.Count; i++) xobjects.Append("/Im" + (i + 1) + " " + (imageBase + i) + " 0 R ");

        for (int i = 0; i < pages.Count; i++)
        {
            string dict = "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 " + F(PageW) + " " + F(PageH) + "] " +
                          "/Resources << /Font << /F1 3 0 R /F2 4 0 R /F3 5 0 R >> /XObject << " + xobjects.ToString().Trim() + " >> >> " +
                          "/Contents " + (contentBase + i) + " 0 R >>";
            objs.Add(Ascii(dict));
        }

        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        {
            var offsets = new List<long>();
            byte[] header = Ascii("%PDF-1.4\n");
            fs.Write(header, 0, header.Length);
            fs.Write(new byte[] { 0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A }, 0, 6);

            for (int i = 0; i < objs.Count; i++)
            {
                offsets.Add(fs.Position);
                byte[] prefix = Ascii((i + 1) + " 0 obj\n");
                fs.Write(prefix, 0, prefix.Length);
                fs.Write(objs[i], 0, objs[i].Length);
                byte[] suffix = Ascii("\nendobj\n");
                fs.Write(suffix, 0, suffix.Length);
            }

            long xrefPos = fs.Position;
            var xref = new StringBuilder();
            xref.Append("xref\n0 " + (objs.Count + 1) + "\n");
            xref.Append("0000000000 65535 f \n");
            foreach (long off in offsets)
                xref.Append(off.ToString("0000000000", Inv) + " 00000 n \n");
            xref.Append("trailer\n<< /Size " + (objs.Count + 1) + " /Root 1 0 R >>\n");
            xref.Append("startxref\n" + xrefPos + "\n%%EOF\n");
            byte[] xb = Ascii(xref.ToString());
            fs.Write(xb, 0, xb.Length);
        }
    }

    // ------------------------------------------------------------------
    // Entry point
    // ------------------------------------------------------------------

    static int Main(string[] args)
    {
        if (args.Length < 3)
        {
            Console.WriteLine("usage: PdfGen <input.md> <output.pdf> <label>");
            return 2;
        }

        string input = args[0];
        string output = args[1];
        string label = args[2];
        bool withContents = !(args.Length > 3 && args[3].ToLowerInvariant() == "nocontents");

        string[] lines = File.ReadAllLines(input, Encoding.UTF8);
        string title;
        List<string[]> meta;
        List<Block> blocks = Parse(lines, out title, out meta);

        var doc = new Doc();
        doc.BaseDir = Path.GetDirectoryName(Path.GetFullPath(input));

        // cover
        doc.NewPage();
        doc.Y = 150;
        DrawText(doc, "Typhoon Ready", 10.5, false, false, Margin, PageW - 2 * Margin, "0.45 g");
        doc.Y += 14;
        DrawText(doc, title, 26, true, false, Margin, PageW - 2 * Margin, "0.09 g");
        doc.Y += 10;
        Rule(doc, PageW - 2 * Margin, 0.72, 1.0);
        doc.Y += 26;

        foreach (string[] m in meta)
        {
            DrawText(doc, m[0], 10, true, false, Margin, 150, "0.2 g");
            double savedY = doc.Y;
            doc.Y = savedY - 10 * 1.28;
            DrawText(doc, m[1], 10, false, false, Margin + 120, PageW - 2 * Margin - 120, "0.25 g");
            double after = doc.Y;
            doc.Y = Math.Max(savedY, after) + 3;
        }

        doc.Y = PageH - 160;
        Rule(doc, PageW - 2 * Margin, 0.82, 0.6);
        doc.Y += 10;
        DrawText(doc, "MOBILE DEV 002 Advanced Mobile Application Development. University of La Salette, Inc.",
                 9, false, false, Margin, PageW - 2 * Margin, "0.45 g");

        // work out the contents page count from the section count
        int sections = 0;
        foreach (Block b in blocks) if (b is Heading) sections++;
        int contentsPages = withContents ? Math.Max(1, (int)Math.Ceiling(sections / 30.0)) : 0;

        for (int i = 0; i < contentsPages; i++) doc.NewPage();
        int contentsStart = 1;
        doc.NewPage();

        var entries = new List<string[]>();
        int bodyStartPage = doc.Pages.Count - 1;

        for (int bi = 0; bi < blocks.Count; bi++)
        {
            Block b = blocks[bi];
            if (b is ContentsMarker) continue;
            if (b is Heading)
            {
                double keep = 0;
                if (bi + 1 < blocks.Count)
                {
                    Block next = blocks[bi + 1];
                    if (next is Table) keep = 34 + TableHeight((Table)next, PageW - 2 * Margin);
                    else if (next is Para) keep = 60;
                    else if (next is Code) keep = 40 + ((Code)next).Lines.Count * 10;
                }

                int pageIndex = doc.Pages.Count;
                bool first = pageIndex == bodyStartPage;
                int reported = LayoutBlock(doc, b, first, keep);
                if (reported < 0) reported = doc.Pages.Count - 1;
                entries.Add(new string[] { ((Heading)b).Text, (reported + 1).ToString(Inv) });
                continue;
            }
            LayoutBlock(doc, b, false);
        }

        // contents pages
        if (contentsPages > 0)
        {
            for (int i = 0; i < contentsPages; i++)
            {
                var slice = new List<string[]>();
                int perPage = (int)Math.Ceiling(entries.Count / (double)contentsPages);
                for (int k = i * perPage; k < Math.Min(entries.Count, (i + 1) * perPage); k++) slice.Add(entries[k]);
                RenderContents(doc.Pages[contentsStart + i], slice, label);
            }
        }

        // headers and footers on every page but the cover
        int total = doc.Pages.Count;
        for (int i = 1; i < total; i++)
        {
            Page p = doc.Pages[i];
            var head = new StringBuilder();
            head.Append("BT /F1 8.5 Tf 0.45 g 1 0 0 1 " + F(Margin) + " " + F(PageH - 42) + " Tm (" +
                        Esc("Typhoon Ready  |  " + label + "  |  Page " + (i + 1) + " of " + total) + ") Tj ET\n");
            head.Append(F(0.8) + " G 0.5 w " + F(Margin) + " " + F(PageH - 50) + " m " + F(PageW - Margin) + " " + F(PageH - 50) + " l S\n");
            p.Ops.Insert(0, head.ToString());
        }

        WritePdf(output, doc.Pages, doc.Images, label);

        string check = Verify(output);
        Console.WriteLine(Path.GetFileName(output) + ": pages=" + total + " images=" + doc.Images.Count + " bytes=" + new FileInfo(output).Length + " check=" + check);
        return 0;
    }

    static string Verify(string path)
    {
        byte[] all = File.ReadAllBytes(path);
        string text = Encoding.GetEncoding(28591).GetString(all);
        int sx = text.LastIndexOf("startxref");
        if (sx < 0) return "no-startxref";
        Match m = Regex.Match(text.Substring(sx), @"startxref\s+(\d+)");
        if (!m.Success) return "no-offset";
        int off = int.Parse(m.Groups[1].Value, Inv);
        if (off < 0 || off + 4 > all.Length) return "offset-out-of-range";
        string at = Encoding.ASCII.GetString(all, off, 4);
        if (at != "xref") return "bad-offset:" + at;

        // Every page's content stream must be made of legal operators, each with
        // the operand count the spec demands. A single bad operator makes a viewer
        // abandon the stream and draw a blank page, which a byte-level check misses.
        MatchCollection streams = Regex.Matches(text, @"<< /Length (\d+) >>\nstream\n");
        int page = 0;
        foreach (Match sm in streams)
        {
            int len = int.Parse(sm.Groups[1].Value, Inv);
            int start = sm.Index + sm.Length;
            if (start + len > all.Length) return "stream-overrun:" + (page + 1);
            page++;
            string err = CheckOps(Encoding.GetEncoding(28591).GetString(all, start, len));
            if (err != null) return "page" + page + ":" + err;
        }
        if (page == 0) return "no-content-streams";
        return "ok";
    }

    static int Arity(string op)
    {
        switch (op)
        {
            case "Tf": return 2;
            case "Tm": return 6;
            case "Tj": return 1;
            case "TJ": return 1;
            case "Td": return 2;
            case "TD": return 2;
            case "Tc": return 1;
            case "Tw": return 1;
            case "Tz": return 1;
            case "TL": return 1;
            case "Ts": return 1;
            case "Tr": return 1;
            case "g": return 1;
            case "G": return 1;
            case "rg": return 3;
            case "RG": return 3;
            case "k": return 4;
            case "K": return 4;
            case "w": return 1;
            case "J": return 1;
            case "j": return 1;
            case "M": return 1;
            case "d": return 2;
            case "m": return 2;
            case "l": return 2;
            case "c": return 6;
            case "v": return 4;
            case "y": return 4;
            case "re": return 4;
            case "cm": return 6;
            case "Do": return 1;
            case "gs": return 1;
            case "S": return 0;
            case "s": return 0;
            case "f": return 0;
            case "F": return 0;
            case "B": return 0;
            case "b": return 0;
            case "n": return 0;
            case "W": return 0;
            case "BT": return 0;
            case "ET": return 0;
            case "q": return 0;
            case "Q": return 0;
            default: return -1;
        }
    }

    static bool IsDelim(char c)
    {
        return c == ' ' || c == '\n' || c == '\r' || c == '\t' || c == '(' || c == ')' ||
               c == '<' || c == '>' || c == '[' || c == ']' || c == '/' || c == '{' || c == '}' || c == '%';
    }

    static string CheckOps(string body)
    {
        int i = 0, operands = 0, n = body.Length;
        while (i < n)
        {
            char c = body[i];
            if (c == ' ' || c == '\n' || c == '\r' || c == '\t') { i++; continue; }
            if (c == '%') { while (i < n && body[i] != '\n') i++; continue; }
            if (c == '(')
            {
                int depth = 1;
                i++;
                while (i < n && depth > 0)
                {
                    char d = body[i];
                    if (d == '\\') { i += 2; continue; }
                    if (d == '(') depth++;
                    else if (d == ')') depth--;
                    i++;
                }
                if (depth != 0) return "unterminated-string";
                operands++;
                continue;
            }
            if (c == '<')
            {
                int close = body.IndexOf('>', i + 1);
                if (close < 0) return "unterminated-hex";
                i = close + 1;
                operands++;
                continue;
            }
            if (c == '[' || c == ']' || c == '{' || c == '}') { i++; continue; }
            if (c == '/')
            {
                i++;
                while (i < n && !IsDelim(body[i])) i++;
                operands++;
                continue;
            }
            if (c == '+' || c == '-' || c == '.' || (c >= '0' && c <= '9'))
            {
                i++;
                while (i < n && (body[i] == '.' || (body[i] >= '0' && body[i] <= '9'))) i++;
                operands++;
                continue;
            }
            int opStart = i;
            while (i < n && !IsDelim(body[i])) i++;
            string op = body.Substring(opStart, i - opStart);
            int a = Arity(op);
            if (a < 0) return "unknown-op:" + op;
            if (a != operands) return "bad-arity:" + op + "(got " + operands + ")";
            operands = 0;
        }
        return operands == 0 ? null : "dangling-operands:" + operands;
    }
}
