using UnityEngine;
using UnityEngine.AI;

public class ControlPersonaje : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;
    public LayerMask layerFloor;
    public Transform routeFather;
    int indexChildren;
    Vector3 destination;
    public Transform sargento;
    public float radioDeteccion = 6f;
    private bool persiguiendo = false;
    private Transform objetivoActual;



    // public Vector3 min, max;

    void Start()
    {
        //destination = routeFather.GetChild(indexChildren).position;
        //destination = RandomDestination();
        GetComponent<NavMeshAgent>().SetDestination(destination);
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

    }

    void Update()
    {
        #region Movimiento con ratón
        //// Mover al hacer clic izquierdo en el suelo
        //if (Input.GetMouseButtonDown(0))
        //{
        //    Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
        //    if (Physics.Raycast(rayo, out RaycastHit impacto))
        //    {
        //        agent.SetDestination(impacto.point);
        //    }
        //}
        #endregion
        #region Movimiento con ruta por hijos de un objeto padre
        //if (Vector3.Distance(transform.position, destination) < 2.5f)
        //{
        //    indexChildren++;
        //    if (indexChildren >= routeFather.childCount)
        //    {
        //        indexChildren = 0;
        //    }
        //    destination = routeFather.GetChild(indexChildren).position;
        //    GetComponent<NavMeshAgent>().SetDestination(destination);
        //}
        #endregion
        #region Movimiento con ruta aleatoria por puntos de ruta
        //if (Vector3.Distance(transform.position, destination) < 2.5f)
        //{
        //    indexChildren = Random.Range(0, routeFather.childCount);
        //    destination = routeFather.GetChild(indexChildren).position;
        //    GetComponent<NavMeshAgent>().SetDestination(destination);
        //}
        #endregion
        #region Movimiento aleatorio en zona delimitada
        //if (Vector3.Distance(transform.position, destination) < 2.5f)
        //{
        //    destination = RandomDestination();
        //    GetComponent<NavMeshAgent>().SetDestination(destination);
        //}
        #endregion
        if (sargento != null)
        {
            float distanciaAlJugador = Vector3.Distance(transform.position, sargento.position);

            if (distanciaAlJugador <= radioDeteccion)
            {
                persiguiendo = true;
                agent.SetDestination(sargento.position);
                        animator.SetFloat("Velocidad", agent.velocity.magnitude);

                return; // Sale del Update para no ejecutar la patrulla
            }
            else if (persiguiendo)
            {
                // Si el jugador escapa del rango, vuelve al último destino de patrulla
                persiguiendo = false;
                if (objetivoActual != null)
                    agent.SetDestination(objetivoActual.position);
            }

        }
        #region Movimiento dentro del NavMesh
        if (Vector3.Distance(transform.position, destination) < 2.5f)
        {
            Vector3 randompoint = Random.insideUnitSphere * 50;
            NavMeshHit hit;
            NavMesh.SamplePosition(randompoint, out hit, 50, 1);
            destination = hit.position;
            GetComponent<NavMeshAgent>().SetDestination(destination);
        }
        #endregion
        // Conectar la velocidad real del agente con el Animator
        animator.SetFloat("Velocidad", agent.velocity.magnitude);
    }

    /*Vector3 RandomDestination()
    {
        return new Vector3(Random.Range(min.x, max.x), 0, Random.Range(min.z, max.z));
    }*/

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
    }
}


/* CODIGO PARA AÑADIR MOVIMIENTO CON CURSORES Y RATÓN
Código con movimiento de cursor y giro

using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class ControlPersonaje : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;
    public float velocidadManual = 3.5f;
    public float velocidadGiro = 5f; // Qué tan rápido gira el personaje

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Lee el teclado y suma la dirección del joystick si está asignado
        float moverX = Input.GetAxis("Horizontal");
        float moverZ = Input.GetAxis("Vertical");
        float velocidadActual = 3.5f;
        // 2. Calcular la dirección del movimiento
        Vector3 direccion = new Vector3(moverX, 0f, moverZ).normalized;
        if (moverX != 0 || moverZ != 0)
        {
            if (agent.hasPath)
            {
                agent.ResetPath();              // Borra el destino actual
                agent.velocity = Vector3.zero;  // Opcional: frena en seco sin inercia
            }
            Vector3 movimiento = new Vector3(moverX, 0f, moverZ);
            agent.Move(direccion * velocidadManual * Time.deltaTime);
            // Calcula hacia dónde debe mirar
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);

            // Gira suavemente hacia esa dirección
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, velocidadGiro * Time.deltaTime);

            // Conectar la velocidad real del agente con el Animator
            velocidadActual = velocidadManual;
        }
        

        // Mover al hacer clic izquierdo en el suelo
        if (Input.GetMouseButtonDown(0))
        {
            Ray rayo = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(rayo, out RaycastHit impacto))
            {
                agent.SetDestination(impacto.point);
            }
            velocidadActual = agent.velocity.magnitude;
        }

        // Conectar la velocidad real del agente con el Animator
        animator.SetFloat("Velocidad", velocidadActual);
    }
}


*/