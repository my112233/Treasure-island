using _02._Script.CoreSystem.Events;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using Unity.Cinemachine;
using UnityEngine;

public class CanBreakBlock : MonoBehaviour
{
    [SerializeField] private CanBreakBlockType blockType;
    [SerializeField] private float speed;
    [SerializeField] private PoolItemSO brokenParticle;
    [SerializeField] private GameEventChannelSO createChannel;
    [field:SerializeField] public bool IsCanNotBreak { get; private set; }
    [field: SerializeField] public BlockTag BlockTag { get; private set; } = BlockTag.None;

    private float xDirection;
    private bool isThrowing = false;
    private Rigidbody2D _rigid;
    private BlockThrowingChecker cheker;
    private CinemachineImpulseSource _source;

    public CanBreakBlockType BlockType => blockType;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _source = GetComponent<CinemachineImpulseSource>();
    }

    private void OnEnable()
    {
        cheker = GetComponentInChildren<BlockThrowingChecker>();
        cheker.InitializeOwner(gameObject);
        cheker.OnCollisionBlock += CollisionBlock;
        cheker.OnChecked += ThrowingColWall;
    }

    private void Start()
    {
        _rigid.gravityScale = 0;
    }

    private void FixedUpdate()
    {
        if (isThrowing == true)
        {
            _rigid.linearVelocityX = speed * xDirection;
        }
    }

    private void OnDisable()
    {
        cheker.StopCheck();
        cheker.OnCollisionBlock -= CollisionBlock;
        cheker.OnChecked -= ThrowingColWall;
    }

    public void BlockBreak()
    {
        ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
                    brokenParticle, transform.position, transform.rotation);
        createChannel.RaiseEvent(evt);
        _source.GenerateImpulse();
        SFXManager.Instance.SFXPlay(SFXTypes.CrashRock);
        gameObject.SetActive(false);
    }

    public void ThrowBlock(float direction)
    {
        if (blockType == CanBreakBlockType.Metal || BlockTag != BlockTag.None) return;
        cheker.StartCheck();
        isThrowing = true;
        _rigid.gravityScale = 3;
        xDirection = direction;
        _rigid.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void CollisionBlock(CanBreakBlock colBreakBlock)
    {
        if (!isThrowing) return;
        if (blockType == CanBreakBlockType.Big)
        {
            if (colBreakBlock.BlockType == CanBreakBlockType.Metal)
            {
                BlockBreak();
                return;
            }
            colBreakBlock.BlockBreak();
        }
        else
        {
            if (colBreakBlock.BlockType == CanBreakBlockType.Big || colBreakBlock.BlockType == CanBreakBlockType.Metal)
                BlockBreak();
            else
                colBreakBlock.BlockBreak();
        }
    }

    void ThrowingColWall()
    {
        if (!isThrowing) return;
        BlockBreak();
    }
}

public enum CanBreakBlockType
{
    Mini,
    Big,
    Metal
}

public enum BlockTag
{
    None,
    Ice,
    Fire,
}
