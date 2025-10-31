
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [Header("Movement Control")]
    public float spinForce = 15f;
    public float jumpForce = 1200f; 

    [Header("Trick System")]
    [Tooltip("Points awarded for each 360-degree rotation in the air.")]
    public int trickScoreValue = 2; 

    [Header("Collision Settings")]
    public Collider2D headCollider; 

    [Header("External Components")]
    public ParticleSystem boostParticles; 
    public ParticleSystem crashParticles; 
    public GameObject groundObject;
    public AudioManager audioManager; 

    [Header("Physics Tuning")]
    public float groundAngularDrag = 5f;
    public float airAngularDrag = 0.5f;

    [Header("UI References")]
    public TextMeshProUGUI scoreTextUI; 
    public TextMeshProUGUI finalScoreTextUI; 
    public GameObject resultsPanelUI; 
    public GameObject nextLevelButtonUI; 

    
    private Rigidbody2D _rigidbody;
    private SurfaceEffector2D _groundSurfaceEffector; 

    private float _horizontalInput;
    private bool _isPlayerActive = true; 
    private int _groundContactCount = 0;
    private bool _isGrounded => _groundContactCount > 0;

    
    private float _rotationTracker = 0f; 
    private bool _wasGroundedPreviousFrame = true; 
    
    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        if (headCollider == null)
            Debug.LogWarning("Player: Thiếu tham chiếu 'Head Collider' trong Inspector!");

        if (groundObject == null)
            Debug.LogWarning("Player: Thiếu tham chiếu 'Ground Object' trong Inspector!");
        else
            _groundSurfaceEffector = groundObject.GetComponent<SurfaceEffector2D>();
    }

    
    void Start()
    {
       
        if (resultsPanelUI != null)
            resultsPanelUI.SetActive(false);

        if (nextLevelButtonUI != null)
            nextLevelButtonUI.SetActive(false);

        boostParticles.Stop();
        _isPlayerActive = true;

      
        if (finalScoreTextUI != null) finalScoreTextUI.text = "";
    }

    
    void Update()
    {
        if (!_isPlayerActive) return; 

        HandleInput(); 
    }

    void FixedUpdate()
    {
        if (!_isPlayerActive) return; 

        HandlePhysicsMovement(); 
        UpdateTrickTracking();
    }

   
    private void HandleInput()
    {
        _horizontalInput = Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
            PerformJump(); 

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            
            audioManager.PlaySoundEffect(audioManager.boostSFX);
            TriggerBoost(); 
        }
    }

    private void HandlePhysicsMovement()
    {
        
        _rigidbody.angularDamping = _isGrounded ? groundAngularDrag : airAngularDrag;

     
        if (_horizontalInput != 0)
            _rigidbody.AddTorque(-_horizontalInput * spinForce);
    }

    
    private void UpdateTrickTracking()
    {
        if (!_isGrounded)
        {
            
            _rotationTracker += _rigidbody.angularVelocity * Time.fixedDeltaTime;

           
            if (Mathf.Abs(_rotationTracker) >= 300f)
            {
                IncreaseScore(trickScoreValue); 
                Debug.Log($"Thực hiện trick! +{trickScoreValue} điểm");
                
                _rotationTracker -= 300f * Mathf.Sign(_rotationTracker);
            }
        }

        if (_isGrounded && !_wasGroundedPreviousFrame)
            _rotationTracker = 0f;

        _wasGroundedPreviousFrame = _isGrounded;
    }

  

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _groundContactCount++;

            
            float rotationZ = transform.eulerAngles.z;

            bool isFlipped = (rotationZ > 80f && rotationZ < 280f);

            if ((collision.otherCollider == headCollider || isFlipped) && _isPlayerActive)
            {
                if (audioManager != null)
                   
                    audioManager.PlaySoundEffect(audioManager.deathSFX);
                if (crashParticles != null)
                    crashParticles.Play();

                InitiateGameEnd(false); 
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _groundContactCount--;
        }
    }

    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isPlayerActive) return;

        if (other.CompareTag("CheckPoint"))
        {
          
            audioManager.PlaySoundEffect(audioManager.checkpointSFX);
            InitiateGameEnd(true); 
        }

        if (other.CompareTag("Coin"))
        {
            
            audioManager.PlaySoundEffect(audioManager.coinSFX);
            IncreaseScore(1); 
            Destroy(other.gameObject);
        }
    }

    private void PerformJump()
    {
        _rigidbody.AddForce(Vector2.up * jumpForce);
    }

    private void IncreaseScore(int amountToAdd)
    {
      
        if (int.TryParse(scoreTextUI.text, out int currentScore))
        {
            currentScore += amountToAdd;
            scoreTextUI.text = currentScore.ToString();
        }
        else
        {
           
            scoreTextUI.text = amountToAdd.ToString();
        }
    }

   
    private void InitiateGameEnd(bool playerWon)
    {
        _isPlayerActive = false;
        FreezePlayer();

        StartCoroutine(ShowEndGamePanel(playerWon)); 
    }

    private void FreezePlayer()
    {
        this.enabled = false; 
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.angularVelocity = 0f;
        _rigidbody.isKinematic = true; 
        boostParticles.Stop();
    }

    private IEnumerator ShowEndGamePanel(bool didPlayerWin)
    {
        yield return new WaitForSeconds(0.6f);

        if (resultsPanelUI != null)
            resultsPanelUI.SetActive(true);
        if (finalScoreTextUI != null && scoreTextUI != null)
        {
            finalScoreTextUI.text = "Score: " + scoreTextUI.text;
        }

        if (nextLevelButtonUI != null)
            nextLevelButtonUI.SetActive(didPlayerWin);
    }

    public void TriggerBoost()
    {
        
        StopCoroutine("BoostCoroutine"); 
        StartCoroutine("BoostCoroutine"); 
    }

    private IEnumerator BoostCoroutine()
    {
        if (_groundSurfaceEffector == null) yield break; 
        boostParticles.Play();
        _groundSurfaceEffector.speed = 30; 
        yield return new WaitForSeconds(3f); 
        boostParticles.Stop();
        _groundSurfaceEffector.speed = 20; 
    }
}