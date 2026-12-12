
using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class ControlSargento : MonoBehaviour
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
