using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControles : MonoBehaviour
{
    // Esta función te regresará a la pantalla inicial
    public void RegresarAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}