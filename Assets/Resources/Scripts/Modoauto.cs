using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Modoauto : MonoBehaviour
{
    // Bloque de variables
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine miCorrutina;

    void Start()
    {
        // Para que el semáforo empiece
        RotarAutomatico();
    }

    // Corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarRojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        yield return new WaitForSeconds(2.5f);

        // Cambio el flag para poder volver a entrar a la condición
        flag = false;
        RotarAutomatico();
    }

    // Función que llama a la corrutina
    public void RotarAutomatico()
    {
        if (flag == false)
        {
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
        }
    }

    public void DetenerCorrutinas()
    {
        //Detiene todas las corrutinas que esten activas en la escena
        StopAllCoroutines();
        flag = false;
    }

    public void DetenerUnaCorrutina()
    {
        if (miCorrutina != null)
        {
            StopCoroutine(miCorrutina);
            miCorrutina = null;
            flag = false;
        }
    }

    public void CambiarRojo()
    {
        //Cojo el índice 0 del array que sé que es rojo y lo enciende
        BloquesColores[0].SetActive(true);
        //Cojo los índices 1 y 2 que son el bloque amarillo y el bloque verde y los apago
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }

    public void CambiarAmarillo()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);
    }

    public void CambiarVerde()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);
    }
    
    public void ReiniciarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}


