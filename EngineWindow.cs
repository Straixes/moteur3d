using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Graphics.OpenGL4;
using Moteur3D.Graphics;

namespace Moteur3D;
class EngineWindow : GameWindow {

    private float _rotation = 0f;

    private readonly float[] _vertices = {-0.5f, -0.5f, 0.5f, 1f, 0f, 0f,
                                           0.5f, -0.5f, 0.5f, 0f, 1, 0f,
                                           -0.5f, 0.5f, 0.5f, 0f, 0f, 1f,
                                           0.5f, 0.5f, 0.5f, 0.5f, 0.5f, 0.5f,

                                           -0.5f, -0.5f, -0.5f, 1f, 0f, 0f,
                                           0.5f, -0.5f, -0.5f, 0f, 1, 0f,
                                           -0.5f, 0.5f, -0.5f, 0f, 0f, 1f,
                                           0.5f, 0.5f, -0.5f, 0.5f, 0.5f, 0.5f,
                                         };
    private readonly uint[] _indices = {
        // Face avant (+Z)
        0, 1, 3,  0, 3, 2,
        // Face arrière (-Z)
        5, 4, 6,  5, 6, 7,
        // Face gauche (-X)
        4, 0, 2,  4, 2, 6,
        // Face droite (+X)
        1, 5, 7,  1, 7, 3,
        // Face haut (+Y)
        2, 3, 7,  2, 7, 6,
        // Face bas (-Y)
        4, 5, 1,  4, 1, 0,
    };
    private int _ebo;
    private readonly Color4[] _colors =
        {
            new Color4((byte)240, (byte)12,  (byte)3,   (byte)255), // Rouge
            new Color4((byte)3,   (byte)12,  (byte)228, (byte)255), // Bleu
            new Color4((byte)0,   (byte)217, (byte)9,   (byte)255), // Vert
        };
    private int _colorIndex = 0;
    private int _vbo;
    private int _vao;
    private Shader? _shader;


    public EngineWindow(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings) {
    }

    protected override void OnLoad() {
        base.OnLoad();

        _shader = new Shader(Path.Combine(AppContext.BaseDirectory, "Shaders", "basic.vert"), Path.Combine(AppContext.BaseDirectory, "Shaders", "basic.frag"));

        _vao = GL.GenVertexArray();
        GL.BindVertexArray(_vao);

        _vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float), _vertices, BufferUsageHint.StaticDraw);

        _ebo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _ebo);
        GL.BufferData(BufferTarget.ElementArrayBuffer, _indices.Length * sizeof(uint), _indices, BufferUsageHint.StaticDraw);

        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));
        GL.EnableVertexAttribArray(1);

        GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y); // initialise le ViewPort

        GL.Enable(EnableCap.DepthTest);

       //GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Line); // permet de voir les triangles
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs e) {
        base.OnFramebufferResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        _rotation += (float)args.Time;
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
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        _shader?.Use();
        GL.BindVertexArray(_vao);

        Matrix4 model = Matrix4.CreateRotationY(_rotation) * Matrix4.CreateRotationX(_rotation*0.5f);
        Matrix4 view = Matrix4.CreateTranslation(0f, 0f, -3f);
        float aspect = FramebufferSize.X / (float)FramebufferSize.Y;
        Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(45f), aspect, 0.1f, 100f);
        _shader?.setMatrix("uModel", model);
        _shader?.setMatrix("uView", view);
        _shader?.setMatrix("uProjection", projection);

        GL.DrawElements(PrimitiveType.Triangles, _indices.Length, DrawElementsType.UnsignedInt, 0);

        SwapBuffers();   // Échange le back-buffer (où on dessine) avec le front-buffer (affiché à l'écran)
    }

    protected override void OnUnload()
    {
        base.OnUnload();
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        GL.DeleteBuffer(_ebo);
        _shader?.Dispose();
    }

}