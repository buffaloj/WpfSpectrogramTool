using System.Drawing;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace SpectrogramTool.Wpf.Extensions
{
    internal static class BitmapExtensions
    {
        public static BitmapSource ToBitmapSource(this Bitmap bitmap)
        {
            IntPtr hBitmap = bitmap.GetHbitmap();
            try
            {
                // 2. Convert the handle to a WPF BitmapSource
                BitmapSource bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(
                    hBitmap,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());

                // 3. Freeze the source to improve UI performance
                bitmapSource.Freeze();

                // 4. Assign it to your WPF Image control
                return bitmapSource;
            }
            finally
            {
                // 5. Clean up memory to avoid leaks
                DeleteObject(hBitmap);
            }
        }

        // Add this Win32 API declaration to your class
        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);
    }
}
