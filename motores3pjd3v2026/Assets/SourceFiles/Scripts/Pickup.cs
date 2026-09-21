using UnityEngine;

public class Pickup : MonoBehaviour
{
    [Header("Effects")]
    public GameObject particleEffectPrefab;

    [Header("Motion Settings")]
    public float rotationSpeed = 100f;
    public float bobbingAmount = 0.1f;
    public float bobbingSpeed = 1f;

    private Vector3 startPosition;
    private float timer;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // Rotação da estrela
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );

        // Movimento para cima e para baixo
        timer += Time.deltaTime * bobbingSpeed;

        float newY =
            startPosition.y +
            Mathf.Sin(timer) * bobbingAmount;

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // Descobre qual jogador pegou a estrela
        PlayerIdentity identity =
            other.GetComponent<PlayerIdentity>();

        if (identity == null)
        {
            Debug.LogWarning(
                "O jogador não possui PlayerIdentity!"
            );

            return;
        }

        int playerNumber =
            identity.PlayerNumber;

        Debug.Log(
            "Player " +
            playerNumber +
            " pegou uma estrela!"
        );

        // Efeito da coleta
        if (particleEffectPrefab != null)
        {
            Instantiate(
                particleEffectPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        // Avisa o Observer
        PlayerObserverManager.NotifyCoinCollected(
            playerNumber
        );

        // Destrói a estrela
        Destroy(gameObject);
    }
}