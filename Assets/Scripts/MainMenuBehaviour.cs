using System;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
public class MainMenuBehaviour : MonoBehaviour
{
   
   [SerializeField] private Transform[] levels;
   

   private void Start()
   {
      foreach (Transform t in levels)
      {
         t.localScale = Vector3.zero;
         t.gameObject.SetActive(false);
      }
   }


   public void LevelOneOpen()
   {
      levels[0].gameObject.SetActive(false);
      levels[0].gameObject.SetActive(true);
      levels[0].DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
    
   }

   public void LevelTwoOpen()
   {
      levels[1].gameObject.SetActive(false);
      levels[1].gameObject.SetActive(true);
      levels[1].DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
   }
   public void LevelThreeOpen()
   {
      levels[2].gameObject.SetActive(false);
      levels[2].gameObject.SetActive(true);
      levels[2].DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
   }
   public void LevelFourOpen()
   {
      levels[3].gameObject.SetActive(false);
      levels[3].gameObject.SetActive(true);
      levels[3].DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
   }
   public void LevelFiveOpen()
   {
      levels[4].gameObject.SetActive(false);
      levels[4].gameObject.SetActive(true);
      levels[4].DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
   }

   public void RestartLevel()
   {
      SceneManager.LoadScene("Bhasha_Abhyas");
   }
}
