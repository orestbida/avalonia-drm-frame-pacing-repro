# avalonia-drm-frame-pacing-repro

Small repro for https://github.com/AvaloniaUI/Avalonia/issues/23171 (fix in #23172).

A white box moves left and right at a constant speed. With the default render timer it jumps every now and then, with `--vblank` it's smooth.

`UseVBlankRenderTimer` isn't in main yet, so build against the PR:

```
git clone --recursive https://github.com/AvaloniaUI/Avalonia.git
cd Avalonia
git fetch origin pull/23172/head:drm-vblank
git checkout drm-vblank
```

Then in this folder (needs the .NET 10 SDK or newer):

```
dotnet publish -c Release -r linux-arm64 --self-contained -p:AvaloniaRoot=/path/to/Avalonia -o out
```

Run it on the board from a console, not from a desktop session:

```
sudo ./out/Repro
sudo ./out/Repro --vblank
```

I've seen it on a Raspberry Pi Zero 2 W, Radxa ZERO 3W and Radxa Dragon Q6A.
