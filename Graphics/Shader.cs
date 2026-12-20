using System.IO;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;


namespace Moteur3D.Graphics;

public class Shader : IDisposable
{
    private bool _disposed = false;

    public int Handle { get; private set; }

    public Shader(string vertexPath, string fragmentPath)
    {
        string vertexCode = File.ReadAllText(vertexPath);
        string fragmentCode = File.ReadAllText(fragmentPath);

        int vertexShader = CompileShader(ShaderType.VertexShader, vertexCode);
        int fragmentShader = CompileShader(ShaderType.FragmentShader, fragmentCode);

        Handle = GL.CreateProgram();
        GL.AttachShader(Handle, vertexShader);
        GL.AttachShader(Handle, fragmentShader);
        GL.LinkProgram(Handle);

        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int status);
        if (status == 0)
        {
            throw new Exception($"Program link error: {GL.GetProgramInfoLog(Handle)}");
        }

        GL.DetachShader(Handle, vertexShader);
        GL.DetachShader(Handle, fragmentShader);
        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);
    }

    private int CompileShader(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);

        GL.GetShader(shader, ShaderParameter.CompileStatus, out int status);
        if (status == 0)
        {
            throw new Exception($"{type} compile error: {GL.GetShaderInfoLog(shader)}");
        }

        return shader;
    }

    public void setMatrix(string name, Matrix4 value)
    {
        int location = GL.GetUniformLocation(Handle, name);
        GL.UniformMatrix4(location, false, ref value);
    }

    public void Use()
    {
        GL.UseProgram(Handle);
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            GL.DeleteProgram(Handle);
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
