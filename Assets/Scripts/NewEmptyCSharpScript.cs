using UnityEngine;

public class EmptyCSharpScript : MonoBehaviour
{
    // 1. Attributes
    // Here I'm using two attributes: SerializeField to make the private field visible in the Unity Inspector,
    // and Range to limit the value between 0 and 10.
    // I'm doing this because it allows designers to stweak the value in the editor without exposing it publicly.
    [SerializeField]
    [Range(0f, 10f)]
    private float _moveSpeed = 2.0f;

    // 2. Properties
    // Here I'm defining a public property to access the private field.
    // This allows controlled access to the field while keeping it encapsulated.
    // Im doing this because properties provide a way to get and set values with additional logic if needed.
    public float MoveSpeed
    {
        get { return _moveSpeed; }
        set { _moveSpeed = value; }
    }

    // 3. Statics
    // Here I'm using a static variable to keep track of the number of active instances of this class.
    // I'm doing this because static variables are shared across all instances, making them useful for counting or tracking global state.
    public static int activeMoverCount = 0;

    void Awake()
    {
        activeMoverCount++;
    }

    void OnDestroy()
    {
        activeMoverCount--;
    }

    void Update()
    {
        transform.Translate(Vector3.forward * MoveSpeed * Time.deltaTime);

        Debug.Log(gameObject.name + " is at Z-position: " + transform.position.z +
                    ". Total active movers: " + activeMoverCount);
    }

}
