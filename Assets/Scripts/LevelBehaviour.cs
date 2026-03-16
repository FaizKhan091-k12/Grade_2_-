using System;
using UnityEngine;
using DG.Tweening;
using TMPro;

public class LevelBehaviour : MonoBehaviour
{   
    
    [SerializeField] TypewriterTMP typewriterTMP;
    [SerializeField] bool isLevelActive;
    [SerializeField] private Transform top, mainmiddle, ans1, ans2, ans3;
    [SerializeField] private bool istextTyped;

    private void Awake()
    {
       top.localScale = Vector3.zero;
       mainmiddle.localScale = Vector3.zero;
       ans1.localScale = Vector3.zero;
       ans2.localScale = Vector3.zero;
       ans3.localScale = Vector3.zero;
  
    }

    private void Update()
    {
        if (!isLevelActive && transform.localScale.x >= 1f)
        {
            isLevelActive = true;
            LevelActivator();
        }
    }
    void LevelActivator()
    {
        

        top.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
        Invoke(nameof(Middle), .2f);
    }

    void Middle()
    {
        mainmiddle.DOScale(Vector3.one, .5f).SetEase(Ease.OutBack);
        if (istextTyped)
        {
            typewriterTMP.TypeText(@"fn, x, fp= dks ns[kdj crkb, dh ;g Hkk""kk dk dkSu&lk lk/ku gS \", 12f, () => Ans1On());
        }
        else
        {
            Ans1On();
        }
    }

    public void Ans1On()
    {
        Invoke(nameof(Ans1), .2f);
    }
    void Ans1()
    {
        ans1.DOScale(Vector3.one, .5f).SetEase(Ease.OutBack);
        Invoke(nameof(Ans2), .2f);
    }
    
    
    
    void Ans2()
    {
        ans2.DOScale(Vector3.one, .5f).SetEase(Ease.OutBack);
        Invoke(nameof(Ans3), .2f);
    }
    void Ans3()
    {
        ans3.DOScale(Vector3.one, .5f).SetEase(Ease.OutBack);
      
    }
}
