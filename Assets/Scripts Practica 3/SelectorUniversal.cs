using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SelectorUniversal : MonoBehaviour
{
    [Header("Configuración de Modos")]
    public bool modoVR = false;

    [Header("Referencias PC")]
    public Camera camaraJugador;
    [Tooltip("Crea un objeto vacío hijo de la cámara y ponlo aquí. Es donde flotará el objeto.")]
    public Transform puntoSujecion; 
    public KeyCode teclaInteraccion = KeyCode.E;

    [Header("Opciones de Raycast")]
    public float distanciaMaxima = 4f;
    public LayerMask capaInteractuable;

    // Estado interno
    private XRGrabInteractable objetoApuntado;
    private XRGrabInteractable objetoAgarrado;
    private Rigidbody rbObjetoAgarrado;
    
    // Variable para saber si dibujamos la cruceta o no
    private bool mostrarCruceta = false;

    void Update()
    {
        if (modoVR)
        {
            mostrarCruceta = false;
            return;
        }

        if (camaraJugador == null) return;

        // SI YA TENEMOS ALGO AGARRADO
        if (objetoAgarrado != null)
        {
            mostrarCruceta = false; // Ocultar cruceta al cargar cosas
            ActualizarPosicionObjeto();
            
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(teclaInteraccion))
            {
                SoltarObjeto();
            }
            return;
        }

        // SI NO TENEMOS NADA, BUSCAMOS OBJETOS
        ProcesarRaycast();
    }

    void ProcesarRaycast()
    {
        Ray rayo = camaraJugador.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit golpe;

        if (Physics.Raycast(rayo, out golpe, distanciaMaxima, capaInteractuable))
        {
            XRGrabInteractable interactable = golpe.collider.GetComponentInParent<XRGrabInteractable>();

            if (interactable != null)
            {
                objetoApuntado = interactable;
                mostrarCruceta = true; // <-- ENCENDER CRUCETA POR CÓDIGO

                if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(teclaInteraccion))
                {
                    AgarrarObjeto(interactable);
                }
            }
            else
            {
                LimpiarApuntado();
            }
        }
        else
        {
            LimpiarApuntado();
        }
    }

    void LimpiarApuntado()
    {
        objetoApuntado = null;
        mostrarCruceta = false; // <-- APAGAR CRUCETA POR CÓDIGO
    }

    void AgarrarObjeto(XRGrabInteractable obj)
    {
        objetoAgarrado = obj;
        rbObjetoAgarrado = obj.GetComponent<Rigidbody>();

        if (rbObjetoAgarrado != null)
        {
            rbObjetoAgarrado.useGravity = false;
            rbObjetoAgarrado.linearDamping = 10f;

            objetoAgarrado.transform.position += Vector3.up * 0.1f;

            rbObjetoAgarrado.AddForce(Vector3.up * 2f, ForceMode.Impulse);

        }
       
        Debug.Log("PC: Agarraste " + obj.name);
    }

    void ActualizarPosicionObjeto()
    {
        if (puntoSujecion == null || rbObjetoAgarrado == null) return;

        Vector3 direccion = puntoSujecion.position - objetoAgarrado.transform.position;
        rbObjetoAgarrado.linearVelocity = direccion * 35f;
        objetoAgarrado.transform.rotation = Quaternion.Slerp(objetoAgarrado.transform.rotation, puntoSujecion.rotation, Time.deltaTime * 10f);
    }

    void SoltarObjeto()
    {
        if (rbObjetoAgarrado != null)
        {
            rbObjetoAgarrado.useGravity = true;
            rbObjetoAgarrado.linearDamping = 0.05f; 
            rbObjetoAgarrado.AddForce(camaraJugador.transform.forward * 2f, ForceMode.Impulse);
        }

        Debug.Log("PC: Soltaste " + objetoAgarrado.name);
        objetoAgarrado = null;
        rbObjetoAgarrado = null;
    }

    // ESTA FUNCIÓN DIBUJA LA INTERFAZ DIRECTO EN LA PANTALLA
    void OnGUI()
    {
        // Si no estamos en VR y estamos apuntando a algo interactuable
        if (mostrarCruceta && !modoVR)
        {
            float tamañoCruceta = 10f;
            // Calcular el centro exacto de la pantalla
            float x = (Screen.width / 2) - (tamañoCruceta / 2);
            float y = (Screen.height / 2) - (tamañoCruceta / 2);

            // Definir color de la cruceta (rojo en este caso)
            GUI.color = Color.red;

            // Dibujar un pequeño cuadrado blanco que se teñirá de rojo
            GUI.DrawTexture(new Rect(x, y, tamañoCruceta, tamañoCruceta), Texture2D.whiteTexture);
        }
    }
}