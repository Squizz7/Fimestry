using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Practica1VR : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI txtPregunta;
    public TextMeshProUGUI txtProgreso;
    public Button[] botones; // 4 botones
    public TextMeshProUGUI[] txtBotones; // textos de botones
    public TextMeshProUGUI txtFeedback;

    private List<Pregunta> preguntas = new List<Pregunta>();

    private int indice = 0;
    private int puntaje = 0;

    struct Pregunta
    {
        public string pregunta;
        public string[] opciones;
        public int correcta;
        public string explicacion;
    }

    void Start()
    {
        CargarPreguntas();
        MostrarPregunta();
    }

    void CargarPreguntas()
    {
        preguntas.Add(new Pregunta
        {
            pregunta = "¿Qué sección define el objetivo del alumno?",
            opciones = new string[] { "Referencias", "Competencia", "Materiales", "Resultados" },
            correcta = 1,
            explicacion = "La competencia define lo que el alumno debe lograr."
        });

        preguntas.Add(new Pregunta
        {
            pregunta = "¿Dónde van los conceptos científicos?",
            opciones = new string[] { "Marco Teórico", "Procedimiento", "Reactivos", "Conclusiones" },
            correcta = 0,
            explicacion = "El marco teórico explica la base científica."
        });

        preguntas.Add(new Pregunta
        {
            pregunta = "¿Qué sección lista el equipo?",
            opciones = new string[] { "Reactivos", "Materiales", "Procedimiento", "Análisis" },
            correcta = 1,
            explicacion = "Materiales = equipo físico."
        });

        preguntas.Add(new Pregunta
        {
            pregunta = "¿Dónde van los pasos del experimento?",
            opciones = new string[] { "Marco Teórico", "Procedimiento", "Conclusiones", "Referencias" },
            correcta = 1,
            explicacion = "El procedimiento indica los pasos."
        });
    }

    void MostrarPregunta()
    {
        if (indice >= preguntas.Count)
        {
            MostrarResultadoFinal();
            return;
        }

        var p = preguntas[indice];

        txtPregunta.text = p.pregunta;
        txtProgreso.text = "Pregunta " + (indice + 1) + " / " + preguntas.Count;
        txtFeedback.text = "";

        for (int i = 0; i < botones.Length; i++)
        {
            int index = i;
            txtBotones[i].text = p.opciones[i];
            botones[i].interactable = true;
            botones[i].onClick.RemoveAllListeners();
            botones[i].onClick.AddListener(() => Responder(index));
        }
    }

    void Responder(int opcion)
    {
        var p = preguntas[indice];

        // bloquear botones
        foreach (var b in botones)
            b.interactable = false;

        if (opcion == p.correcta)
        {
            puntaje++;
            txtFeedback.text = "✅ Correcto\n" + p.explicacion;
        }
        else
        {
            txtFeedback.text = "❌ Incorrecto\n" + p.explicacion;
        }

        Invoke("SiguientePregunta", 2f);
    }

    void SiguientePregunta()
    {
        indice++;
        MostrarPregunta();
    }

    void MostrarResultadoFinal()
    {
        txtPregunta.text = "🎉 Resultado Final";
        txtProgreso.text = "";

        float porcentaje = (float)puntaje / preguntas.Count * 100f;

        txtFeedback.text = "Puntaje: " + puntaje + "/" + preguntas.Count +
                           "\n" + Mathf.RoundToInt(porcentaje) + "%";

        foreach (var b in botones)
            b.gameObject.SetActive(false);
    }
}