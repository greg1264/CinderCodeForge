// CinderCode Forge - Copyright (C) 2026 Gform
// SPDX-License-Identifier: GPL-3.0-or-later. Additional terms (keep the credit, mark changes): see NOTICE.md

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace CppSnippetPad
{
    /// <summary>
    /// Pictures attached to a question (Attach... / drag onto the question box).
    /// Every picture is turned into a PNG (big ones made smaller) and sent to llama-server as an image,
    /// so the model's vision part (Picture input) can look at it. Text files are still sent as text.
    /// </summary>
    public static class PictureFiles
    {
        public static readonly string[] Extensions = { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".webp", ".tif", ".tiff" };

        /// <summary>For the Attach dialog's filter.</summary>
        public const string DialogPattern = "*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.webp;*.tif;*.tiff";

        /// <summary>Longest side sent. Screenshots stay readable; the model shrinks pictures itself anyway.</summary>
        public const int MaxSide = 2048;

        /// <summary>Rough tokens one picture takes in the model's memory (used to keep room for the answer).</summary>
        public const int TokensPerPicture = 1200;

        public static bool IsPicture(string path) =>
            !string.IsNullOrEmpty(path) && Extensions.Contains(Path.GetExtension(path).ToLowerInvariant());

        /// <summary>
        /// The picture as "data:image/png;base64,..." for the server. null + error when it can't be read
        /// (.webp only opens when Windows has the WebP picture codec).
        /// Transparent parts become white. GIF: the first frame.
        /// </summary>
        public static string ToDataUrl(string path, out string error)
        {
            error = null;
            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                using var src = new MemoryStream(bytes);
                using var img = Image.FromStream(src);
                int w = img.Width, h = img.Height;
                double scale = Math.Min(1.0, (double)MaxSide / Math.Max(w, h));
                int nw = Math.Max(1, (int)Math.Round(w * scale));
                int nh = Math.Max(1, (int)Math.Round(h * scale));

                using var bmp = new Bitmap(nw, nh, PixelFormat.Format24bppRgb);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(img, 0, 0, nw, nh);
                }
                using var dst = new MemoryStream();
                bmp.Save(dst, ImageFormat.Png);
                return "data:image/png;base64," + Convert.ToBase64String(dst.ToArray());
            }
            catch (Exception ex)
            {
                error = ex is ArgumentException || ex is OutOfMemoryException
                    ? "not a picture format Windows can open"
                    : ex.Message;
                return null;
            }
        }
    }
}
