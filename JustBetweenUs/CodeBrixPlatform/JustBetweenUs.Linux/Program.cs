using CodeBrix.Platform.UI.Hosting;
using System;

// ReSharper disable CheckNamespace

/*
A note about Raspberry Pi, from the time when this application had a separate X11 head:
I was able to get the app to run on Raspberry Pi OS (64-bit) based on Debian Trixie 13,
but the app was appearing with borderless window, so it could not be resized and there
was no close (X) button - to exit out of the app.
This was fixed by a configuration change in my Raspberry Pi configuration:
I edited the file at: ~/.config/labwc/rc.xml
And added the following <windowRules> section:
<openbox_config>
  <!-- ...existing config... -->

  <windowRules>
    <windowRule identifier="*" serverDecoration="yes" />
  </windowRules>
</openbox_config>

Then I had to run: killall -SIGHUP labwc
...in order to reload.
Then, in subsequent runs, my app window did have a border.

It might have been better to add (instead):
<windowRule identifier="JustBetweenUs*" serverDecoration="yes" />
...so I wasn't changing any global behavior, but I didn't try that.
*/

namespace JustBetweenUs;

internal class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        App.InitializeLogging();

        var host = CodeBrixPlatformHostBuilder.Create()
            .App(() => new App())
            .UseLinux()
            .Build();

        host.Run();
    }
}
