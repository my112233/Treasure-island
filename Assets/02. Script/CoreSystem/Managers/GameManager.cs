using _02._Script.Player;
using Unity.Cinemachine;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [field: SerializeField] public CinemachineCamera cam;
    [field:SerializeField] public Transform PlayerTrm { get; private set; }
    [field:SerializeField] public Transform PopoTrm { get; private set; }
    [field:SerializeField] public MapSystem MapSystem { get; private set; }
    private static GameManager instance;
    private PlayerController player;
    private PopoFollow popoFollow;
    private PlayerHitModule _hitModule;

    public static GameManager Instance => instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        player = PlayerTrm.GetComponent<PlayerController>();
        popoFollow = PopoTrm.GetComponent<PopoFollow>();
        _hitModule = player.GetModule<PlayerHitModule>();
        _hitModule._onDead += PlayerDead;
    }

    private void OnDisable()
    {
        _hitModule._onDead -= PlayerDead;
    }

    void PlayerDead()
    {
        popoFollow.TargetOff();
        GameObject playerPos = new GameObject();
        playerPos.transform.position = PlayerTrm.position;
        cam.Follow = playerPos.transform;
        cam.LookAt = playerPos.transform;
    }
}
