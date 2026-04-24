using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Disparar : MonoBehaviour
{
    private float cooldownEscopeta;
    private int contadorbalasEscopeta;
    private float cooldownPistola;
    private int contadorbalasPistola;
    public GameObject prefabBala;
    public GameObject prefabBalaEspecial;
    public Transform puntero;
    [SerializeField] private ParticleSystem psPistola;
    [SerializeField] private ParticleSystem psEscopeta1;
    [SerializeField] private ParticleSystem psEscopeta2;
    [SerializeField] private AudioSource pistolaSound;
    [SerializeField] private AudioSource escopetazoSound;
    int arma;
    void Start()
    {
        arma = 1;
        cooldownEscopeta = 3f;



    }

    void Update()
    {
        

        
        if (Input.GetMouseButtonDown(0))
        {
            //Escopeta2();
            //agrefar cooldown
            /*if ()
            {
                Escopeta2();
            }*/
            switch (arma)
            {
                case 1://pistola
                    Pistola();
                    break;
                case 2://escopeta
                    Escopeta2();
                    break;
                
            }

        }

        if (Input.GetKey(KeyCode.Alpha1)){ arma = 1; }//Presiona 1 = pistola
        if (Input.GetKey(KeyCode.Alpha2)) { arma = 2; }//escopeta
    }
    public void RevolverEspecial2()
    {
        StartCoroutine(RevolverEspecial1());
    }

    IEnumerator RevolverEspecial1()
    {
        GameObject prefabBalaOriginal = prefabBala;
        prefabBala = prefabBalaEspecial;
        yield return new WaitForSeconds(10f);
        prefabBala = prefabBalaOriginal;
    }

    public void Pistola()
    {
        GameObject bala = Instantiate(prefabBala);
        pistolaSound.Play();
        psPistola.Play();
        bala.transform.position = puntero.position;
        bala.transform.rotation = transform.rotation;
        Destroy(bala,2f);
    }

    public void Escopeta2(){
        StartCoroutine(Escopeta1());
    }

    IEnumerator Escopeta1()
    {
        psEscopeta1.Play();
        escopetazoSound.Play();
        yield return new WaitForSeconds(0.10f);
        psEscopeta2.Play();
    }
}
