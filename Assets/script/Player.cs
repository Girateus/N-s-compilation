using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] Vector3 direction;
    [SerializeField] float speed;
    private int cmptClick;
    // Start is called before the first frame update
    private void Start()
    {
        InitPlayer();
        
    }

    // Update is called once per frame
    private void InitPlayer()
    {
        transform.position = new Vector3(5, .5f, 5);
       
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            MovePlayer();
            //Vector3 position = transform.position;
            //position.y -= 1 * Time.deltaTime;
            //transform.position = position;

        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            cmptClick++;
            if (cmptClick == 3)
                ScaleUpPlayer();
        }
        //if (Input.GetKey(KeyCode.W))
        //{
          // Vector3 position = transform.position;
            //position.y += 1 * Time.deltaTime;
            //transform.position = position;

        //}
    }
    private void ScaleUpPlayer()
            {
        transform.localScale = Vector3.one * 10;//new Vector3(2, 2, 2);
                cmptClick = 0;
            }

    private void MovePlayer()
    {
      transform.position += direction * speed * Time.deltaTime;
    }
}
