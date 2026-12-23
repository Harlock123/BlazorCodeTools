using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BlazorCodeTools
{
    /// <summary>
    /// The app icon (Assets\AppIcon.ico, embedded as a resource and as the .exe's ApplicationIcon), for the
    /// title bar and taskbar of every form.
    /// </summary>
    static class AppIcon
    {
        private static Icon icon;
        private static bool loaded;

        public static void Apply(Form form)
        {
            if (!loaded)
            {
                loaded = true;
                try
                {
                    using (Stream s = typeof(AppIcon).Assembly.GetManifestResourceStream("BlazorCodeTools.Assets.AppIcon.ico"))
                    {
                        if (s != null) icon = new Icon(s);
                    }
                }
                catch (Exception)
                {
                    icon = null;
                }
            }
            if (icon != null) form.Icon = icon;
        }
    }
}
