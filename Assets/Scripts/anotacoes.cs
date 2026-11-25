using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class anotacoes : MonoBehaviour
{
    [TextArea(5, 20)]
    public string notas;

    [Header("Visualização na Scene")]
    public bool mostrarNaCena = true;
    public Color corDoTexto = Color.yellow;
    public int tamanhoFonte = 14;
    public Vector3 deslocamento = new Vector3(0, 1.5f, 0);

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!mostrarNaCena || string.IsNullOrEmpty(notas)) return;

        GUIStyle estilo = new GUIStyle();
        estilo.normal.textColor = corDoTexto;
        estilo.fontSize = tamanhoFonte;
        estilo.fontStyle = FontStyle.Bold;
        estilo.alignment = TextAnchor.MiddleCenter;

        // Desenha o texto na posição do objeto + deslocamento
        Handles.Label(transform.position + deslocamento, notas, estilo);
    }
#endif
}