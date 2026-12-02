using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ZimPancl : MonoBehaviour
{
    [SerializeField] private float speed = 10;
    [SerializeField] private Transform _origin;

    public AbstractUnit Target { get; private set; }
    public bool IsConnected { get; private set; }

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        
    }

    public void Launch(AbstractUnit target)
    {
       if (target == null || Target != null) return;

        Target = target;
        IsConnected = false;
    }

    private void FixedUpdate()
    {
        if (Target == null)
        {
            Disconnect();
            return;
        }

        if (IsConnected)
        {
            _rb.MovePosition(Target.transform.position);
            return;
        }

        _rb.MovePosition(Vector2.MoveTowards(_rb.position,Target.transform.position, speed * Time.fixedDeltaTime ));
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

    public void Disconnect()
    {
        Target = null;
        IsConnected = false;

        _rb.MovePosition(_origin.position);
    }
}
