using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public enum ModelAnimState
{
    Idle,
    Attack,
    Skill,
    Dead,
    Hit
}

public enum FX
{
    Spawn,
    Heal,
    Damage
}

// 카드 3D 모델 애니메이터
public class ModelAnimator : MonoBehaviour
{
    Animator anim;

    Vector3 tempRotate;

    [SerializeField] GameObject spawnFX;
    [SerializeField] GameObject healFX;
    [SerializeField] GameObject damageFX;

    // 사운드 미구현

    // 0: Attack , 1 : Skill , 2 : Dead
    //[SerializeField]
    //List<AudioClip> clips = new List<AudioClip>();
    //AudioSource audioSource;

    void Awake()
    {
        anim = GetComponent<Animator>();
        //audioSource = GetComponent<AudioSource>();
    }

    // 기본 방향 저장
    public void SaveRotate()
    {
        tempRotate = transform.rotation.eulerAngles;
    }

    // 애니메이션 적용
    public void SetAnimation(ModelAnimState modelState, Transform target = null)
    {
        if(target == null)
        {
            transform.rotation = Quaternion.Euler(tempRotate);
        }
        else
        {
            transform.LookAt(target);
        }
        ResetAnimationTriggers();
        switch (modelState)
        {
            case ModelAnimState.Idle:
                anim.SetTrigger("Idle");
                //audioSource.clip = null;
                //audioSource.Stop();
                break;
            case ModelAnimState.Attack:
                anim.SetTrigger("Attack");
                //audioSource.clip = clips[0];
                //audioSource.Play();
                break;
            case ModelAnimState.Skill:
                anim.SetTrigger("Skill");
                //audioSource.clip = clips[1];
                //audioSource.Play();
                break;
            case ModelAnimState.Dead:
                anim.SetTrigger("Dead");
                break;
            case ModelAnimState.Hit:
                SetFX(FX.Damage);
                anim.SetTrigger("Hit");
                break;
        }
    }

    // FX 적용
    public void SetFX(FX fxName)
    {
        switch(fxName)
        {
            case FX.Spawn:
                spawnFX.SetActive(true);
                break;
            case FX.Heal:
                healFX.SetActive(true);
                break;
            case FX.Damage:
                damageFX.SetActive(true);
                break;
        }
    }

    // 애니메이터 Trigger 초기화
    private void ResetAnimationTriggers()
    {
        anim.ResetTrigger("Idle");
        anim.ResetTrigger("Attack");
        anim.ResetTrigger("Skill");
        anim.ResetTrigger("Dead");
        anim.ResetTrigger("Hit");
    }
}
