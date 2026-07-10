using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;

public class ShaderStripper : IPreprocessShaders
{
    public int callbackOrder => 0;

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
    {
        // Memotong paksa variasi jika shader mengandung nama Universal Render Pipeline atau Lit
        if (shader.name.Contains("Universal Render Pipeline") || shader.name.Contains("Lit"))
        {
            data.Clear();
        }
    }
}