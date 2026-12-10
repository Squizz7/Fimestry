using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Práctica 2 VR — Cuestionario de Seguridad en el Laboratorio de Química.
/// 7 preguntas de opción múltiple sobre identificación de elementos de seguridad.
///
/// Misma estructura que Practica1VR.cs — solo cambia el contenido de las preguntas.
/// Asignar en el Inspector:
///   • txtPregunta   → TextMeshProUGUI con el enunciado
///   • txtProgreso   → TextMeshProUGUI "Pregunta X / 7"
///   • botones       → 4 Buttons de opciones
///   • txtBotones    → TextMeshProUGUI de cada botón
///   • txtFeedback   → TextMeshProUGUI de retroalimentación
/// </summary>
public class Practica2VR : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI txtPregunta;
    public TextMeshProUGUI txtProgreso;
    public Button[]        botones;    // exactamente 4 botones
    public TextMeshProUGUI[] txtBotones;
    public TextMeshProUGUI txtFeedback;

    // ── Estado ─────────────────────────────────────────────────────
    private List<Pregunta> preguntas = new List<Pregunta>();
    private int indice  = 0;
    private int puntaje = 0;

    // ── Estructura de pregunta ─────────────────────────────────────
    struct Pregunta
    {
        public string   pregunta;
        public string[] opciones;   // siempre 4
        public int      correcta;   // índice 0-3
        public string   explicacion;
    }

    // ================================================================
    //  UNITY
    // ================================================================
    void Start()
    {
        CargarPreguntas();
        MostrarPregunta();
    }

    // ================================================================
    //  PREGUNTAS — Seguridad en el laboratorio de química
    // ================================================================
    void CargarPreguntas()
    {
        // ── Pregunta 1 ──────────────────────────────────────────────
        preguntas.Add(new Pregunta
        {
            pregunta    = "¿Cuál es el equipo de protección MÍNIMO obligatorio antes de entrar al laboratorio de química?",
            opciones    = new string[]
            {
                "Guantes de látex solamente",
                "Bata, lentes de seguridad y guantes",
                "Mascarilla y zapatos cerrados",
                "Casco y chaleco reflectante"
            },
            correcta    = 1,
            explicacion = "La bata protege la piel y la ropa, los lentes de seguridad resguardan los ojos de salpicaduras y los guantes evitan el contacto dérmico con reactivos."
        });

        // ── Pregunta 2 ──────────────────────────────────────────────
        preguntas.Add(new Pregunta
        {
            pregunta    = "Un reactivo salpica los ojos de un estudiante. ¿Cuál es la acción INMEDIATA correcta?",
            opciones    = new string[]
            {
                "Frotarse los ojos con un trapo limpio",
                "Aplicar colirio y esperar 5 minutos",
                "Ir directo a la estación lavaojos y enjuagar al menos 15 minutos",
                "Cubrir los ojos y esperar al médico"
            },
            correcta    = 2,
            explicacion = "El lavaojos de emergencia debe usarse de inmediato durante un mínimo de 15 minutos para diluir y eliminar el agente químico antes de buscar atención médica."
        });

        // ── Pregunta 3 ──────────────────────────────────────────────
        preguntas.Add(new Pregunta
        {
            pregunta    = "¿Para qué sirve la campana de extracción (vitrina de gases) en el laboratorio?",
            opciones    = new string[]
            {
                "Mantener los reactivos a baja temperatura",
                "Evitar que los vapores tóxicos lleguen al área de trabajo",
                "Almacenar materiales de vidrio de forma segura",
                "Generar corriente de aire para enfriar muestras"
            },
            correcta    = 1,
            explicacion = "La campana de extracción capta y expulsa al exterior los vapores, gases y partículas peligrosas, protegiendo a los usuarios de inhalar sustancias tóxicas."
        });

        // ── Pregunta 4 ──────────────────────────────────────────────
        preguntas.Add(new Pregunta
        {
            pregunta    = "¿Qué símbolo del Sistema Globalmente Armonizado (SGA) indica que una sustancia es INFLAMABLE?",
            opciones    = new string[]
            {
                "Calavera con tibias cruzadas",
                "Llama sobre una línea horizontal",
                "Signo de exclamación",
                "Círculo con llamas"
            },
            correcta    = 1,
            explicacion = "La llama sobre una línea es el pictograma SGA para inflamables. La calavera indica toxicidad aguda, el signo de exclamación indica peligro moderado y el círculo con llamas indica comburentes."
        });

        // ── Pregunta 5 ──────────────────────────────────────────────
        preguntas.Add(new Pregunta
        {
            pregunta    = "Al terminar de trabajar con ácidos y bases en el laboratorio, ¿cómo deben desecharse los residuos líquidos?",
            opciones    = new string[]
            {
                "Verterlos directamente por el drenaje con agua abundante siempre",
                "Neutralizarlos y disponerlos según el protocolo de residuos peligrosos del laboratorio",
                "Mezclarlos en un solo contenedor para reducir volumen",
                "Dejarlos en vasos de precipitado abiertos hasta que se evaporen"
            },
            correcta    = 1,
            explicacion = "Los residuos de ácidos y bases deben seguir el protocolo institucional de manejo de residuos peligrosos. Neutralizar no siempre es suficiente; la disposición final depende del tipo de residuo."
        });

        // ── Pregunta 6 ──────────────────────────────────────────────
        preguntas.Add(new Pregunta
        {
            pregunta    = "¿Qué tipo de extinguidor se debe usar si se incendia un solvente orgánico (p. ej. etanol) en el laboratorio?",
            opciones    = new string[]
            {
                "Extinguidor de agua (Clase A)",
                "Extinguidor de CO₂ o polvo químico seco (Clase B)",
                "Cualquier extinguidor disponible",
                "Cubrir con una cobija mojada solamente"
            },
            correcta    = 1,
            explicacion = "Los solventes orgánicos son fuegos Clase B (líquidos inflamables). El agua está contraindicada porque puede esparcir el solvente. Se usan CO₂, polvo químico seco o espuma especial."
        });

        // ── Pregunta 7 ──────────────────────────────────────────────
        preguntas.Add(new Pregunta
        {
            pregunta    = "¿Cuál es la función principal de la regadera de emergencia (ducha química) en el laboratorio?",
            opciones    = new string[]
            {
                "Lavar el material de vidrio después de los experimentos",
                "Proporcionar agua potable en caso de emergencia",
                "Descontaminar el cuerpo cuando un químico corrosivo cae sobre la piel o la ropa",
                "Controlar incendios pequeños en superficies sólidas"
            },
            correcta    = 2,
            explicacion = "La regadera de emergencia libera un gran caudal de agua para lavar rápidamente el cuerpo cuando sustancias corrosivas, irritantes o inflamables entran en contacto con la piel o la ropa."
        });
    }

    // ================================================================
    //  MOSTRAR PREGUNTA ACTUAL
    // ================================================================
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
            int idx = i;   // captura local para el closure
            txtBotones[i].text = p.opciones[i];
            botones[i].interactable = true;
            botones[i].onClick.RemoveAllListeners();
            botones[i].onClick.AddListener(() => Responder(idx));
        }
    }

    // ================================================================
    //  PROCESAR RESPUESTA
    // ================================================================
    void Responder(int opcion)
    {
        var p = preguntas[indice];

        // Bloquear botones inmediatamente
        foreach (var b in botones)
            b.interactable = false;

        if (opcion == p.correcta)
        {
            puntaje++;
            txtFeedback.text = "✅ ¡Correcto!\n\n" + p.explicacion;
        }
        else
        {
            string respuestaCorrecta = p.opciones[p.correcta];
            txtFeedback.text = "❌ Incorrecto.\n\nRespuesta correcta: <b>" +
                               respuestaCorrecta + "</b>\n\n" + p.explicacion;
        }

        Invoke(nameof(SiguientePregunta), 3f);
    }

    void SiguientePregunta()
    {
        indice++;
        MostrarPregunta();
    }

    // ================================================================
    //  RESULTADO FINAL
    // ================================================================
    void MostrarResultadoFinal()
    {
        txtPregunta.text = "🔬 Resultado Final — Seguridad en el Laboratorio";
        txtProgreso.text = "";

        float porcentaje = (float)puntaje / preguntas.Count * 100f;
        bool  aprobado   = porcentaje >= 70f;

        txtFeedback.text = (aprobado ? "✅ ¡Aprobado!\n" : "❌ No aprobado. Repasa los protocolos de seguridad.\n") +
                           "\nPuntaje: " + puntaje + " / " + preguntas.Count +
                           "  (" + Mathf.RoundToInt(porcentaje) + "%)";

        foreach (var b in botones)
            b.gameObject.SetActive(false);
    }
}
