using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;

namespace Moteur3D;
class EngineWindow : GameWindow {

    public EngineWindow(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings) {
    }

    protected override void OnLoad() {
        base.OnLoad();
        GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
        Console.WriteLine(GL.GetString(StringName.Version));
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit); // Efface le buffer de couleur (avec la couleur de GL.ClearColor)
        SwapBuffers();                            // Échange le back-buffer (où on dessine) avec le front-buffer (affiché à l'écran)
    }

}