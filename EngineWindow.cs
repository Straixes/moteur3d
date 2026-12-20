using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Graphics.OpenGL4;

namespace Moteur3D;
class EngineWindow : GameWindow {

    private readonly float[] _vertices = {-0.5f, -0.5f, 0f, 
                                           0.5f, -0.5f, 0f, 
                                           0f, 0.5f, 0f,
                                         };
    private readonly Color4[] _colors =
        {
            new Color4((byte)240, (byte)12,  (byte)3,   (byte)255), // Rouge
            new Color4((byte)3,   (byte)12,  (byte)228, (byte)255), // Bleu
            new Color4((byte)0,   (byte)217, (byte)9,   (byte)255), // Vert
        };
    private int _colorIndex = 0;
    private int _vbo;
    private int _vao;
    private int _shaderProgram;


    public EngineWindow(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings) : base(gameWindowSettings, nativeWindowSettings) {
    }

    protected override void OnLoad() {
        base.OnLoad();

        string vertexShaderSource = 
        """
        #version 410 core

        layout(location = 0) in vec3 aPosition;

        void main() {

            gl_Position = vec4(aPosition, 1.0);

        }
        
        """;

        string fragmentShaderSource = 
        """
        #version 410 core

        out vec4 FragColor;

        void main() {

            FragColor = vec4(1.0, 0.5, 0.2, 1.0);

        }
        
        """;

        // 1. Compiler le vertex shader -> renvoie un ID entier (handle GPU)
        int vertexShaderId = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(vertexShaderId, vertexShaderSource);
        GL.CompileShader(vertexShaderId);

        string vertexLog = GL.GetShaderInfoLog(vertexShaderId);
        if (!string.IsNullOrEmpty(vertexLog))
        {
            Console.WriteLine($"Vertex shader error: {vertexLog}");
        }

        // 2. Compiler le fragment shader -> renvoie son propre ID entier
        int fragmentShaderId = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(fragmentShaderId, fragmentShaderSource);
        GL.CompileShader(fragmentShaderId);

        string fragmentLog = GL.GetShaderInfoLog(fragmentShaderId);
        if (!string.IsNullOrEmpty(fragmentLog))
        {
            Console.WriteLine($"Fragment shader error: {fragmentLog}");
        }

        // 3. Créer le programme, attacher les DEUX shaders via leurs IDs, puis lier
        _shaderProgram = GL.CreateProgram();
        GL.AttachShader(_shaderProgram, vertexShaderId);
        GL.AttachShader(_shaderProgram, fragmentShaderId);
        GL.LinkProgram(_shaderProgram);

        string programLog = GL.GetProgramInfoLog(_shaderProgram);
        if (!string.IsNullOrEmpty(programLog))
        {
            Console.WriteLine($"Program link error: {programLog}");
        }

        // 4. Nettoyer les shaders intermédiaires (le programme contient déjà le résultat lié)
        GL.DetachShader(_shaderProgram, vertexShaderId);
        GL.DetachShader(_shaderProgram, fragmentShaderId);
        GL.DeleteShader(vertexShaderId);
        GL.DeleteShader(fragmentShaderId);


        _vao = GL.GenVertexArray();
        GL.BindVertexArray(_vao);

        _vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float), _vertices, BufferUsageHint.StaticDraw);

        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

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

        GL.UseProgram(_shaderProgram);
        GL.BindVertexArray(_vao);
        GL.DrawArrays(PrimitiveType.Triangles, 0, 3);

        SwapBuffers();                            // Échange le back-buffer (où on dessine) avec le front-buffer (affiché à l'écran)
    }

    protected override void OnUnload()
    {
        base.OnUnload();
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        GL.DeleteProgram(_shaderProgram);
    }

}