using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuPrincipal : MonoBehaviour
{
    // Variables para conectar nuestros paneles
    public GameObject panelMenuPrincipal;
    public GameObject panelControles;

    // 1. Función para el botón Inicio
    public void CargarLobby()
    {
        SceneManager.LoadScene("MisPracticas");
    }

    // 2. Funciones para los controles
    public void MostrarControles()
    {
        SceneManager.LoadScene("Controles"); 
    }
    // 3. Función para Salir
    public void SalirJuego()
    {
        Debug.Log("Saliendo de la aplicación...");
        Application.Quit(); 
    }
}