using UnityEngine;

public class EnemyExecutionAnimTester : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Animator enemyAnimator;
    [SerializeField] private CharacterController playerCharacterController;

    [Header("Align")]
    [SerializeField] private Transform executionPoint;
    [SerializeField] private bool alignPlayerBeforePlay = true;
    [SerializeField] private float fallbackExecutionDistance = 1f;

    [Header("Animation State Names")]
    [SerializeField] private string playerExecutionState;
    [SerializeField] private string enemyExecutedState;
    [SerializeField] private float crossFadeTime = 0.05f;

    [Header("Root Motion Test")]
    [SerializeField] private bool playerApplyRootMotion = true;
    [SerializeField] private bool enemyApplyRootMotion = true;

    [Header("Input")]
    [SerializeField] private KeyCode testKey = KeyCode.T;

    private void Awake()
    {
        if (enemyAnimator == null)
        {
            enemyAnimator = GetComponent<Animator>();
        }

        if (playerRoot == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerRoot = player.transform;
            }
        }

        if (playerRoot != null)
        {
            if (playerAnimator == null)
            {
                playerAnimator = playerRoot.GetComponent<Animator>();
            }

            if (playerCharacterController == null)
            {
                playerCharacterController = playerRoot.GetComponent<CharacterController>();
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(testKey))
        {
            PlayExecutionTest();
        }
    }

    [ContextMenu("Play Execution Test")]
    public void PlayExecutionTest()
    {
        if (playerRoot == null || playerAnimator == null || enemyAnimator == null)
        {
            Debug.LogWarning("[ExecutionTest] Missing player or enemy references.", this);
            return;
        }

        if (alignPlayerBeforePlay)
        {
            AlignPlayer();
        }

        playerAnimator.applyRootMotion = playerApplyRootMotion;
        enemyAnimator.applyRootMotion = enemyApplyRootMotion;

        if (!string.IsNullOrEmpty(playerExecutionState))
        {
            playerAnimator.CrossFade(playerExecutionState, crossFadeTime, 0, 0f);
        }
        else
        {
            Debug.LogWarning("[ExecutionTest] Player execution state is empty.", this);
        }

        if (!string.IsNullOrEmpty(enemyExecutedState))
        {
            enemyAnimator.CrossFade(enemyExecutedState, crossFadeTime, 0, 0f);
        }
        else
        {
            Debug.LogWarning("[ExecutionTest] Enemy executed state is empty.", this);
        }
    }

    private void AlignPlayer()
    {
        Vector3 targetPosition;
        Quaternion targetRotation;

        if (executionPoint != null)
        {
            targetPosition = executionPoint.position;
            targetRotation = executionPoint.rotation;
        }
        else
        {
            targetPosition = transform.position - transform.forward * fallbackExecutionDistance;
            targetPosition.y = playerRoot.position.y;

            Vector3 lookDirection = transform.position - targetPosition;
            lookDirection.y = 0f;
            targetRotation = lookDirection.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(lookDirection)
                : playerRoot.rotation;
        }

        bool controllerEnabled = playerCharacterController != null && playerCharacterController.enabled;
        if (controllerEnabled)
        {
            playerCharacterController.enabled = false;
        }

        playerRoot.SetPositionAndRotation(targetPosition, targetRotation);

        if (controllerEnabled)
        {
            playerCharacterController.enabled = true;
        }
    }
}
