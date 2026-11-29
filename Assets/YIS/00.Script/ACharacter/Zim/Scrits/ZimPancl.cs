using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ZimPancl : MonoBehaviour
{
    [SerializeField] private float speed = 10;
    [SerializeField] private Transform _origin;

    public AbstractUnit Target { get; private set; }
    public bool IsConnected { get; private set; }

    private readonly Rigidbody2D _rb;

    private void Awake()
    {
        _rb.GetComponent<Rigidbody2D>();
    }

    public void Launch(AbstractUnit target)
    {
        Target = target;
        IsConnected = false;
    }

    private void FixedUpdate()
    {
        if(Target == null)
        {
            DisConnect();
            return;
        }
    
        if(IsConnected)
        {
            _rb.MovePosition(Target.transform.position);
            return;
        }

        transform.position = Target.transform.position - transform.position;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (Target == null || IsConnected) return;

        AbstractUnit unit = other.GetComponentInParent<AbstractUnit>();

        if(unit == Target)
        {
            IsConnected = true;
        }
    }

    public void DisConnect()
    {
        Target = null;
        IsConnected = false;
        transform.position = _origin.transform.position - transform.position;
    }
}
