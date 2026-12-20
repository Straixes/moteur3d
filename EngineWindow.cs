using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Graphics.OpenGL4;

namespace Moteur3D;
class EngineWindow : GameWindow {

    private readonly Color4[] _colors =
        {
            new Color4((byte)240, (byte)12,  (byte)3,   (byte)255), // Rouge
            new Color4((byte)3,   (byte)12,  (byte)228, (byte)255), // Bleu
            new Color4((byte)0,   (byte)217, (byte)9,   (byte)255), // Vert
        };
  
        private int _colorIndex = 0;
    public EngineWindow(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings) {
    }

    protected override void OnLoad() {
        base.OnLoad();
        GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y); // initialise le ViewPort
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs e) {
        base.OnFramebufferResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        if (IsKeyPressed(Keys.Escape)){
            Close();
        }
        if (IsKeyPressed(Keys.Space)) {
            GL.ClearColor(_colors[_colorIndex]);
            _colorIndex++;
            if (_colorIndex >=_colors.Length){
                _colorIndex = 0;
            } 
        }
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit); // Efface le buffer de couleur (avec la couleur de GL.ClearColor)
        SwapBuffers();                            // Échange le back-buffer (où on dessine) avec le front-buffer (affiché à l'écran)
    }

}