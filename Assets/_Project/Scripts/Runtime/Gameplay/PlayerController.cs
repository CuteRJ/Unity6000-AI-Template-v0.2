using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public AudioClip 收集音效;
    public AudioClip Win音效;
    
    //私有變數
    private Rigidbody rb;
    private Vector2 moveInput;
    private InputAction moveAction;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");
    }
   
    private void Start()
    {
        
    }

    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);

        rb.AddForce(movement * speed);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PickUp"))
        {
            //遊戲更新 
            if (GameDB.isGameOver == false)
            {
                GameDB.CurrentScore++;
                GameDB.Audio.Play(收集音效); 
            }
            
            CheckWinCondition();  //確認結束調整

            other.gameObject.SetActive(false);   //銷毀物件
        }
    }
 
    private void CheckWinCondition()
    {
        //如果已經Win , 就跳過
        if (GameDB.isGameOver)
        {
            return;   //跳過, 下面不執行
        }
        
        if ( GameDB.CurrentScore >= GameDB.WinScore)
        {
            GameDB.isGameOver = true;
            GameDB.Audio.StopBGM();
            GameDB.Audio.Play(Win音效);
        }
    }
    
}
