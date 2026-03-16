using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
   [SerializeField] AudioSource audioSource;
   [SerializeField] AudioClip abhyas ,chitr ,shabash ,firsekoshish,bolkar,padhkar ,sunkar ,sanket , restart ;


   private void Start()
   {
      Invoke(nameof(LevelOneOpen),2f);
     
   }

   public void LevelOneOpen()
   {
      if (!audioSource.isPlaying)
      {
         audioSource.PlayOneShot(abhyas);

      }
   }
   public void Chitr()
   {
      audioSource.Stop();
      audioSource.PlayOneShot(chitr);
   }

   public void Shabash()
   {
      audioSource.Stop();
      audioSource.PlayOneShot(shabash);
   }

   public void Bolkar()
   {
      audioSource.Stop();
      audioSource.PlayOneShot(bolkar);
   }

   public void Firsekoshish()
   {
      audioSource.Stop();
      audioSource.PlayOneShot(firsekoshish);
   }

   public void Padhkar()
   {
      audioSource.Stop();
      audioSource.PlayOneShot(padhkar);
   }

   public void Sunkar()
   {
      audioSource.Stop();
      audioSource.PlayOneShot(sunkar);
   }

   public void Sanket()
   {
      audioSource.Stop();
      audioSource.PlayOneShot(sanket);
   }

   public void Restart()
   {
      audioSource.Stop();
      audioSource.PlayOneShot(restart);
   }

   public void StopAudio()
   {
      audioSource.Stop();
   }
}
