using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Mathematics;

using Moteur3D;

var nativeSettings = new NativeWindowSettings
    {
        ClientSize = new Vector2i(800, 600),
        Title = "Moteur 3D",
        APIVersion = new Version(4, 1), // Indispensable sur macOS (max OpenGL 4.1 Core Profile)
        Flags = ContextFlags.ForwardCompatible
    };

using var window = new EngineWindow(GameWindowSettings.Default, nativeSettings);

window.Run();