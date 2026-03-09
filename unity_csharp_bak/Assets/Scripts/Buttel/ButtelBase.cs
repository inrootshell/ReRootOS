using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtelBase : MonoBehaviour
{
    protected float moveSpeed = 5f;

    protected float destroyTime = 2f;

    public float harm;

    public virtual void Start()
    {
        StartCoroutine(AutoDestroy());
    }
    public virtual void Update()
    {
        ForwardMovement();                          //子弹自动向前移动
    }
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {

    }

    protected virtual void ForwardMovement()
    {
        transform.Translate(Vector2.up * moveSpeed * Time.deltaTime);  //向前移动
    }

    protected IEnumerator AutoDestroy()                                 //到时间自动销毁
    {
        yield return new WaitForSeconds(destroyTime);
        gameObject.SetActive(false);
        yield break;
    }
}
