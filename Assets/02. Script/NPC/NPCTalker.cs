using _02._Script.Player;
using UnityEngine;
using PlayerInputSO = _02._Script.Input.InputSystem;

public class NPCTalker : MonoBehaviour
{
    [SerializeField] private SpeakBubble speakBubble;
    [SerializeField] private PlayerInputSO inputSystem;
    [SerializeField, TextArea] private string speak;
    [SerializeField] private string bindingGroup = "Keyboard&Mouse";
    [SerializeField] private bool _isTurning = true;
    private Transform target;

    private void Update()
    {
        if (target == null || _isTurning == false) return;

        float dx = target.position.x - transform.position.x;
        float yRot = dx > 0f ? 0f : 180f;
        transform.rotation = Quaternion.Euler(0, yRot, 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            target = collision.transform;
            string msg = KeyTextFormatter.Format(speak, inputSystem.Asset, bindingGroup);
            speakBubble.Show(msg);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            target = null;
            speakBubble.Close();
        }
    }
}