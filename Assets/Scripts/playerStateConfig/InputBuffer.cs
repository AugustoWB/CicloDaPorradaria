using System.Collections.Generic;
using UnityEngine;

public struct BufferedInput
{
    public string ActionName;
    public float Timestamp;


    public BufferedInput(string actionName, float timestamp)
    {
        ActionName = actionName;
        Timestamp = timestamp;
    }
}

public class InputBuffer : MonoBehaviour
{
    private Animator anim;
    [Header("Configurações do Buffer")]
    [SerializeField] private float comboWindow = 2f; // 2 segundos para receber informação

    private readonly List<BufferedInput> _inputHistory = new List<BufferedInput>();

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }
    void Update()
    {
        CleanExpiredInputs();
        //ReadInputs();
    }

    private void CleanExpiredInputs()
    {
        // Apaga automaticamente qualquer botão que foi apertado há mais de 2 segundos
        _inputHistory.RemoveAll(input => Time.time - input.Timestamp > comboWindow);
    }

// ANTIGO, SEM USO AGORA (trocamos pro novo input system e as informações tão sendo recebidas no player SM)
//    private void ReadInputs()
//    {
//        // depois tem que configurar o "Fire1" (Ataque Fraco) e "Fire2" (Ataque Forte) no Input Manager da Unity (e dar um jeito de fazer com controle)
//        if (Input.GetButtonDown("Fire1"))
//        {
//            RegisterInput("Light");
//        }
//        if (Input.GetButtonDown("Fire2"))
//        {
//            RegisterInput("Heavy");
//        }
//    }
    public bool MatchesSequence(List<string> targetSequence)
    {
        // Se o jogador apertou menos botões do que o combo exige, já retorna falso
        if (_inputHistory.Count < targetSequence.Count) return false;

        // Compara os últimos N botões do histórico com a sequência do combo
        int startIndex = _inputHistory.Count - targetSequence.Count;
        for (int i = 0; i < targetSequence.Count; i++)
        {
            if (_inputHistory[startIndex + i].ActionName != targetSequence[i])
            {
                return false;
            }
        }

        return true;
    }

    // Útil para saber se o jogador apertou qualquer botão de ataque para iniciar o estado
    public bool HasAnyAttackInput()
    {
        return _inputHistory.Exists(input => input.ActionName == "Light" || input.ActionName == "Heavy");
    }

    public void RegisterInput(string actionName)
    {
        _inputHistory.Add(new BufferedInput(actionName, Time.time));
        Debug.Log($"[InputBuffer] Ataque {actionName} recebido.");
        if (actionName == "Light" && anim != null)
        {
            anim.SetTrigger("AtacarLeve");
        }
        else if (actionName == "Heavy" && anim != null)
        {
            anim.SetTrigger("AtacarForte");
        }
    }

    // Verifica se o histórico recente termina com uma sequência específica (Ex: "Light-Light")
    public bool CheckSequence(string sequenceToMatch)
    {
        if (_inputHistory.Count == 0) return false;

        List<string> actions = new List<string>();
        foreach (var item in _inputHistory)
        {
            actions.Add(item.ActionName);
        }

        string currentHistory = string.Join("-", actions);
        return currentHistory.EndsWith(sequenceToMatch);
    }

    // Verifica se um botão específico foi apertado dentro da janela de 2s
    public bool HasRecentInput(string actionName)
    {
        return _inputHistory.Exists(input => input.ActionName == actionName);
    }

    // Limpa todo o histórico (chamado quando o combo termina ou um ataque forte sai)
    public void ClearBuffer()
    {
        _inputHistory.Clear();
    }
}