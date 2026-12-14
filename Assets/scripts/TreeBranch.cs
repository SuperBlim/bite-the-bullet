using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeBranch : MonoBehaviour
{
    public enum Direction
    {
        Left,
        Right
    }

    public Transform targetTransform;
    public Direction direction = Direction.Right;
    public float touchTime = 2.0f;
    public float finalAngle = 45.0f;
    public float duration = 0.5f;
    private float touchTimer = 0f;
    private bool isPlayerTouching = false;
    private bool isRotating = false;
    private Rigidbody2D player;

    // Update is called once per frame
    void Update()
    {
        if (!isPlayerTouching || isRotating) return;

        touchTimer += Time.deltaTime;
        Debug.Log("touchTimer " + touchTimer);

        if (touchTimer >= touchTime)
        {
            touchTimer = 0f;
            StartCoroutine(Rotate());
        }
    }

    private IEnumerator Rotate()
    {
        isRotating = true;

        player.velocity = new Vector2(player.velocity.x + ((direction == Direction.Left) ? -4 : 4), player.velocity.y);

        Quaternion startRotation = targetTransform.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(0f, 0f, (direction == Direction.Left) ? finalAngle : -finalAngle);

        yield return StartCoroutine(Lerp(startRotation, endRotation));

        yield return new WaitForSeconds(touchTime);

        yield return StartCoroutine(Lerp(endRotation, startRotation));

        isRotating = false;
    }

    private IEnumerator Lerp(Quaternion oldRotation, Quaternion newRotation)
    {
        if (duration <= 0f)
        {
            targetTransform.rotation = newRotation;
            yield break;
        }

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            targetTransform.rotation = Quaternion.Slerp(oldRotation, newRotation, Mathf.Clamp01(time / duration));
            yield return null;
        }
        targetTransform.rotation = newRotation;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            isPlayerTouching = true;
            player = collision.gameObject.GetComponent<Rigidbody2D>();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            isPlayerTouching = false;
            touchTimer = 0f;
        }
    }
}
