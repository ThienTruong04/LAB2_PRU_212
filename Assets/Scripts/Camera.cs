
using UnityEngine;

public class SmoothFollow : MonoBehaviour
{

    [Header("Target Settings")]
    [Tooltip("Đối tượng mà camera sẽ bám theo")]
    public Transform target; 

    [Header("Camera Smoothing")]
    [Tooltip("Tốc độ bám theo. Giá trị càng cao, bám theo càng nhanh.")]
    public float followSpeed = 20f; 

    private Vector3 _targetOffset; 

    private Vector3 _currentVelocity = Vector3.zero;

   
    private float _currentSmoothTime; 

   
    void Awake()
    {
        
        if (target == null)
        {
            Debug.LogError("SmoothFollow: Chưa gán 'Target' trong Inspector!", this.gameObject);
            this.enabled = false; 
            return;
        }

       
        _targetOffset = transform.position - target.position;
        if (followSpeed <= 0)
            followSpeed = 0.1f; 

        _currentSmoothTime = 1f / followSpeed;
    }
    void LateUpdate()
    {
        
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + _targetOffset;
        transform.position = Vector3.SmoothDamp(
            transform.position,     
            desiredPosition,      
            ref _currentVelocity,   
            _currentSmoothTime     
        );
    }
}