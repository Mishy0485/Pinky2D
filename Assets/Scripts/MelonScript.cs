using UnityEngine;

public class MelonScript : MonoBehaviour
{
    [Header("Component links")]
    public Animator anim;

    float timer = 0f;
    float timing = 1f;
    bool isCollected = false;

    [SerializeField] private StarManager stars;

    void Update()
    {
        if (!isCollected) return;

        if (timer >= timing)
        {
            Destroy(gameObject);
        }
        timer += Time.deltaTime;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;
       
        isCollected = true;
        anim.SetTrigger("Collecting");
        stars.IncrStar();
    }
}
