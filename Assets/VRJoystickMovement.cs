using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(CharacterController))]
public class VRJoystickMovement : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float moveSpeed = 3.0f;
    public float gravity = -9.81f;

    [Header("Configuración de Rotación")]
    public float rotationSpeed = 60.0f;

    [Header("Referencia de Visión VR")]
    [Tooltip("Arrastra aquí el objeto CenterEyeAnchor que está dentro de tu OVRCameraRig")]
    public Transform centerEyeAnchor; 

    private CharacterController characterController;
    private float verticalVelocity = 0f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();

        // Si te olvidas de asignarlo en el inspector, el script lo busca de manera automática entre los hijos
        if (centerEyeAnchor == null)
        {
            OVRCameraRig rig = GetComponentInChildren<OVRCameraRig>();
            if (rig != null)
            {
                centerEyeAnchor = rig.centerEyeAnchor;
            }
        }
    }

    void Update()
    {
        // Bloqueo de seguridad: Si el GameManager detiene la partida o te quedas sin vidas, no te puedes mover
        if (GameManager.Instance != null && GameManager.Instance.lives <= 0) return;

        // 1. LÓGICA DE GRAVEDAD
        if (characterController.isGrounded)
        {
            verticalVelocity = -0.5f; // Fuerza sutil hacia abajo para evitar que el personaje flote sobre rampas
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime; // Aceleración de caída libre convencional
        }

        // 2. DESPLAZAMIENTO CON EL JOYSTICK IZQUIERDO (Controlador Izquierdo)
        // OVRInput.Get lee los ejes X e Y del stick analógico izquierdo
        Vector2 moveInput = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.LTouch);
        
        // Obtenemos la orientación real hacia donde apunta la cabeza del usuario en el espacio virtual
        Vector3 forward = centerEyeAnchor.forward;
        Vector3 right = centerEyeAnchor.right;
        
        // Aplanamos por completo el eje vertical Y para que el jugador no se eleve al mirar hacia el cielo
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        // Calculamos la dirección del movimiento horizontal y le acoplamos la fuerza de gravedad en Y
        Vector3 moveDirection = (forward * moveInput.y + right * moveInput.x) * moveSpeed;
        moveDirection.y = verticalVelocity;

        // Desplazamos el contenedor completo ('OVRcamerarigInteractive') usando el Character Controller
        characterController.Move(moveDirection * Time.deltaTime);

        // 3. ROTACIÓN SUAVE CON EL JOYSTICK DERECHO (Controlador Derecho)
        Vector2 rotateInput = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.RTouch);

        // Umbral de zona muerta (0.1f) para prevenir movimientos fantasma por desgaste de joysticks (Drift)
        if (Mathf.Abs(rotateInput.x) > 0.1f)
        {
            // Rotamos el contenedor sobre su eje vertical (Y) basándonos en el movimiento horizontal del stick derecho
            transform.Rotate(Vector3.up, rotateInput.x * rotationSpeed * Time.deltaTime);
        }
    }
}
