using System;
using UnityEngine;
using DG.Tweening;

public class Bee : MonoBehaviour
{
   [SerializeField] private Transform bee;
   [SerializeField] private Animation anim;
   public bool isCorrectAnswer;

   private void OnEnable()
   {
      bee.localScale = Vector3.zero;
      anim = bee.gameObject.GetComponent<Animation>();
      anim.enabled = false;
   }

   public void Correct()
   {
      isCorrectAnswer = true;
   }
   public void BeeOn()
   {
      bee.localScale = Vector3.zero;
      bee.DOScale(Vector3.one, .2f).SetEase(Ease.OutBack);
      anim.enabled = true;
      Invoke(nameof(BeeOff), 4f);
   }
   void BeeOff()
   {
      if(isCorrectAnswer) return;
      anim.enabled = false;
      bee.DOScale(Vector3.zero, .2f).SetEase(Ease.InBack);
   }
}
