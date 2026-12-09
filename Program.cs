using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.LinuxFramebuffer;
using Avalonia.LinuxFramebuffer.Output;
using Avalonia.Media;

// Box moving at a constant speed. Without --vblank it jumps a few times a second.
AppBuilder.Configure<App>()
    .UseSkia()
    .UseHarfBuzz()
    .With(new LinuxFramebufferPlatformOptions { UseVBlankRenderTimer = args.Contains("--vblank") })
    .StartLinuxDrm(args, options: new DrmOutputOptions { UsePartialPresentation = true });

class App : Application
{
    public override void OnFrameworkInitializationCompleted()
    {
        var box = new Border { Width = 80, Height = 80, Background = Brushes.White };
        var canvas = new Canvas { Background = Brushes.Black, Children = { box } };
        Canvas.SetTop(box, 200);

        void OnFrame(TimeSpan time)
        {
            var range = Math.Max(1, canvas.Bounds.Width - box.Width);
            var x = time.TotalSeconds * 600 % (2 * range);
            Canvas.SetLeft(box, x < range ? x : 2 * range - x);
            TopLevel.GetTopLevel(canvas)!.RequestAnimationFrame(OnFrame);
        }
        canvas.AttachedToVisualTree += (_, _) => TopLevel.GetTopLevel(canvas)!.RequestAnimationFrame(OnFrame);
        ((ISingleViewApplicationLifetime)ApplicationLifetime!).MainView = canvas;

        base.OnFrameworkInitializationCompleted();
    }
}
