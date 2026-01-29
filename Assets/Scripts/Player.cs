using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;//for Text type
using TMPro;//owo
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{
    [SerializeField]float moveSpeed = 5f;
    GameObject currentFloor;
    [SerializeField] int HP;
    [SerializeField] GameObject HP_bar;
    [SerializeField] TextMeshProUGUI scoreText;//owo
    [SerializeField] GameObject ReplayButton;
    int score;
    float scoreTime;
    Animator Anim;
    AudioSource deathSound;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("hello world! I'm Hamster!");
        HP = 10;
        score = 0;
        scoreTime = 0f;
        Anim = GetComponent<Animator>();
        deathSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)){
            transform.Translate(moveSpeed*Time.deltaTime,0,0);
            GetComponent<SpriteRenderer>().flipX = false;
            Anim.SetBool("run", true);
        }else if(Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)){
            transform.Translate(-moveSpeed*Time.deltaTime,0,0);
            GetComponent<SpriteRenderer>().flipX = true;
            Anim.SetBool("run", true);
        }else{
            Anim.SetBool("run", false);
        }

        UpdateScore();
    }
    void OnCollisionEnter2D(Collision2D other){
        if(other.gameObject.tag=="Floor_safe"){
            if(other.contacts[0].normal == new Vector2(0f, 1f)){
                Debug.Log("Collide on safe floor");
                currentFloor = other.gameObject;
                ModifiHP(1);
                other.gameObject.GetComponent<AudioSource>().Play();
            }
        }else if(other.gameObject.tag=="Floor_danger"){
            if(other.contacts[0].normal == new Vector2(0f, 1f)){
                Debug.Log("Collide on danger floor");
                currentFloor = other.gameObject;
                ModifiHP(-3);
                Anim.SetTrigger("hurt");
                 other.gameObject.GetComponent<AudioSource>().Play();
            }
            
        }else if(other.gameObject.tag=="Ceiling"){
             if(other.contacts[0].normal == new Vector2(0f, -1f)){
                Debug.Log("Collide on Ceiling");
                currentFloor.GetComponent<BoxCollider2D>().enabled = false;
                ModifiHP(-3);
                Anim.SetTrigger("hurt");
                 other.gameObject.GetComponent<AudioSource>().Play();
             }
            
        }
    }
    void OnTriggerEnter2D(Collider2D other){
        if(other.gameObject.tag=="Death_line"){
            Debug.Log("You Dead!");
            GameOver();
        }
    }
    void ModifiHP(int num){
        HP += num;
        if(HP > 10) HP = 10;
        if(HP < 0){
            HP = 0;
            GameOver();
        }
        UpdateHpBar();
    }
    void UpdateHpBar(){
        for(int i=0; i<HP_bar.transform.childCount; i++){
            if(HP > i) HP_bar.transform.GetChild(i).gameObject.SetActive(true);
            else HP_bar.transform.GetChild(i).gameObject.SetActive(false);
        }
    }
    void UpdateScore(){
        scoreTime += Time.deltaTime;
        if(scoreTime>2f){
            score++;
            scoreTime = 0;
            scoreText.text = "地下" + score.ToString() + "層";
        }
    }
    void GameOver(){
        deathSound.Play();
        Time.timeScale = 0;
        ReplayButton.SetActive(true);
    }

    public void Replay(){
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
}