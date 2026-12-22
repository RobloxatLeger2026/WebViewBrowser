using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        var form = new Form { Text = "WebView", Width = 1100, Height = 750 };
        var bar = new TextBox { Dock = DockStyle.Top, Text = "discord.com/app" };
        var view = new WebView2 { Dock = DockStyle.Fill };
        form.Controls.Add(view);
        form.Controls.Add(bar);

        Action go = () =>
        {
            var url = bar.Text.Trim();
            if (!url.Contains("://")) url = "https://" + url;
            Uri uri;
            if (view.CoreWebView2 != null && Uri.TryCreate(url, UriKind.Absolute, out uri)
                && (uri.Scheme == "https" || uri.Scheme == "http"))
                view.CoreWebView2.Navigate(uri.AbsoluteUri);
        };

        bar.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; go(); }
        };

        form.Load += async (s, e) =>
        {
            try
            {
                var data = Path.Combine(Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData), "WebViewApp");
                var env = await CoreWebView2Environment.CreateAsync(null, data);
                await view.EnsureCoreWebView2Async(env);
                go();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        };

        Application.Run(form);
    }
}
